namespace Lecture12.Patterns;

public interface IRecipeSource
{
    Recipe Find(string name);
}

public class SlowRecipes : IRecipeSource
{
    public int Reads { get; private set; }

    public Recipe Find(string name)
    {
        Reads++;
        return new Recipe(name, 30, []);
    }
}

#region cached
public class CachedRecipes(IRecipeSource inner) : IRecipeSource
{
    private readonly Dictionary<string, Recipe> _cache = [];

    public Recipe Find(string name)
    {
        if (!_cache.TryGetValue(name, out var recipe))
            _cache[name] = recipe = inner.Find(name);

        return recipe;
    }
}
#endregion

#region logged
public class LoggedRecipes(IRecipeSource inner, List<string> log) : IRecipeSource
{
    public Recipe Find(string name)
    {
        log.Add($"looking for {name}");
        return inner.Find(name);
    }
}
#endregion
