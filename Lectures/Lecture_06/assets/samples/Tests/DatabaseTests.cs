using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.IntegrationTests;
using Microsoft.EntityFrameworkCore;

namespace Lecture06.Tests;

public class DatabaseTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task FilterInDatabase_LoadsOnlyWhatIsNeeded()
    {
        await using var dbContext = CreateDbContext();
        var limit = TestData.Minutes(30);

        #region in-database
        var quick = await dbContext.Recipes
            .Where(recipe => recipe.Duration <= limit)
            .ToListAsync();
        #endregion

        Assert.Equal(3, quick.Count);
        Assert.Contains("WHERE", Commands.Single());
        Assert.Equal(3, dbContext.ChangeTracker.Entries().Count());
    }

    [Fact]
    public async Task FilterInMemory_LoadsTheWholeTable()
    {
        await using var dbContext = CreateDbContext();
        var limit = TestData.Minutes(30);

        #region in-memory
        var all = await dbContext.Recipes.ToListAsync();
        var quick = all.Where(recipe => recipe.Duration <= limit).ToList();
        #endregion

        Assert.Equal(3, quick.Count);
        Assert.DoesNotContain("WHERE", Commands.Single());
        Assert.Equal(5, dbContext.ChangeTracker.Entries().Count());
    }

    [Fact]
    public async Task WrongType_MovesTheFilterToMemory()
    {
        await using var dbContext = CreateDbContext();
        var limit = TestData.Minutes(30);

        #region enumerable
        IEnumerable<Recipe> query = dbContext.Recipes;
        var quick = query.Where(recipe => recipe.Duration <= limit).ToList();
        #endregion

        Assert.Equal(3, quick.Count);
        Assert.DoesNotContain("WHERE", Commands.Single());
    }

    #region is-quick
    private static bool IsQuick(Recipe recipe) => recipe.Duration <= TestData.Minutes(30);
    #endregion

    [Fact]
    public async Task OwnMethod_CanNotBeTranslated()
    {
        await using var dbContext = CreateDbContext();

        #region own-method
        var query = dbContext.Recipes.Where(recipe => IsQuick(recipe));
        #endregion

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => query.ToListAsync());
        Assert.Contains("could not be translated", exception.Message);
        Assert.Empty(Commands);
    }

    [Fact]
    public async Task ValueOfValueObject_CanNotBeTranslated()
    {
        await using var dbContext = CreateDbContext();

        var query = dbContext.Recipes.Where(recipe => recipe.Name.Value.Contains("lemon"));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => query.ToListAsync());
        Assert.Contains("could not be translated", exception.Message);
    }

    [Fact]
    public async Task ConditionsAreAddedToOneQuery()
    {
        await using var dbContext = CreateDbContext();
        string? name = "lemon";

        #region compose
        IQueryable<Recipe> query = dbContext.Recipes;

        if (name is not null)
            query = query.Where(recipe => EF.Functions.Like((string)recipe.Name, $"%{name}%"));

        query = query.OrderBy(recipe => recipe.Name);

        var recipes = await query.ToListAsync();
        #endregion

        Assert.Equal(2, recipes.Count);
        Assert.Single(Commands);
    }

    [Fact]
    public async Task Search_IgnoresCaseOnlyWithoutDiacritics()
    {
        await using var dbContext = CreateDbContext();
        dbContext.Ingredients.AddRange(Ingredient.Create("Čaj").Value, Ingredient.Create("Cukr").Value);
        await dbContext.SaveChangesAsync();

        Assert.Equal(1, await CountAsync("cukr"));
        Assert.Equal(1, await CountAsync("Čaj"));
        Assert.Equal(0, await CountAsync("čaj"));

        Task<int> CountAsync(string text)
            => dbContext.Ingredients.CountAsync(ingredient => EF.Functions.Like(ingredient.Name, $"%{text}%"));
    }

    [Fact]
    public async Task Contains_DistinguishesCase()
    {
        await using var dbContext = CreateDbContext();

        Assert.Equal(0, await dbContext.Ingredients.CountAsync(ingredient => ingredient.Name.Contains("lemon")));
        Assert.Equal(1, await dbContext.Ingredients.CountAsync(ingredient => ingredient.Name.Contains("Lemon")));
    }

    [Fact]
    public async Task QueryInLoop_SendsQueryForEachItem()
    {
        await using var dbContext = CreateDbContext();
        Guid[] ids = [Data.Lemon.Id, Data.Water.Id, Data.Flour.Id];

        #region n-plus-one
        foreach (var id in ids)
        {
            if (!await dbContext.Ingredients.AnyAsync(ingredient => ingredient.Id == id))
                Console.WriteLine($"Ingredient {id} does not exist.");
        }
        #endregion

        Assert.Equal(3, Commands.Count);
    }

    [Fact]
    public async Task ContainsInQuery_SendsOneQuery()
    {
        await using var dbContext = CreateDbContext();
        Guid[] ids = [Data.Lemon.Id, Data.Water.Id, Data.Flour.Id];

        #region one-query
        var existingIds = await dbContext.Ingredients
            .Where(ingredient => ids.Contains(ingredient.Id))
            .Select(ingredient => ingredient.Id)
            .ToListAsync();

        var missingIds = ids.Except(existingIds);
        #endregion

        Assert.Empty(missingIds);
        Assert.Single(Commands);
    }

    [Fact]
    public async Task AsNoTracking_RemembersNothing()
    {
        await using var dbContext = CreateDbContext();

        #region tracking
        var tracked = await dbContext.Recipes.ToListAsync();
        var onlyForReading = await dbContext.Recipes.AsNoTracking().ToListAsync();
        #endregion

        Assert.Equal(5, dbContext.ChangeTracker.Entries().Count());
        Assert.NotSame(tracked[0], onlyForReading.Single(recipe => recipe.Id == tracked[0].Id));
    }

    [Fact]
    public async Task Paging_ReturnsPageAndNumberOfAllItems()
    {
        await using var dbContext = CreateDbContext();
        var query = dbContext.Recipes.AsNoTracking();
        var (pageIndex, pageSize) = (1, 3);

        #region paging
        var totalItemsCount = await query.CountAsync();

        var page = await query
            .OrderBy(recipe => recipe.Name)
            .ThenBy(recipe => recipe.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();
        #endregion

        Assert.Equal(5, totalItemsCount);
        Assert.Equal(["Lemonade", "Pancakes"], page.Select(recipe => (string)recipe.Name));
    }

    [Fact]
    public async Task CountAfterTake_IsNeverMoreThanOnePage()
    {
        await using var dbContext = CreateDbContext();
        var query = dbContext.Recipes.OrderBy(recipe => recipe.Name);

        Assert.Equal(2, await query.Take(2).CountAsync());
        Assert.Equal(5, await query.CountAsync());
    }

    [Fact]
    public async Task IngredientNames_ByJoinInDatabase()
    {
        await using var dbContext = CreateDbContext();

        #region join-database
        var entries = await dbContext.Recipes
            .Where(recipe => recipe.Name == TestData.Name("Lemonade"))
            .SelectMany(recipe => recipe.Ingredients)
            .Join(dbContext.Ingredients, entry => entry.IngredientId, ingredient => ingredient.Id,
                (entry, ingredient) => new { ingredient.Name, entry.Unit })
            .ToListAsync();
        #endregion

        Assert.Equal(["Lemon", "Water"], entries.Select(entry => entry.Name).Order());
        Assert.Single(Commands);
    }
}
