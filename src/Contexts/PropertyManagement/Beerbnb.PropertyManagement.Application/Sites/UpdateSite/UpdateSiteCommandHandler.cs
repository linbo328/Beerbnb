using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.Sites;

namespace Beerbnb.PropertyManagement.Application.Sites.UpdateSite;

internal sealed class UpdateSiteCommandHandler(
    ISiteRepository siteRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateSiteCommand>
{
    public async Task<Result> Handle(UpdateSiteCommand request, CancellationToken cancellationToken)
    {
        var siteId = new SiteId(request.SiteId);
        
        var site = await siteRepository.GetAsync(siteId, cancellationToken);

        if (site is null)
        {
            return Result.Failure(SiteErrors.NotFound(siteId));
        }

        var address = Address.Create(
            request.Street,
            request.Suburb,
            request.City,
            request.State,
            request.PostCode,
            request.Country);

        var contactDetails = ContactDetails.Create(PhoneNumber.Create(request.Phone), Email.Create(request.Email));
        
        site.Update(request.Name, request.Description,  address, contactDetails);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}