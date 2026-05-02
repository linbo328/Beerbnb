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
}
