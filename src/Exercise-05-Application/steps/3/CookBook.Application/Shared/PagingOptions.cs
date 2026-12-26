namespace CookBook.Application.Shared;

/// <summary>
/// Which page the user wants to see. The first page has the index 0.
/// </summary>
public record PagingOptions(int PageIndex = 0, int PageSize = 10);
