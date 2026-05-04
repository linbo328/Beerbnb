using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.BnbOwners;

namespace Beerbnb.PropertyManagement.Application.BnbOwners.CreateBnbOwner;

internal sealed class CreateBnbOwnerCommandHandler(
    IBnbOwnerRepository bnbOwnerRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateBnbOwnerCommand>
{
    public async Task<Result> Handle(CreateBnbOwnerCommand command, CancellationToken cancellationToken)
    {
        BnbOwner? existing = await bnbOwnerRepository.GetByUserIdAsync(command.UserId, cancellationToken);

        if (existing is not null)
        {
            return Result.Success();
        }

        BnbOwner bnbOwner = BnbOwner.Create(
            command.UserId,
            command.Email,
            command.FirstName,
            command.LastName);

        bnbOwnerRepository.Insert(bnbOwner);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
