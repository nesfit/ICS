using CookBook.ConsoleApp;
using CookBook.Domain;

RecipeBook recipeBook = SampleData.CreateRecipeBook();
string command = args.Length > 0 ? args[0] : "help";

switch (command)
{
    case "list":
        PrintList(recipeBook.GetAll());
        break;
    case "find":
        string text = args.Length > 1 ? args[1] : "";
        PrintList(recipeBook.FindByName(text));
        break;
    case "show":
        PrintDetail(recipeBook.GetAll(), args.Length > 1 ? args[1] : null);
        break;
    default:
        Console.WriteLine("Commands: list, find <text>, show <number>");
        break;
}

static void PrintList(IReadOnlyList<Recipe> recipes)
{
    if (recipes.Count == 0)
        Console.WriteLine("No recipes found.");

    for (int i = 0; i < recipes.Count; i++)
        Console.WriteLine($"{i + 1}. {recipes[i].Name} ({recipes[i].Type}, {recipes[i].Duration.TotalMinutes} min)");
}

static void PrintDetail(IReadOnlyList<Recipe> recipes, string? input)
{
    if (!int.TryParse(input, out int number) || number < 1 || number > recipes.Count)
    {
        Console.WriteLine("There is no such recipe. Example: show 1");
        return;
    }

    Recipe recipe = recipes[number - 1];
    Console.WriteLine($"{recipe.Name} ({recipe.Type}, {recipe.Duration.TotalMinutes} min)");

    foreach (RecipeIngredient item in recipe.Ingredients)
        Console.WriteLine($"- {item.Ingredient.Name}: {item.Amount} {item.Unit}");
}
