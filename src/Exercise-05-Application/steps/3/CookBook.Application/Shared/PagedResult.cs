namespace CookBook.Application.Shared;

/// <summary>
/// One page, and the number of all items, so that the screen knows how many pages there are.
/// </summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalItemsCount);
