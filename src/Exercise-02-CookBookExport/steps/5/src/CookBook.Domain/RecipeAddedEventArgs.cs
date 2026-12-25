namespace CookBook.Domain;

public class RecipeAddedEventArgs(Recipe recipe) : EventArgs
{
    public Recipe Recipe { get; } = recipe;
}
