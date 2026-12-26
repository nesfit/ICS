using Examples.Domain;

namespace Examples.Solid;

#region fat
public interface ICookBookStorage
{
    Task<Recipe?> GetRecipeAsync(Guid id);
    Task DeleteRecipeAsync(Guid id);
    Task<Ingredient?> GetIngredientAsync(Guid id);
    Task DeleteIngredientAsync(Guid id);
    Task SendByEmailAsync(string address);
}
#endregion

#region small
public interface IRecipeReader
{
    Task<Recipe?> GetRecipeAsync(Guid id);
}
#endregion
