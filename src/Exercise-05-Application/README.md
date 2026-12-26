# Exercise 05: queries and the application layer

A demonstration exercise of 50 minutes after lecture 6. The teacher writes the code and comments on it, students watch and can repeat it at home.

We continue where [exercise 4](../Exercise-04-Infrastructure/README.md) ended: the domain is saved in a database. Now we write what a screen needs, a list with a filter and pages, and two operations that change data. The result is a smaller version of the project `CookBook.Application` in [CookBook](https://github.com/nesfit/ICS_IW5_CookBook), folder `2-clean-services`.

**Goal:** students know how to write a service for phase 2 of the project, and how to check that the work is done by the database.

## The solution

```
CookBook.Domain              the result of exercise 3          finished
CookBook.Application         services, responses, filters      we write it
CookBook.Infrastructure      the result of exercise 4          we add two queries
CookBook.IntegrationTests    tests with a real SQLite          we write some of them
```

There is no application, only tests. Every test starts with the same four ingredients and five recipes, see [TestData](CookBook.IntegrationTests/TestData.cs). **The SQL is in the output of the test**: click the test in Test Explorer, or run

```sh
dotnet test CookBook.slnx --logger "console;verbosity=detailed"
```

Three small things are new since the last exercise:

- The project `CookBook.Application` has the package `Microsoft.EntityFrameworkCore`. It does not have the package for SQLite.
- `RecipeName` can be converted to `string` and two `RecipeDuration` can be compared. Queries need it.
- Tests collect the SQL in the list `Commands`, so that a test can check the number of queries.

The code after each step is in the folder [steps](steps). When time runs out, jump to any step. It **overwrites** your changes in the files of the exercise:

```sh
dotnet run steps/apply.cs -- 3      # the code after step 3
dotnet run steps/apply.cs -- 0      # back to the beginning
```

## Plan

| Min | Part | From the lecture |
|---|---|---|
| 4 | The beginning | what the screen needs |
| 10 | [1](steps/1) List | interface of the context, response, projection |
| 11 | [2](steps/2) Filter and sorting | optional conditions, `IQueryable` |
| 7 | [3](steps/3) Pages | `Skip`, `Take`, number of all items |
| 11 | [4](steps/4) Create a recipe | request, a rule that needs the database, N+1 |
| 5 | [5](steps/5) Delete an ingredient | an error that the user understands |
| 2 | What to do in the project | phase 2 |

When time runs out: apply step 3 instead of writing it. Do not leave out step 4.

### The beginning

1. Show `TestData`: five recipes, sugar is not used in any of them.
2. Draw the screen: a text field for the name, the longest duration, sorting, and a table with the name, duration and number of ingredients.

Ask: which columns of the database do we need for one row? Not a single amount, not a single unit.

### 1. List

1. Write `ICookBookDbContext` in the application and add it to the header of `CookBookDbContext`. The context already has everything, so **nothing else changes**.
2. Write `RecipeListResponse`, one row of the table.
3. Write `RecipeService.GetListAsync`. First return `dbContext.Recipes.Include(...).ToListAsync()` and look at the SQL: all entries with amounts and units. Then add `Select` and look again.
4. Apply step 1 to get the tests.

Ask: we use `recipe.Ingredients.Count` and there is no `Include`. Why does it work? The list is not loaded at all, the database counts the rows.

### 2. Filter and sorting

1. Write `RecipeFilter`. Everything is optional.
2. Write `ApplyFilter`. Every `if` only **adds a condition** to the query, nothing goes to the database yet.
3. Write `ApplySorting`. Sort by the id at the end, otherwise two recipes with the same duration can change places.
4. Apply step 2 to get the tests. Compare the SQL of a test with an empty filter and with two conditions.

Try: write `recipe.Name.Value.Contains(filter.Name)` instead of `Like`. It compiles, and the test fails: the database does not know any `Value`.

### 3. Pages

1. Write `PagingOptions` and `PagedResult`.
2. First count, then sort, skip and take. Counting has to come before `Take`, otherwise the result is never more than one page.
3. Apply step 3 to get the tests. Find `COUNT`, `LIMIT` and `OFFSET` in the SQL.

Ask: how many queries does one page need? Two, for any number of recipes.

### 4. Create a recipe

1. Write `RecipeCreateRequest`. Value objects are already valid, so the service does not check the name again.
2. Write `CreateAsync`. Does the ingredient exist? The domain can not know it, only the database does. So this rule belongs to the service.
3. **First write it in the wrong way**, load the ingredients in a `foreach` by `dbContext.Ingredients.FirstOrDefaultAsync`. Look at the SQL: three ingredients, three queries. This is N+1.
4. Write `IIngredientRepository.GetMissingIdsAsync` and use it. Now there is one query with `IN`.
5. Apply step 4 to get the tests. `ServiceTest` creates the service by hand, in the application dependency injection does it.

Show: `Create_WithoutIngredients_ReturnsErrorOfTheDomain`. There is no such condition in the service, the rule is in `Recipe.Create`.

### 5. Delete an ingredient

1. Run `DeleteAsync` without any check. The database refuses it with `DbUpdateException`, because we have `Restrict`. The user can not do anything with such a message.
2. Count the recipes that use it, and return an error with the number.
3. Apply step 5 to get the tests.

Ask: do we still need `Restrict` in the database? Yes. Somebody can add the ingredient to a recipe between our question and our `DELETE`.

### What to do in the project

Phase 2 of the [project](../../Project/README.md) needs the same: a list with a filter, sorting and pages, services that return responses and never entities, and one rule that needs other data. In the project it is the overlap of two rentals. Copy the shape of `RecipeService`, write the queries yourself.

## Homework

Compare your solution with CookBook afterwards.

- Write `GetDetailAsync` that returns a recipe with names of its ingredients. The entry knows only the id, so you need `Join`, or a subquery in `Select`.
- Write `UpdateAsync`: load the recipe from the repository, let the domain change it, save.
- Add a filter "contains the ingredient" to the list. How does the SQL change?
- Write the query for your project that finds rentals overlapping with a given period. Test the borders: what if one ends on the day when the other one starts?
