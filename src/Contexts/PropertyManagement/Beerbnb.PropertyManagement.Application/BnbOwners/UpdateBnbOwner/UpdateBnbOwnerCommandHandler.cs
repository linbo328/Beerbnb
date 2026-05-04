using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.BnbOwners;

namespace Beerbnb.PropertyManagement.Application.BnbOwners.UpdateBnbOwner;

internal sealed class UpdateBnbOwnerCommandHandler(
    IBnbOwnerRepository bnbOwnerRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateBnbOwnerCommand>
{
    public async Task<Result> Handle(UpdateBnbOwnerCommand command, CancellationToken cancellationToken)
    {
        BnbOwner? bnbOwner = await bnbOwnerRepository.GetByUserIdAsync(command.UserId, cancellationToken);

        if (bnbOwner is null)
        {
            return Result.Failure(BnbOwnerErrors.NotFound(command.UserId));
        }

        bnbOwner.Update(command.FirstName, command.LastName);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
