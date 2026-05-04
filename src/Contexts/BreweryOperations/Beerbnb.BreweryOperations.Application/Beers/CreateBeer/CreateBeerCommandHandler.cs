using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Beers.CreateBeer;

internal sealed class CreateBeerCommandHandler(
    IBeerRepository beerRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateBeerCommand, BeerId>
{
    public async Task<Result<BeerId>> Handle(CreateBeerCommand request, CancellationToken cancellationToken)
    {
        var beer = Beer.Create(
            request.Name,
            request.Style,
            request.Origin,
            request.Brewery,
            request.Abv,
            request.Ibu,
            request.Description);

        beerRepository.Insert(beer);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return beer.Id;
    }
}