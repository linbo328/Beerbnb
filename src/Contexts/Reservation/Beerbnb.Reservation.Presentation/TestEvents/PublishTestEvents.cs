using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Reservation.Application.Reservations.ExpireReservation;
using Beerbnb.Reservation.Integration;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace Beerbnb.Reservation.Presentation.TestEvents;

internal sealed class PublishTestEvents : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("test/events/inventory-held", async (
                InventoryHeldRequest request,
                IHostEnvironment environment,
                IEventBus eventBus) =>
            {
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                await eventBus.PublishAsync(new InventoryHeldIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    request.ReservationId,
                    request.HoldId ?? Guid.NewGuid()));

                return Results.Accepted();
            })
            .AllowAnonymous()
            .WithTags("TestEvents");

        app.MapPost("test/events/payment-captured", async (
                PaymentCapturedRequest request,
                IHostEnvironment environment,
                IEventBus eventBus) =>
            {
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                await eventBus.PublishAsync(new PaymentCapturedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    request.ReservationId,
                    request.PaymentId ?? Guid.NewGuid(),
                    request.CapturedAmount));

                return Results.Accepted();
            })
            .AllowAnonymous()
            .WithTags("TestEvents");

        app.MapPost("test/events/reservation-requested", async (
                ReservationRequestedRequest request,
                IHostEnvironment environment,
                IEventBus eventBus) =>
            {
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                await eventBus.PublishAsync(new ReservationRequestedIntegrationEvent(
                    request.EventId ?? Guid.NewGuid(),
                    DateTime.UtcNow,
                    request.ReservationId,
                    request.ListingId,
                    request.GuestId,
                    request.CheckIn,
                    request.CheckOut,
                    request.GuestCount,
                    request.Amount,
                    request.BrewSelectionRequired));

                return Results.Accepted();
            })
            .AllowAnonymous()
            .WithTags("TestEvents");

        app.MapPost("test/events/reservation-pending-payment", async (
                ReservationPendingPaymentRequest request,
                IHostEnvironment environment,
                IEventBus eventBus) =>
            {
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                await eventBus.PublishAsync(new ReservationPendingPaymentIntegrationEvent(
                    request.EventId ?? Guid.NewGuid(),
                    DateTime.UtcNow,
                    request.ReservationId,
                    request.ListingId,
                    request.GuestId,
                    request.Amount));

                return Results.Accepted();
            })
            .AllowAnonymous()
            .WithTags("TestEvents");

        app.MapPost("test/events/reservation-cancelled", async (
                ReservationCancelledRequest request,
                IHostEnvironment environment,
                IEventBus eventBus) =>
            {
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                await eventBus.PublishAsync(new ReservationCancelledIntegrationEvent(
                    request.EventId ?? Guid.NewGuid(),
                    DateTime.UtcNow,
                    request.ReservationId,
                    request.ListingId,
                    request.GuestId,
                    request.Reason ?? "test_cancelled"));

                return Results.Accepted();
            })
            .AllowAnonymous()
            .WithTags("TestEvents");

        app.MapPost("test/reservations/{id:guid}/expire", async (
                Guid id,
                ExpireReservationRequest request,
                IHostEnvironment environment,
                ISender sender) =>
            {
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                await sender.Send(new ExpireReservationCommand(id, request.Reason ?? "test_expire"));

                return Results.Accepted();
            })
            .AllowAnonymous()
            .WithTags("TestEvents");
    }

    internal sealed class InventoryHeldRequest
    {
        public Guid ReservationId { get; init; }
        public Guid? HoldId { get; init; }
    }

    internal sealed class PaymentCapturedRequest
    {
        public Guid ReservationId { get; init; }
        public Guid? PaymentId { get; init; }
        public decimal CapturedAmount { get; init; }
    }

    internal sealed class ExpireReservationRequest
    {
        public string? Reason { get; init; }
    }

    internal sealed class ReservationRequestedRequest
    {
        public Guid? EventId { get; init; }
        public Guid ReservationId { get; init; }
        public Guid ListingId { get; init; }
        public Guid GuestId { get; init; }
        public DateOnly CheckIn { get; init; }
        public DateOnly CheckOut { get; init; }
        public int GuestCount { get; init; }
        public decimal Amount { get; init; }
        public bool BrewSelectionRequired { get; init; }
    }

    internal sealed class ReservationPendingPaymentRequest
    {
        public Guid? EventId { get; init; }
        public Guid ReservationId { get; init; }
        public Guid ListingId { get; init; }
        public Guid GuestId { get; init; }
        public decimal Amount { get; init; }
    }

    internal sealed class ReservationCancelledRequest
    {
        public Guid? EventId { get; init; }
        public Guid ReservationId { get; init; }
        public Guid ListingId { get; init; }
        public Guid GuestId { get; init; }
        public string? Reason { get; init; }
    }
}
