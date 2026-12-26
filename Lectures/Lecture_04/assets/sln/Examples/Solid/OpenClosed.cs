using System.Text.Json;

namespace Examples.Solid;

public class SwitchExport
{
    #region switch
    public string Export(string format, string[] names)
    {
        switch (format)
        {
            case "text": return string.Join('\n', names);
            case "json": return JsonSerializer.Serialize(names);
            default: throw new ArgumentException(format);
        }
    }
    #endregion
}

public interface IRecipeExporter
{
    string Format { get; }
    string Export(string[] names);
}

#region markdown
public class MarkdownExporter : IRecipeExporter
{
    public string Format => "markdown";
    public string Export(string[] names) => "- " + string.Join("\n- ", names);
}
#endregion
