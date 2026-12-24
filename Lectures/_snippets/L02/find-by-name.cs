public IReadOnlyList<Recipe> FindByName(string text)
    => _recipes
        .Where(recipe => recipe.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
        .OrderBy(recipe => recipe.Name)
        .ToList();
