namespace Lecture06.Tests;

public class OperatorTests
{
    private readonly List<Meal> meals = Meals.Create();

    [Fact]
    public void ByHandAndByLinq_AreTheSame()
    {
        #region by-hand
        var quick = new List<Meal>();
        foreach (var meal in meals)
        {
            if (meal.Minutes <= 30)
                quick.Add(meal);
        }

        quick.Sort((a, b) => a.Minutes.CompareTo(b.Minutes));

        var names = new List<string>();
        foreach (var meal in quick)
            names.Add(meal.Name);
        #endregion

        #region by-linq
        var result = meals
            .Where(meal => meal.Minutes <= 30)
            .OrderBy(meal => meal.Minutes)
            .Select(meal => meal.Name)
            .ToList();
        #endregion

        Assert.Equal(["Hot water", "Lemonade", "Pancakes"], names);
        Assert.Equal(names, result);
    }

    [Fact]
    public void Where()
    {
        #region where
        var drinks = meals.Where(meal => meal.Type == "Drink");
        var quickDesserts = meals.Where(meal => meal.Type == "Dessert" && meal.Minutes <= 30);
        #endregion

        Assert.Equal(["Lemonade", "Hot water"], drinks.Select(meal => meal.Name));
        Assert.Equal(["Pancakes"], quickDesserts.Select(meal => meal.Name));
    }

    [Fact]
    public void Select()
    {
        #region select
        var names = meals.Select(meal => meal.Name);
        var texts = meals.Select(meal => $"{meal.Name} ({meal.Minutes} min)");
        var rows = meals.Select(meal => new { meal.Name, IngredientCount = meal.Ingredients.Length });
        #endregion

        Assert.Equal("Lemonade", names.First());
        Assert.Equal("Lemonade (5 min)", texts.First());
        Assert.Equal(new { Name = "Lemonade", IngredientCount = 2 }, rows.First());
    }

    [Fact]
    public void OrderBy()
    {
        #region order-by
        var sorted = meals
            .OrderBy(meal => meal.Type)
            .ThenByDescending(meal => meal.Minutes)
            .Select(meal => meal.Name);
        #endregion

        Assert.Equal(["Lemon cake", "Pancakes", "Lemonade", "Hot water", "Bread"], sorted);
    }

    [Fact]
    public void OrderByTwice_KeepsOnlyTheLastOne()
    {
        #region order-by-twice
        var first = meals
            .OrderBy(meal => meal.Type)
            .OrderBy(meal => meal.Minutes)
            .First();

        Console.WriteLine(first.Name);
        #endregion

        Assert.Equal("Hot water", first.Name);
        Assert.Equal("Pancakes", meals.OrderBy(meal => meal.Type).ThenBy(meal => meal.Minutes).First().Name);
    }

    [Fact]
    public void OneItem()
    {
        #region one-item
        var quickest = meals.OrderBy(meal => meal.Minutes).First();
        var soup = meals.FirstOrDefault(meal => meal.Type == "Soup");
        var bread = meals.Single(meal => meal.Name == "Bread");
        #endregion

        Assert.Equal("Hot water", quickest.Name);
        Assert.Null(soup);
        Assert.Equal(180, bread.Minutes);
        Assert.Throws<InvalidOperationException>(() => meals.First(meal => meal.Type == "Soup"));
        Assert.Throws<InvalidOperationException>(() => meals.Single(meal => meal.Type == "Drink"));
        Assert.Throws<InvalidOperationException>(() => meals.SingleOrDefault(meal => meal.Type == "Drink"));
    }

    [Fact]
    public void YesNoAndNumbers()
    {
        #region any
        bool hasSoup = meals.Any(meal => meal.Type == "Soup");
        bool allQuick = meals.All(meal => meal.Minutes < 60);
        bool withLemon = meals.Any(meal => meal.Ingredients.Contains("Lemon"));
        #endregion

        #region numbers
        int count = meals.Count(meal => meal.Type == "Dessert");
        int total = meals.Sum(meal => meal.Minutes);
        double average = meals.Average(meal => meal.Minutes);
        int longest = meals.Max(meal => meal.Minutes);
        #endregion

        Assert.False(hasSoup);
        Assert.False(allQuick);
        Assert.True(withLemon);
        Assert.Equal((2, 268, 53.6, 180), (count, total, average, longest));
    }

