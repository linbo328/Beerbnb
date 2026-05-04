using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;

internal sealed class CreateBreweryCommandHandler(
    IBreweryRepository breweryRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateBreweryCommand, BreweryId>
{
    public async Task<Result<BreweryId>> Handle(CreateBreweryCommand request, CancellationToken cancellationToken)
    {
        var brewery = Brewery.Create(
            request.SiteId,
            request.Name,
            request.Description,
            request.TastingRoomHours);

        breweryRepository.Insert(brewery);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return brewery.Id;
    }
}