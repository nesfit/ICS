namespace Lecture12.Patterns;

#region builder
public class RecipeBuilder
{
    private string _name = "Soup";
    private int _minutes = 30;
    private readonly List<string> _ingredients = [];

    public RecipeBuilder Named(string name) { _name = name; return this; }
    public RecipeBuilder Taking(int minutes) { _minutes = minutes; return this; }
    public RecipeBuilder With(string ingredient) { _ingredients.Add(ingredient); return this; }

    public Recipe Build() => new(_name, _minutes, [.. _ingredients]);
}
#endregion
