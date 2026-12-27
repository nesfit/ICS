using CookBook.Application.Shared;
using CookBook.Domain;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Recipes;

public class RecipeService(
    IRecipeRepository recipeRepository,
    IIngredientRepository ingredientRepository,
    ICookBookDbContext dbContext,
    TimeProvider timeProvider)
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

    #region detail
    public async Task<Result<RecipeDetailResponse>> GetDetailAsync(Guid id)
    {
        var detail = await dbContext.Recipes
            .AsNoTracking()
            .Where(recipe => recipe.Id == id)
            .Select(recipe => new RecipeDetailResponse(
                recipe.Id,
                recipe.Name,
                recipe.Duration.Value,
                recipe.Ingredients
                    .Join(dbContext.Ingredients, entry => entry.IngredientId, ingredient => ingredient.Id,
                        (entry, ingredient) => new RecipeDetailIngredientResponse(ingredient.Name, entry.Amount.Value, entry.Unit))
                    .ToList(),
                recipe.Cookings
                    .OrderByDescending(cooking => cooking.Day)
                    .Select(cooking => cooking.Day)
                    .ToList()))
            .SingleOrDefaultAsync();

        return detail is null
            ? Result.Failure<RecipeDetailResponse>(RecipeErrors.RecipeNotFoundError(id))
            : Result.Success(detail);
    }
    #endregion

    #region cooked
    public async Task<Result> MarkCookedAsync(Guid id, DateOnly day)
    {
        var recipe = await recipeRepository.GetByIdAsync(id);
        if (recipe is null)
            return Result.Failure(RecipeErrors.RecipeNotFoundError(id));

        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
        var result = recipe.MarkCooked(day, today);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync();
        return Result.Success();
    }
    #endregion

    #region create
    public async Task<Result<Guid>> CreateAsync(RecipeCreateRequest request)
    {
        var ingredientIds = request.Ingredients.Select(ingredient => ingredient.IngredientId).ToList();
        var missingIds = await ingredientRepository.GetMissingIdsAsync(ingredientIds);
        if (missingIds.Count > 0)
            return Result.Failure<Guid>(IngredientErrors.IngredientNotFoundError(missingIds[0]));

        var result = Recipe.Create(request.Name, request.Duration, request.Ingredients);
        if (result.IsFailure)
            return Result.Failure<Guid>(result.Error);

        recipeRepository.Add(result.Value);
        await dbContext.SaveChangesAsync();

        return Result.Success(result.Value.Id);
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
