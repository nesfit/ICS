public void AddIngredient(RecipeIngredient ingredient)
{
    if (_ingredients.Count >= MaxIngredients)
        throw new CookBookException($"Recipe can have at most {MaxIngredients} ingredients.");

    _ingredients.Add(ingredient);
}
