using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Lecture12.Patterns;

#region null-object
public class RecipeImport(ILogger? logger = null)
{
    private readonly ILogger _logger = logger ?? NullLogger.Instance;

    public int Run(string[] names)
    {
        _logger.LogInformation("Importing {Count} recipes", names.Length);
        return names.Length;
    }
}
#endregion
