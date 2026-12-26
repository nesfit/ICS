using CookBook.Application.Shared;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Recipes;

public class RecipeService(ICookBookDbContext dbContext)
{
    #region list
    public async Task<PagedResult<RecipeListResponse>> GetListAsync(RecipeFilter filter, PagingOptions paging)
    {
        var query = ApplyFilter(dbContext.Recipes.AsNoTracking(), filter);

        var totalItemsCount = await query.CountAsync();

        var items = await ApplySorting(query, filter)
            .Skip(paging.PageIndex * paging.PageSize)
            .Take(paging.PageSize)
            .Select(recipe => new RecipeListResponse(
                recipe.Id,
                recipe.Name,
                recipe.Duration.Value,
                recipe.Ingredients.Count))
            .ToListAsync();

        return new PagedResult<RecipeListResponse>(items, totalItemsCount);
    }
    #endregion

    #region filter
    private static IQueryable<Recipe> ApplyFilter(IQueryable<Recipe> query, RecipeFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(recipe => EF.Functions.Like((string)recipe.Name, $"%{filter.Name}%"));

        if (filter.MaximalDuration is { } maximum)
            query = query.Where(recipe => recipe.Duration <= maximum);

        return query;
    }
    #endregion

    #region sorting
    private static IQueryable<Recipe> ApplySorting(IQueryable<Recipe> query, RecipeFilter filter)
    {
        var sorted = (filter.SortParameter, filter.IsSortDescending) switch
        {
            (RecipeSortParameter.Duration, false) => query.OrderBy(recipe => recipe.Duration),
            (RecipeSortParameter.Duration, true) => query.OrderByDescending(recipe => recipe.Duration),
            (_, false) => query.OrderBy(recipe => recipe.Name),
            (_, true) => query.OrderByDescending(recipe => recipe.Name)
        };

        return sorted.ThenBy(recipe => recipe.Id);
    }
    #endregion
}
