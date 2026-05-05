using Beerbnb.Booking.Application.Bookings.CreateBooking;
using Beerbnb.BreweryOperations.Application.Beers.CreateBeer;
using Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;
using Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Application.BnbOwners.CreateBnbOwner;
using Beerbnb.PropertyManagement.Application.Listings.CreateBnbListing;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Application.Sites.CreateSite;
using Beerbnb.Reviews.Application.Reviews.CreateBnbReview;
using Beerbnb.Reviews.Application.Reviews.CreateBreweryReview;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace Beerbnb.Api.Extensions;

internal static class SeedTestDataExtensions
{
    public static void MapDevSeedEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("dev/seed", async (
            IHostEnvironment env,
            ICommandHandler<CreateBnbOwnerCommand> createOwnerHandler,
            ICommandHandler<CreateSiteCommand> createSiteHandler,
            ICommandHandler<CreateBreweryCommand, Guid> createBreweryHandler,
            ICommandHandler<CreateBeerCommand, Guid> createBeerHandler,
            ICommandHandler<AddBeerToBreweryCommand> addBeerHandler,
            ICommandHandler<CreateBnbListingCommand, Guid> createListingHandler,
            ICommandHandler<CreateBookingCommand, Guid> createBookingHandler,
            ICommandHandler<CreateBnbReviewCommand, Guid> createBnbReviewHandler,
            ICommandHandler<CreateBreweryReviewCommand, Guid> createBreweryReviewHandler,
            CancellationToken cancellationToken) =>
        {
            if (!env.IsDevelopment())
            {
                return Results.NotFound();
            }

            var result = await SeedTestDataAsync(
                createOwnerHandler,
                createSiteHandler,
                createBreweryHandler,
                createBeerHandler,
                addBeerHandler,
                createListingHandler,
                createBookingHandler,
                createBnbReviewHandler,
                createBreweryReviewHandler,
                cancellationToken);

            return Results.Ok(new
            {
                message = "Seed data inserted successfully",
                result.BnbOwners,
                result.Sites,
                result.Breweries,
                result.Beers,
                result.BeerOfferings,
                result.Listings,
                result.Bookings,
                result.Reviews
            });
        })
        .AllowAnonymous()
        .WithTags("Development");
    }

    private static async Task<SeedResult> SeedTestDataAsync(
        ICommandHandler<CreateBnbOwnerCommand> createOwner,
        ICommandHandler<CreateSiteCommand> createSite,
        ICommandHandler<CreateBreweryCommand, Guid> createBrewery,
        ICommandHandler<CreateBeerCommand, Guid> createBeer,
        ICommandHandler<AddBeerToBreweryCommand> addBeer,
        ICommandHandler<CreateBnbListingCommand, Guid> createListing,
        ICommandHandler<CreateBookingCommand, Guid> createBooking,
        ICommandHandler<CreateBnbReviewCommand, Guid> createBnbReview,
        ICommandHandler<CreateBreweryReviewCommand, Guid> createBreweryReview,
        CancellationToken ct)
    {
        var result = new SeedResult();

        // ── Owners ──────────────────────────────────────────────────
        Guid sarahId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        Guid mikeId  = Guid.Parse("22222222-2222-2222-2222-222222222222");

        await createOwner.Handle(new CreateBnbOwnerCommand(sarahId, "sarahconnor@beerbnb.co.nz", "Sarah", "O'Connor"), ct);
        await createOwner.Handle(new CreateBnbOwnerCommand(mikeId,  "mikebrewer@beerbnb.co.nz",   "Mike",  "Brewer"), ct);
        result.BnbOwners = 2;

        // ── Sites ───────────────────────────────────────────────────
        Guid hopGardenSiteId  = Guid.Parse("a1111111-1111-1111-1111-111111111111");
        Guid grainLoftSiteId  = Guid.Parse("a2222222-2222-2222-2222-222222222222");

        await createSite.Handle(new CreateSiteCommand(
            sarahId, "The Hop Garden", "A lush garden retreat with six boutique rooms overlooking our hop yard",
            "42 Vineyard Lane", "Grey Lynn", "Auckland", null, "1021", "New Zealand",
            "+6495551234", "stay@hopgarden.co.nz"), ct);

        await createSite.Handle(new CreateSiteCommand(
            mikeId, "The Grain Loft", "Industrial-chic loft apartments above a working craft brewery",
            "18 Malt Street", "Te Aro", "Wellington", null, "6011", "New Zealand",
            "+6445555678", "hello@grainloft.co.nz"), ct);
        result.Sites = 2;

        // ── Breweries ───────────────────────────────────────────────
        Guid hopGardenBreweryId  = Guid.Parse("b1111111-1111-1111-1111-111111111111");
        Guid grainLoftBreweryId  = Guid.Parse("b2222222-2222-2222-2222-222222222222");

        await createBrewery.Handle(new CreateBreweryCommand(
            hopGardenSiteId, "Hop Garden Brewing",
            "Small-batch brewery crafting hop-forward ales from our own estate-grown hops",
            new TimeRange(new Time(12, 0), new Time(20, 0))), ct);

        await createBrewery.Handle(new CreateBreweryCommand(
            grainLoftSiteId, "Grain Loft Brewing",
            "Wellington's finest experimental brewery — we push boundaries in every glass",
            new TimeRange(new Time(11, 0), new Time(22, 0))), ct);
        result.Breweries = 2;

        // ── Beers ───────────────────────────────────────────────────
        Guid[] hopGardenBeers = [
            Guid.Parse("c1111111-1111-1111-1111-111111111111"),
            Guid.Parse("c1111111-1111-1111-1111-111111111112"),
            Guid.Parse("c1111111-1111-1111-1111-111111111113"),
        ];

        Guid[] grainLoftBeers = [
            Guid.Parse("c2222222-2222-2222-2222-222222222221"),
            Guid.Parse("c2222222-2222-2222-2222-222222222222"),
            Guid.Parse("c2222222-2222-2222-2222-222222222223"),
        ];

        await createBeer.Handle(new CreateBeerCommand(
            "Pacific Haze", BeerStyle.Ipa, BeerOrigin.LocalBrew, "Hop Garden Brewing",
            6.5m, 55, "A juicy New England IPA bursting with tropical fruit notes — passionfruit, mango, and a whisper of pine"), ct);
        await createBeer.Handle(new CreateBeerCommand(
            "Orchard Gold", BeerStyle.Ale, BeerOrigin.LocalBrew, "Hop Garden Brewing",
            4.8m, 25, "Golden ale brewed with heritage apples from our orchard — crisp, refreshing, and gently sweet"), ct);
        await createBeer.Handle(new CreateBeerCommand(
            "Midnight Porter", BeerStyle.Porter, BeerOrigin.LocalBrew, "Hop Garden Brewing",
            5.6m, 32, "Rich and smooth with layers of chocolate, coffee, and a hint of vanilla from barrel aging"), ct);
        await createBeer.Handle(new CreateBeerCommand(
            "Capital IPA", BeerStyle.Ipa, BeerOrigin.LocalBrew, "Grain Loft Brewing",
            7.2m, 70, "Wellington's boldest — a resinous West Coast IPA packing grapefruit, pine, and a bone-dry finish"), ct);
        await createBeer.Handle(new CreateBeerCommand(
            "Cloudburst Sour", BeerStyle.Sour, BeerOrigin.LocalBrew, "Grain Loft Brewing",
            4.2m, 8, "Tart and funky sour ale conditioned on raspberries and hibiscus — like summer in a glass"), ct);
        await createBeer.Handle(new CreateBeerCommand(
            "Dark Roast Stout", BeerStyle.Stout, BeerOrigin.Imported, "Grain Loft Brewing",
            8.0m, 40, "Imperial stout brewed with locally roasted coffee and cacao nibs — decadent and warming"), ct);
        result.Beers = 6;

        // ── Beer Offerings ──────────────────────────────────────────
        await addBeer.Handle(new AddBeerToBreweryCommand(
            hopGardenBreweryId, hopGardenBeers[0], PourSize.Taster,
            Money.Create(4.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            hopGardenBreweryId, hopGardenBeers[0], PourSize.Pint,
            Money.Create(12.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            hopGardenBreweryId, hopGardenBeers[1], PourSize.Pint,
            Money.Create(10.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            hopGardenBreweryId, hopGardenBeers[2], PourSize.HalfPint,
            Money.Create(7.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            hopGardenBreweryId, hopGardenBeers[2], PourSize.Pint,
            Money.Create(13.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            grainLoftBreweryId, grainLoftBeers[0], PourSize.Taster,
            Money.Create(5.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            grainLoftBreweryId, grainLoftBeers[0], PourSize.Pint,
            Money.Create(14.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            grainLoftBreweryId, grainLoftBeers[1], PourSize.HalfPint,
            Money.Create(6.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            grainLoftBreweryId, grainLoftBeers[2], PourSize.Pint,
            Money.Create(15.0m, Currency.Nzd)), ct);
        await addBeer.Handle(new AddBeerToBreweryCommand(
            grainLoftBreweryId, grainLoftBeers[2], PourSize.Flight,
            Money.Create(9.0m, Currency.Nzd)), ct);
        result.BeerOfferings = 10;

        // ── Listings ────────────────────────────────────────────────
        Guid[] hopGardenListings = [
            Guid.Parse("d1111111-1111-1111-1111-111111111111"),
            Guid.Parse("d1111111-1111-1111-1111-111111111112"),
        ];
        Guid[] grainLoftListings = [
            Guid.Parse("d2222222-2222-2222-2222-222222222221"),
            Guid.Parse("d2222222-2222-2222-2222-222222222222"),
        ];

        await createListing.Handle(new CreateBnbListingCommand(
            hopGardenSiteId, "The Hop Suite", "King bed with private balcony overlooking the hop yard — our flagship room",
            2, 1, 1, 280m, "NZD", 50m, "NZD",
            14, 0, 10, 0, (int)CancellationPolicy.Flexible), ct);
        await createListing.Handle(new CreateBnbListingCommand(
            hopGardenSiteId, "The Garden Room", "Queen bed with French doors opening onto the rose garden",
            2, 1, 1, 220m, "NZD", 40m, "NZD",
            15, 0, 11, 0, (int)CancellationPolicy.Moderate), ct);
        await createListing.Handle(new CreateBnbListingCommand(
            grainLoftSiteId, "The Brewer's Loft", "Spacious loft with exposed brick, copper fixtures, and a claw-foot tub",
            4, 2, 1, 320m, "NZD", 60m, "NZD",
            14, 0, 11, 0, (int)CancellationPolicy.Flexible), ct);
        await createListing.Handle(new CreateBnbListingCommand(
            grainLoftSiteId, "The Malt Suite", "Cozy suite with a mezzanine bedroom and views of the brewery floor below",
            2, 1, 1, 240m, "NZD", 45m, "NZD",
            15, 0, 10, 0, (int)CancellationPolicy.Strict), ct);
        result.Listings = 4;

        // ── Bookings ────────────────────────────────────────────────
        Guid booking1Id = Guid.Parse("e1111111-1111-1111-1111-111111111111");
        Guid booking2Id = Guid.Parse("e2222222-2222-2222-2222-222222222222");

        var futureCheckIn  = new DateTime(DateTime.UtcNow.Year, 7, 15, 14, 0, 0, DateTimeKind.Utc);
        var futureCheckOut = futureCheckIn.AddDays(3);

        await createBooking.Handle(new CreateBookingCommand(
            sarahId, hopGardenListings[0], hopGardenSiteId, 2,
            new DateTimeRange(futureCheckIn, futureCheckOut),
            Money.Create(840m, Currency.Nzd),
            Money.Create(100m, Currency.Nzd)), ct);

        var futureCheckIn2  = new DateTime(DateTime.UtcNow.Year, 8, 20, 15, 0, 0, DateTimeKind.Utc);
        var futureCheckOut2 = futureCheckIn2.AddDays(2);

        await createBooking.Handle(new CreateBookingCommand(
            mikeId, grainLoftListings[0], grainLoftSiteId, 1,
            new DateTimeRange(futureCheckIn2, futureCheckOut2),
            Money.Create(640m, Currency.Nzd),
            null), ct);
        result.Bookings = 2;

        // ── Reviews ─────────────────────────────────────────────────
        await createBnbReview.Handle(new CreateBnbReviewCommand(
            sarahId, hopGardenListings[0], booking1Id, 5,
            5, 5, 5, 4, 5, 4,
            "Absolutely stunning stay! The hop yard view at sunrise was magical. Sarah was an incredible host — " +
            "fresh hop-infused welcome drink on arrival, and the room smelled of cedar and pine. Best sleep I've had in months."), ct);
        await createBnbReview.Handle(new CreateBnbReviewCommand(
            mikeId, grainLoftListings[0], booking2Id, 4,
            4, 4, 5, 3, 4, 4,
            "Loved the industrial vibe and the brewery tour was a highlight. Room a bit noisy above the bottling line " +
            "in the morning but the complimentary tasting flight more than made up for it."), ct);
        await createBreweryReview.Handle(new CreateBreweryReviewCommand(
            sarahId, grainLoftBreweryId, 5,
            5, 4, 5, 5,
            "Some of the most innovative beer I've ever tasted. The Cloudburst Sour is a revelation — " +
            "perfect balance of tart and sweet. Graham the brewer clearly loves what he does."), ct);
        result.Reviews = 3;

        return result;
    }

    private sealed class SeedResult
    {
        public int BnbOwners { get; set; }
        public int Sites { get; set; }
        public int Breweries { get; set; }
        public int Beers { get; set; }
        public int BeerOfferings { get; set; }
        public int Listings { get; set; }
        public int Bookings { get; set; }
        public int Reviews { get; set; }
    }
}
