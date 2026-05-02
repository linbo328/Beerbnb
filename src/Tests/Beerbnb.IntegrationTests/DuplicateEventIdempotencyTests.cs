using System.Data;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using Microsoft.Data.SqlClient;
using Xunit;

namespace Beerbnb.IntegrationTests;

public sealed class DuplicateEventIdempotencyTests
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(180);

    private readonly string _baseUrl =
        Environment.GetEnvironmentVariable("BEERBNB_BASE_URL") ?? "http://localhost:8080";

    private readonly string _sqlConnectionString =
        Environment.GetEnvironmentVariable("BEERBNB_DB_CONNECTION_STRING")
        ?? "Server=localhost,1433;Database=beerbnb;User Id=sa;Password=Q2Ley4cD9R8TXjp9I2ChylvDJ03B2QFHmBcZFvbUNFEJyUnNUG0ThgIpAWV4J8eN;TrustServerCertificate=true;Encrypt=false;";

    [Fact]
    public async Task Duplicate_Events_Should_Be_Idempotent_Across_Consumers()
    {
        using var http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        await WaitForApiAsync(http);

        Guid reservationId = Guid.NewGuid();
        Guid listingId = Guid.NewGuid();
        Guid guestId = Guid.NewGuid();

        var requestedPayload = new
        {
            reservationId,
            listingId,
            guestId,
            checkIn = "2026-07-01",
            checkOut = "2026-07-03",
            guestCount = 2,
            amount = 220,
            brewSelectionRequired = true
        };

        await PostAcceptedAsync(http, "/test/events/reservation-requested", requestedPayload);
        await PostAcceptedAsync(http, "/test/events/reservation-requested", requestedPayload);

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM availability.inventory_holds WHERE reservation_id = @ReservationId",
            1,
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM brewery.brew_capacity_holds WHERE reservation_id = @ReservationId",
            1,
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT status FROM availability.inventory_holds WHERE reservation_id = @ReservationId",
            "Held",
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT status FROM brewery.brew_capacity_holds WHERE reservation_id = @ReservationId",
            "Held",
            new { ReservationId = reservationId });

        var pendingPayload = new
        {
            reservationId,
            listingId,
            guestId,
            amount = 220
        };

        await PostAcceptedAsync(http, "/test/events/reservation-pending-payment", pendingPayload);
        await PostAcceptedAsync(http, "/test/events/reservation-pending-payment", pendingPayload);

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM payment.payment_transactions WHERE reservation_id = @ReservationId",
            1,
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT status FROM payment.payment_transactions WHERE reservation_id = @ReservationId",
            "Captured",
            new { ReservationId = reservationId });

        var cancelledPayload = new
        {
            reservationId,
            listingId,
            guestId,
            reason = "duplicate_cancel_test"
        };

        await PostAcceptedAsync(http, "/test/events/reservation-cancelled", cancelledPayload);
        await PostAcceptedAsync(http, "/test/events/reservation-cancelled", cancelledPayload);

        await WaitForValueAsync(
            "SELECT status FROM availability.inventory_holds WHERE reservation_id = @ReservationId",
            "Released",
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT status FROM brewery.brew_capacity_holds WHERE reservation_id = @ReservationId",
            "Released",
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT status FROM payment.payment_transactions WHERE reservation_id = @ReservationId",
            "Refunded",
            new { ReservationId = reservationId });
    }

    [Fact]
    public async Task Out_Of_Order_Events_Should_Not_Reopen_Cancelled_Reservation()
    {
        using var http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        await WaitForApiAsync(http);

        Guid listingId = Guid.NewGuid();
        Guid guestId = Guid.NewGuid();

        var createPayload = new
        {
            listingId,
            guestId,
            checkIn = "2026-06-05",
            checkOut = "2026-06-07",
            guestCount = 2,
            amount = 220,
            brewSelectionRequired = true
        };

        Guid reservationId = await PostReservationAsync(http, createPayload);

        await WaitForReservationStatusAsync(http, reservationId, "Confirmed");

        await PostAcceptedAsync(http, $"/reservations/{reservationId}/cancel", new
        {
            guestId,
            reason = "guest_requested"
        });

        await WaitForReservationStatusAsync(http, reservationId, "Cancelled");

        await PostAcceptedAsync(http, "/test/events/payment-captured", new
        {
            reservationId,
            capturedAmount = 220
        });

        await PostAcceptedAsync(http, "/test/events/inventory-held", new
        {
            reservationId
        });

        await WaitForReservationStatusAsync(http, reservationId, "Cancelled");
        decimal refundedAmount = await WaitForReservationRefundAsync(http, reservationId);

        Assert.True(refundedAmount > 0m, $"Expected refunded amount > 0. Actual: {refundedAmount}");

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM notification.notifications WHERE reservation_id = @ReservationId AND notification_type = 'RefundIssued'",
            1,
            new { ReservationId = reservationId });

        Guid reservationConversationId = await WaitForGuidValueAsync(
            """
            SELECT TOP 1 conversation_id
            FROM reservations.inbox_messages
            WHERE type = 'RefundIssuedIntegrationEvent'
              AND JSON_VALUE(content, '$.ReservationId') = @ReservationId
            ORDER BY occurred_on_utc DESC
            """,
            new { ReservationId = reservationId.ToString() });

        Guid notificationConversationId = await WaitForGuidValueAsync(
            """
            SELECT TOP 1 conversation_id
            FROM notification.inbox_messages
            WHERE type = 'RefundIssuedIntegrationEvent'
              AND JSON_VALUE(content, '$.ReservationId') = @ReservationId
            ORDER BY occurred_on_utc DESC
            """,
            new { ReservationId = reservationId.ToString() });

        Assert.Equal(reservationConversationId, notificationConversationId);
    }

    [Fact]
    public async Task Expiry_Should_Release_Holds_And_Record_Expiry_Notification()
    {
        using var http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        await WaitForApiAsync(http);

        Guid listingId = Guid.NewGuid();
        Guid guestId = Guid.NewGuid();

        var createPayload = new
        {
            listingId,
            guestId,
            checkIn = "2026-06-10",
            checkOut = "2026-06-12",
            guestCount = 2,
            amount = 220,
            brewSelectionRequired = true
        };

        Guid reservationId = await PostReservationAsync(http, createPayload);

        await WaitForValueAsync(
            "SELECT status FROM availability.inventory_holds WHERE reservation_id = @ReservationId",
            "Held",
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT status FROM brewery.brew_capacity_holds WHERE reservation_id = @ReservationId",
            "Held",
            new { ReservationId = reservationId });

        await PostAcceptedAsync(http, $"/test/reservations/{reservationId}/expire", new { reason = "integration_expiry_test" });

        await WaitForReservationStatusAsync(http, reservationId, "Expired");

        await WaitForValueAsync(
            "SELECT status FROM availability.inventory_holds WHERE reservation_id = @ReservationId",
            "Released",
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT status FROM brewery.brew_capacity_holds WHERE reservation_id = @ReservationId",
            "Released",
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM notification.notifications WHERE reservation_id = @ReservationId AND notification_type = 'ReservationExpired'",
            1,
            new { ReservationId = reservationId });

        await WaitForValueAsync(
            """
            SELECT COUNT(1)
            FROM notification.inbox_messages
            WHERE type = 'ReservationExpiredIntegrationEvent'
              AND JSON_VALUE(content, '$.ReservationId') = @ReservationId
            """,
            1,
            new { ReservationId = reservationId.ToString() });
    }

    [Fact]
    public async Task Consumer_Should_Search_And_Book_A_Listing()
    {
        using var http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        await WaitForApiAsync(http);

        using HttpResponseMessage searchResponse = await http.GetAsync("/listings/search?city=Portland&guestCount=2&limit=5");
        searchResponse.EnsureSuccessStatusCode();

        string searchJson = await searchResponse.Content.ReadAsStringAsync();
        using JsonDocument searchDoc = JsonDocument.Parse(searchJson);

        JsonElement.ArrayEnumerator listings = searchDoc.RootElement.EnumerateArray();
        Assert.True(listings.MoveNext(), "Expected at least one listing in Portland.");

        JsonElement listing = listings.Current;
        Guid listingId = listing.GetProperty("id").GetGuid();
        decimal nightlyRate = listing.GetProperty("nightlyRate").GetDecimal();

        Guid guestId = Guid.NewGuid();
        string checkIn = "2026-08-05";
        string checkOut = "2026-08-08";

        var bookPayload = new
        {
            guestId,
            checkIn,
            checkOut,
            guestCount = 2,
            brewSelectionRequired = true
        };

        using HttpResponseMessage bookResponse = await http.PostAsJsonAsync($"/listings/{listingId}/book", bookPayload);
        bookResponse.EnsureSuccessStatusCode();

        string bookJson = await bookResponse.Content.ReadAsStringAsync();
        using JsonDocument bookDoc = JsonDocument.Parse(bookJson);

        Guid reservationId = bookDoc.RootElement.GetProperty("reservationId").GetGuid();
        decimal bookedAmount = bookDoc.RootElement.GetProperty("amount").GetDecimal();
        int nights = bookDoc.RootElement.GetProperty("nights").GetInt32();

        Assert.Equal(3, nights);
        Assert.Equal(nightlyRate * nights, bookedAmount);

        await WaitForReservationStatusAsync(http, reservationId, "Confirmed");

        using HttpResponseMessage reservationResponse = await http.GetAsync($"/reservations/{reservationId}");
        reservationResponse.EnsureSuccessStatusCode();

        string reservationJson = await reservationResponse.Content.ReadAsStringAsync();
        using JsonDocument reservationDoc = JsonDocument.Parse(reservationJson);

        Assert.Equal(listingId, reservationDoc.RootElement.GetProperty("listingId").GetGuid());
        Assert.Equal(guestId, reservationDoc.RootElement.GetProperty("guestId").GetGuid());
        Assert.Equal(bookedAmount, reservationDoc.RootElement.GetProperty("amount").GetDecimal());
    }

    [Fact]
    public async Task UserRegistered_Event_Should_AutoCreate_Owner_And_Allow_Listing_Creation()
    {
        using var http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        await WaitForApiAsync(http);

        Guid identityUserId = Guid.NewGuid();
        string email = $"owner-{Guid.NewGuid():N}@beerbnb.local";

        var userRegisteredPayload = new
        {
            userId = identityUserId,
            email,
            firstName = "New",
            lastName = "Owner",
            isBnbOwner = true
        };

        await PostAcceptedAsync(http, "/test/events/user-registered", userRegisteredPayload);

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM catalog.owners WHERE identity_user_id = @IdentityUserId",
            1,
            new { IdentityUserId = identityUserId });

        var createListingPayload = new
        {
            name = "Owner Event Lodge",
            city = "Seattle",
            country = "USA",
            breweryName = "Rain Barrel Brew Co",
            maxGuests = 5,
            nightlyRate = 210
        };

        using HttpResponseMessage listingResponse =
            await http.PostAsJsonAsync($"/hosts/{identityUserId}/listings", createListingPayload);
        listingResponse.EnsureSuccessStatusCode();

        string listingJson = await listingResponse.Content.ReadAsStringAsync();
        using JsonDocument listingDoc = JsonDocument.Parse(listingJson);
        Guid listingId = listingDoc.RootElement.GetProperty("listingId").GetGuid();

        Assert.NotEqual(Guid.Empty, listingId);

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM catalog.listings WHERE id = @ListingId AND host_id = @HostId",
            1,
            new { ListingId = listingId, HostId = identityUserId });
    }

    [Fact]
    public async Task Owner_Should_Manage_Listing_Lifecycle()
    {
        using var http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        await WaitForApiAsync(http);

        Guid ownerUserId = Guid.NewGuid();
        string ownerEmail = $"lifecycle-{Guid.NewGuid():N}@beerbnb.local";

        await PostAcceptedAsync(http, "/test/events/user-registered", new
        {
            userId = ownerUserId,
            email = ownerEmail,
            firstName = "Lifecycle",
            lastName = "Owner",
            isBnbOwner = true
        });

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM catalog.owners WHERE identity_user_id = @IdentityUserId",
            1,
            new { IdentityUserId = ownerUserId });

        var createPayload = new
        {
            name = "Lifecycle Test Lodge",
            city = "Denver",
            country = "USA",
            breweryName = "Mile High Brew",
            maxGuests = 4,
            nightlyRate = 180
        };

        using HttpResponseMessage createResponse =
            await http.PostAsJsonAsync($"/hosts/{ownerUserId}/listings", createPayload);
        createResponse.EnsureSuccessStatusCode();

        string createJson = await createResponse.Content.ReadAsStringAsync();
        using JsonDocument createDoc = JsonDocument.Parse(createJson);
        Guid listingId = createDoc.RootElement.GetProperty("listingId").GetGuid();

        using HttpResponseMessage listResponse = await http.GetAsync($"/hosts/{ownerUserId}/listings");
        listResponse.EnsureSuccessStatusCode();
        string listJson = await listResponse.Content.ReadAsStringAsync();
        using JsonDocument listDoc = JsonDocument.Parse(listJson);
        Assert.True(listDoc.RootElement.GetArrayLength() >= 1);

        var updatePayload = new
        {
            nightlyRate = 205,
            maxGuests = 5
        };

        using HttpResponseMessage updateResponse =
            await http.PatchAsJsonAsync($"/hosts/{ownerUserId}/listings/{listingId}", updatePayload);
        updateResponse.EnsureSuccessStatusCode();
        string updateJson = await updateResponse.Content.ReadAsStringAsync();
        using JsonDocument updateDoc = JsonDocument.Parse(updateJson);
        Assert.Equal(205m, updateDoc.RootElement.GetProperty("nightlyRate").GetDecimal());
        Assert.Equal(5, updateDoc.RootElement.GetProperty("maxGuests").GetInt32());

        using HttpResponseMessage deactivateResponse =
            await http.PostAsJsonAsync($"/hosts/{ownerUserId}/listings/{listingId}/deactivate", new { });
        Assert.Equal(System.Net.HttpStatusCode.NoContent, deactivateResponse.StatusCode);

        await WaitForValueAsync(
            "SELECT is_active FROM catalog.listings WHERE id = @ListingId",
            false,
            new { ListingId = listingId });

        using HttpResponseMessage activateResponse =
            await http.PostAsJsonAsync($"/hosts/{ownerUserId}/listings/{listingId}/activate", new { });
        Assert.Equal(System.Net.HttpStatusCode.NoContent, activateResponse.StatusCode);

        await WaitForValueAsync(
            "SELECT is_active FROM catalog.listings WHERE id = @ListingId",
            true,
            new { ListingId = listingId });
    }

    [Fact]
    public async Task UserRegistered_Event_Should_Project_Guest_In_Reservation_For_Non_Owner_Users()
    {
        using var http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        await WaitForApiAsync(http);

        Guid guestUserId = Guid.NewGuid();
        string guestEmail = $"guest-{Guid.NewGuid():N}@beerbnb.local";

        await PostAcceptedAsync(http, "/test/events/user-registered", new
        {
            userId = guestUserId,
            email = guestEmail,
            firstName = "Casey",
            lastName = "Guest",
            isBnbOwner = false
        });

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM reservations.guests WHERE id = @GuestId",
            1,
            new { GuestId = guestUserId });

        await WaitForValueAsync(
            "SELECT COUNT(1) FROM reservations.guests WHERE id = @GuestId AND email = @Email AND is_active = 1",
            1,
            new { GuestId = guestUserId, Email = guestEmail });
    }

    private static async Task PostAcceptedAsync(HttpClient httpClient, string path, object payload)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync(path, payload);
        Assert.True(
            response.IsSuccessStatusCode,
            $"POST {path} failed with {(int)response.StatusCode} {response.ReasonPhrase}");
    }

    private async Task WaitForApiAsync(HttpClient httpClient)
    {
        DateTime expiresAt = DateTime.UtcNow.Add(DefaultTimeout);

        while (DateTime.UtcNow < expiresAt)
        {
            try
            {
                using HttpResponseMessage response =
                    await httpClient.GetAsync("/test/events/reservation-requested");

                if (response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed ||
                    response.StatusCode == System.Net.HttpStatusCode.BadRequest ||
                    response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return;
                }
            }
            catch
            {
                // ignore transient startup errors
            }

            await Task.Delay(PollInterval);
        }

        throw new TimeoutException($"API did not become reachable in time at '{_baseUrl}'.");
    }

    private static async Task<Guid> PostReservationAsync(HttpClient httpClient, object payload)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("/reservations", payload);
        Assert.True(response.IsSuccessStatusCode, $"POST /reservations failed with {(int)response.StatusCode}");

        string responseText = await response.Content.ReadAsStringAsync();
        string trimmed = responseText.Trim().Trim('"');
        Assert.True(Guid.TryParse(trimmed, out Guid reservationId), $"Unexpected reservation id payload: {responseText}");
        return reservationId;
    }

    private static async Task WaitForReservationStatusAsync(
        HttpClient httpClient,
        Guid reservationId,
        string expectedStatus)
    {
        DateTime expiresAt = DateTime.UtcNow.Add(DefaultTimeout);
        string? latest = null;

        while (DateTime.UtcNow < expiresAt)
        {
            using HttpResponseMessage response = await httpClient.GetAsync($"/reservations/{reservationId}");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            latest = ReadStringProperty(json, "status");

            if (latest == expectedStatus)
            {
                return;
            }

            await Task.Delay(PollInterval);
        }

        throw new TimeoutException($"Reservation {reservationId} did not reach status '{expectedStatus}'. Latest: '{latest}'.");
    }

    private static async Task<decimal> WaitForReservationRefundAsync(HttpClient httpClient, Guid reservationId)
    {
        DateTime expiresAt = DateTime.UtcNow.Add(DefaultTimeout);
        decimal latest = 0m;

        while (DateTime.UtcNow < expiresAt)
        {
            using HttpResponseMessage response = await httpClient.GetAsync($"/reservations/{reservationId}");
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            latest = ReadDecimalProperty(json, "refundedAmount");

            if (latest > 0m)
            {
                return latest;
            }

            await Task.Delay(PollInterval);
        }

        throw new TimeoutException($"Reservation {reservationId} did not report refundedAmount > 0. Latest: {latest}");
    }

    private static string ReadStringProperty(string json, string propertyName)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty(propertyName).GetString() ?? string.Empty;
    }

    private static decimal ReadDecimalProperty(string json, string propertyName)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty(propertyName).GetDecimal();
    }

    private async Task WaitForValueAsync<T>(string sql, T expected, object args)
    {
        DateTime expiresAt = DateTime.UtcNow.Add(DefaultTimeout);
        T? latest = default;

        while (DateTime.UtcNow < expiresAt)
        {
            await using var connection = new SqlConnection(_sqlConnectionString);
            await connection.OpenAsync();

            latest = await connection.ExecuteScalarAsync<T>(new CommandDefinition(sql, args));

            if (EqualityComparer<T>.Default.Equals(latest, expected))
            {
                return;
            }

            await Task.Delay(PollInterval);
        }

        throw new TimeoutException($"Expected SQL result '{expected}', got '{latest}'. Query: {sql}");
    }

    private async Task<Guid> WaitForGuidValueAsync(string sql, object args)
    {
        DateTime expiresAt = DateTime.UtcNow.Add(DefaultTimeout);
        Guid? latest = null;

        while (DateTime.UtcNow < expiresAt)
        {
            await using var connection = new SqlConnection(_sqlConnectionString);
            await connection.OpenAsync();

            latest = await connection.ExecuteScalarAsync<Guid?>(new CommandDefinition(sql, args));

            if (latest.HasValue && latest.Value != Guid.Empty)
            {
                return latest.Value;
            }

            await Task.Delay(PollInterval);
        }

        throw new TimeoutException($"Expected non-empty GUID for query: {sql}. Latest: {latest}");
    }
}
