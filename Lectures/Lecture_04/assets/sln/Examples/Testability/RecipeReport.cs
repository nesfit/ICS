using Examples.Domain;

namespace Examples.Testability
{
    public interface IRecipeSource
    {
        IReadOnlyList<Recipe> GetAll();
    }

    #region testable
    public class RecipeReport(IRecipeSource source, TimeProvider timeProvider)
    {
        public string Create()
        {
            var now = timeProvider.GetUtcNow();
            var count = source.GetAll().Count(recipe => recipe.IsNew(now));

            return $"New this week: {count}";
        }
    }
    #endregion
}

namespace Examples.Testability.Before
{
    public class FileRecipeSource(string path) : IRecipeSource
    {
        public IReadOnlyList<Recipe> GetAll()
            => File.ReadLines(path)
                .Select(line => Recipe.Create(RecipeName.CreateObject(line).Value, [Guid.NewGuid()], File.GetLastWriteTimeUtc(path)).Value)
                .ToList();
    }

    #region untestable
    public class RecipeReport
    {
        public string Create()
        {
            var source = new FileRecipeSource("recipes.txt");
            var now = DateTimeOffset.UtcNow;
            var count = source.GetAll().Count(recipe => recipe.IsNew(now));

            return $"New this week: {count}";
        }
    }
    #endregion
}
