namespace CookBook.Domain;

/// <summary>
/// An ingredient used in a recipe, for example 200 g of flour.
/// </summary>
public class RecipeIngredient
{
    public Ingredient Ingredient { get; }
    public decimal Amount { get; }
    public MeasurementUnit Unit { get; }

    public RecipeIngredient(Ingredient ingredient, decimal amount, MeasurementUnit unit)
    {
        if (amount <= 0)
            throw new CookBookException("Ingredient amount must be positive.");

        Ingredient = ingredient;
        Amount = amount;
        Unit = unit;
    }
}
