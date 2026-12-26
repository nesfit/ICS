using var dbContext = new CookBookDbContext();

foreach (var ingredient in dbContext.Ingredients)
    Console.WriteLine(ingredient);
