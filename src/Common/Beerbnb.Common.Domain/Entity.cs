namespace Beerbnb.Common.Domain;

public abstract class Entity<TId> : IEntity<TId>
{
    public TId Id { get; protected set; } = default!;
    object IEntity.Id => Id!;

    protected Entity()
    {
    }

    protected Entity(TId id)
    {
        Id = id;
    }
}
