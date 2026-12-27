namespace Lecture12.Patterns;

#region parent
public abstract class ExportCommand
{
    public string Run(Recipe recipe)
    {
        var exporter = CreateExporter();
        return exporter.Export(recipe);
    }

    protected abstract IRecipeExporter CreateExporter();
}
#endregion

#region child
public class ExportToMarkdown : ExportCommand
{
    protected override IRecipeExporter CreateExporter() => new MarkdownExporter();
}
#endregion
