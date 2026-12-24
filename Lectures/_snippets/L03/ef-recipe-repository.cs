public override async Task<Recipe?> GetByIdAsync(Guid id)
    => await DbSet
        .Include(recipe => recipe.Ingredients)
        .Include(recipe => recipe.Reviews)
        .SingleOrDefaultAsync(recipe => recipe.Id == id);
