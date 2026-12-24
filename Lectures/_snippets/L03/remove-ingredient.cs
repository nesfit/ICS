public Result RemoveIngredientByEntryId(Guid entryId)
{
    var idx = _ingredients.FindIndex(i => i.Id == entryId);

    if (idx < 0)
        return Result.Failure(RecipeErrors.RecipeIngredientByEntryIdNotFoundError(entryId, Id));

    if (_ingredients.Count == MinIngredients)
        return Result.Failure(RecipeErrors.RecipeMinimumNumberOfIngredientsError(Id));

    _ingredients.RemoveAt(idx);
    return Result.Success();
}
