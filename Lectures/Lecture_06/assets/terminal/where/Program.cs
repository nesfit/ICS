using var dbContext = new CookBookDbContext();

IEnumerable<Recipe> recipes = dbContext.Recipes;

var quick = recipes.Where(recipe => recipe.Minutes <= 5).ToList();

int loaded = dbContext.ChangeTracker.Entries().Count();
Console.WriteLine($"Loaded {loaded} recipes, needed {quick.Count}.");
