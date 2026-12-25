using CookBook.Domain;

namespace CookBook.Export;

public class MarkdownExporter : LineExporter
{
    public override string Format => "markdown";

    protected override string FormatRecipe(Recipe recipe) => $"\n## {recipe.Name}\n";
}
