namespace BadDesign;

// Compiles and looks simple, but nothing protects the data. See BadDesignTests.
public class Recipe
{
    public string Name { get; set; } = "";
    public int Duration { get; set; }
    public List<RecipeIngredient> Ingredients { get; set; } = [];
}

public class RecipeIngredient
{
    public string Name { get; set; } = "";
    public decimal Amount { get; set; }
    public string Unit { get; set; } = "";
}
