namespace Beerbnb.Common.Domain;

public interface IEntity
{
    object Id { get; }
}

public interface IEntity<out TId> : IEntity
{
    new TId Id { get; }
}