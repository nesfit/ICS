namespace Lecture12.Patterns;

#region interface
public interface IRecipeExporter
{
    string Export(Recipe recipe);
}

public class TextExporter : IRecipeExporter
{
    public string Export(Recipe recipe) => $"{recipe.Name} ({recipe.Minutes} min)";
}

public class MarkdownExporter : IRecipeExporter
{
    public string Export(Recipe recipe) => $"# {recipe.Name}";
}
#endregion
