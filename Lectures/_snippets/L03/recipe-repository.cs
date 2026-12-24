public interface IRecipeRepository : IRepository<Recipe>
{
    Task<int> GetRecipeCountByIngredientIdAsync(Guid ingredientId);
}
