namespace CookBook.Domain.Shared;

public interface IValueObject<TValue>
{
    TValue Value { get; }
}
