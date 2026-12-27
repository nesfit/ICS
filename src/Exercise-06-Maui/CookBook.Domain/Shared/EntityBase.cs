namespace CookBook.Domain.Shared;

public abstract record EntityBase(Guid Id) : IEntity;
