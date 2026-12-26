namespace Examples.Testability;

public static class RecipeFile
{
    public static void Save(string path, IEnumerable<string> names)
        => File.WriteAllText(path, string.Join('\n', names));
}
