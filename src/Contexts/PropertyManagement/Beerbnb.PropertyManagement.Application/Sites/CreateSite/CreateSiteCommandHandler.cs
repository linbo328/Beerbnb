using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.Sites;

namespace Beerbnb.PropertyManagement.Application.Sites.CreateSite;

internal sealed class CreateSiteCommandHandler(
    ISiteRepository siteRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateSiteCommand>
{
    public async Task<Result> Handle(CreateSiteCommand request, CancellationToken cancellationToken)
    {
        var address = Address.Create(
            request.Street,
            request.Suburb,
            request.City,
            request.State,
            request.PostCode,
            request.Country);

        var contactDetails = ContactDetails.Create(request.Phone, request.Email);


        var site = Site.Create(
            request.BnbOwnerId,
            request.Name,
            request.Description,
            address,
            contactDetails);

        siteRepository.Insert(site);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}