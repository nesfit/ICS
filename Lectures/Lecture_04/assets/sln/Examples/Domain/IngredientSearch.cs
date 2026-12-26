namespace Examples.Domain;

public static class IngredientSearch
{
    public static IEnumerable<string> Find(IEnumerable<string> names, string text)
        => names.Where(name => name.Contains(text, StringComparison.OrdinalIgnoreCase));
}
