using CookBook.ConsoleApp;
using CookBook.Domain;
using CookBook.Export;

RecipeBook recipeBook = SampleData.CreateRecipeBook();
IRecipeExporter[] exporters = [new TextExporter(), new JsonExporter(), new MarkdownExporter()];
string command = args.Length > 0 ? args[0] : "help";

try
{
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
        case "export":
            IRecipeExporter exporter = FindExporter(exporters, args.Length > 1 ? args[1] : "text");
            Console.WriteLine(exporter.Export(recipeBook.GetAll()));
            break;
        case "import":
            string path = args.Length > 1 ? args[1] : "";
            if (!File.Exists(path))
                throw new CookBookException($"The file '{path}' does not exist.");

            recipeBook.RecipeAdded += OnRecipeAdded;
            foreach (Recipe recipe in new JsonImporter().Import(File.ReadAllText(path)))
                recipeBook.Add(recipe);

            PrintList(recipeBook.GetAll());
            break;
        default:
            Console.WriteLine("Commands: list, find <text>, show <number>, export <format>, import <file>");
            break;
    }
}
catch (CookBookException exception)
{
    Console.WriteLine($"Error: {exception.Message}");
}

static void OnRecipeAdded(object? sender, RecipeAddedEventArgs e)
    => Console.WriteLine($"+ {e.Recipe.Name}");

static IRecipeExporter FindExporter(IRecipeExporter[] exporters, string format)
{
    foreach (IRecipeExporter exporter in exporters)
    {
        if (exporter.Format == format)
            return exporter;
    }

    throw new UnknownFormatException(format);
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