    [Fact]
    public void EmptyList()
    {
        List<Meal> empty = [];

        Assert.Equal(0, empty.Sum(meal => meal.Minutes));
        Assert.True(empty.All(meal => meal.Minutes > 1000));
        Assert.Throws<InvalidOperationException>(() => empty.Max(meal => meal.Minutes));
        Assert.Throws<InvalidOperationException>(() => empty.Average(meal => meal.Minutes));

        #region empty-max
        int? longest = empty.Max(meal => (int?)meal.Minutes);
        #endregion
        Assert.Null(longest);
    }

    [Fact]
    public void GroupBy()
    {
        #region group-by
        var statistics = meals
            .GroupBy(meal => meal.Type)
            .Select(group => new
            {
                Type = group.Key,
                Count = group.Count(),
                Longest = group.Max(meal => meal.Minutes)
            });
        #endregion

        Assert.Equal(
            [new { Type = "Drink", Count = 2, Longest = 5 }, new { Type = "Dessert", Count = 2, Longest = 60 }, new { Type = "Pastry", Count = 1, Longest = 180 }],
            statistics);
    }

    [Fact]
    public void SelectMany()
    {
        #region select-many
        var lists = meals.Select(meal => meal.Ingredients);      // five lists
        var all = meals.SelectMany(meal => meal.Ingredients);    // one list, 10 items
        var shopping = all.Distinct().Order();                   // Flour, Lemon, Water
        #endregion

        Assert.Equal(5, lists.Count());
        Assert.Equal(10, all.Count());
        Assert.Equal(["Flour", "Lemon", "Water"], shopping);
    }

    [Fact]
    public void QuerySyntax()
    {
        #region query-syntax
        var names = from meal in meals
                    where meal.Minutes <= 30
                    orderby meal.Minutes
                    select meal.Name;
        #endregion

        Assert.Equal(["Hot water", "Lemonade", "Pancakes"], names);
    }

    [Fact]
    public void Join()
    {
        #region join
        var prices = new[] { new { Ingredient = "Lemon", Price = 12 }, new { Ingredient = "Flour", Price = 20 } };

        var result = meals
            .SelectMany(meal => meal.Ingredients, (meal, ingredient) => new { meal.Name, Ingredient = ingredient })
            .Join(prices, entry => entry.Ingredient, price => price.Ingredient, (entry, price) => new { entry.Name, price.Price });
        #endregion

        // Water has no price, so it is not in the result, and hot water has disappeared.
        Assert.DoesNotContain(result, row => row.Name == "Hot water");
        Assert.Equal(5, result.Count());
    }

    [Fact]
    public void Sets()
    {
        #region sets
        string[] home = ["Water", "Flour"];
        string[] cake = ["Lemon", "Water", "Flour"];

        var toBuy = cake.Except(home);              // Lemon
        var alreadyHave = cake.Intersect(home);     // Water, Flour
        var together = cake.Union(home);            // Lemon, Water, Flour
        #endregion

        Assert.Equal(["Lemon"], toBuy);
        Assert.Equal(["Water", "Flour"], alreadyHave);
        Assert.Equal(["Lemon", "Water", "Flour"], together);
    }

    [Fact]
    public void Dictionary()
    {
        #region dictionary
        Dictionary<string, Meal> byName = meals.ToDictionary(meal => meal.Name);
        ILookup<string, Meal> byType = meals.ToLookup(meal => meal.Type);

        int minutes = byName["Bread"].Minutes;
        int soups = byType["Soup"].Count();         // 0, no exception
        #endregion

        Assert.Equal((180, 0), (minutes, soups));
        Assert.Throws<ArgumentException>(() => meals.ToDictionary(meal => meal.Type));
    }

    [Fact]
    public void Newer()
    {
        #region newer
        Meal? longest = meals.MaxBy(meal => meal.Minutes);
        var onePerType = meals.DistinctBy(meal => meal.Type);
        var countPerType = meals.CountBy(meal => meal.Type);
        var pages = meals.Chunk(2);
        foreach (var (index, meal) in meals.Index())
            Console.WriteLine($"{index + 1}. {meal.Name}");
        #endregion

        Assert.Equal("Bread", longest!.Name);
        Assert.Equal(["Lemonade", "Lemon cake", "Bread"], onePerType.Select(meal => meal.Name));
        Assert.Equal(2, countPerType.Single(pair => pair.Key == "Drink").Value);
        Assert.Equal(3, pages.Count());
    }
}
