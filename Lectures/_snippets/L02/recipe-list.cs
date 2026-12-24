private readonly List<RecipeIngredient> _ingredients = [];
public IReadOnlyList<RecipeIngredient> Ingredients => _ingredients.AsReadOnly();
