public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
{
    var recipe = await recipeRepository.GetByIdAsync(id);
    if (recipe is null)
        return Result.Failure(RecipeErrors.RecipeNotFoundError(id));

    recipeRepository.Delete(recipe);
    await dbContext.SaveChangesAsync(cancellationToken);

    return Result.Success();
}
