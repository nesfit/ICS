using CookBook.ConsoleApp;

var recipeBook = SampleData.CreateRecipeBook();
var menu = new Menu(recipeBook);

menu.Run();
