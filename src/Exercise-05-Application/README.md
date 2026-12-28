# Exercise 05: queries and the application layer

A demonstration exercise of 50 minutes after lecture 6. The teacher writes the code and comments on it, students watch and can repeat it at home.

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-05%2Fdevcontainer.json&quickstart=1) runs this exercise with its tests and the debugger in the browser, without installing anything, see [how to start](../README.md).

We continue where [exercise 4](../Exercise-04-Infrastructure/README.md) ended: the domain is saved in a database. Now we write what a screen needs, a list with a filter and pages, and two operations that change data. The result is a smaller version of the project `CookBook.Application` in [CookBook](https://github.com/nesfit/ICS_IW5_CookBook), folder `2-clean-services`.

**Goal:** students know how to write a service for phase 2 of the project, and how to check that the work is done by the database.

## The solution

```
CookBook.Domain              the result of exercise 3          we add two errors
CookBook.Application         services, responses, filters      we write it
CookBook.Infrastructure      the result of exercise 4          we add queries and a repository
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
3. Write `RecipeService.GetListAsync`. **First write it in the wrong way**: load whole recipes by `Include(...)` and `ToListAsync()`, and make the responses in memory.
4. Copy the file `RecipeListTests.cs` from [step 1](steps/1/CookBook.IntegrationTests) to `CookBook.IntegrationTests` (`apply.cs` would overwrite our service). Run the tests and look at the SQL: all entries with amounts and units.
5. Move `Select` before `ToListAsync()`, run the tests again and compare the SQL.

Ask: we use `recipe.Ingredients.Count` and there is no `Include`. Why does it work? The list is not loaded at all, the database counts the rows.

### 2. Filter and sorting

1. Write `RecipeFilter`. Everything is optional.
2. Write `ApplyFilter`. Every `if` only **adds a condition** to the query, nothing goes to the database yet.
3. Write `ApplySorting`. Sort by the id at the end, otherwise two recipes with the same duration can change places.
4. Apply step 2 to get the tests. Compare the SQL of a test with an empty filter and with two conditions.

Try: write `recipe.Name.Value.Contains(filter.Name)` instead of `Like`. It compiles, and the test fails: the database does not know any `Value`.

The characters `%` and `_` have a special meaning in `Like`, so a user who writes `_` finds all recipes. It does not matter here; there is also `Like` with a third parameter, a character that turns the meaning off.

### 3. Pages

1. Write `PagingOptions` and `PagedResult`.
2. First count, then sort, skip and take. Counting has to come before `Take`, otherwise the result is never more than one page.
3. Apply step 3 to get the tests. Find `COUNT`, `LIMIT` and `OFFSET` in the SQL.

Ask: how many queries does one page need? Two, for any number of recipes.

### 4. Create a recipe

1. Write `RecipeCreateRequest`. Value objects are already valid, so the service does not check the name again.
2. Write `CreateAsync`. Does the ingredient exist? The domain can not know it, only the database does. So this rule belongs to the service, and its error `IngredientNotFoundError` to the domain.
3. Write `IIngredientRepository.GetMissingIdsAsync` in the application and `EfIngredientRepository` in the infrastructure.
4. Apply step 4 to get the tests. `ServiceTest` creates the service by hand, in the application dependency injection does it.
5. Run `Create_MoreIngredients_AreCheckedByOneQuery` and find `IN` in the SQL.
6. **Now try the way that comes to mind first**: instead of `GetMissingIdsAsync`, look for the ingredients in a `foreach` by `dbContext.Ingredients.FirstOrDefaultAsync`. The test fails: three ingredients, three queries. This is N+1. Return the code back.

Show: `Create_WithoutIngredients_ReturnsErrorOfTheDomain`. There is no such condition in the service, the rule is in `Recipe.Create`.

### 5. Delete an ingredient

1. Add `GetByIdAsync` and `Delete` to the repository of ingredients, and write `IngredientService.DeleteAsync`: load, delete, save.
2. Add `GetRecipeCountByIngredientIdAsync` to the repository of recipes. When the ingredient is used, return the error `IngredientIsUsedError` with the number of recipes.
3. Apply step 5 to get the tests and run them.
4. Delete the check and run `Delete_UsedIngredient_ReturnsErrorWithNumberOfRecipes`. The database refuses it with `DbUpdateException`, because we have `Restrict`. The user can not do anything with such a message. Return the check back.

Ask: do we still need `Restrict` in the database? Yes. Somebody can add the ingredient to a recipe between our question and our `DELETE`.

### What to do in the project

Phase 2 of the [project](../../Project/README.md) needs the same: a list with a filter and sorting (pages are voluntary), services that return responses and never entities, and the rules that need other data, for example the overlap of two rentals. There are more of them, find them in the assignment. Copy the shape of `RecipeService`, write the queries yourself.

## Homework

Compare your solution with CookBook afterwards.

- Write `GetDetailAsync` that returns a recipe with names of its ingredients. The entry knows only the id, so you need `Join`, or a query inside of `Select`.
- Write `UpdateAsync`: load the recipe from the repository, let the domain change it, save. Then change its ingredients too, and compare it with [`Recipe.UpdateIngredients`](https://github.com/nesfit/ICS_IW5_CookBook/blob/main/2-clean-services/src/CookBook.Domain/Recipes/Recipe.cs) in CookBook. It replaces the whole list, so all entries get new ids. Could you do it with items of a rental that already have a date of return?
- Add a filter "contains the ingredient" to the list. How does the SQL change?
- Write the query for your project that finds rentals overlapping with a given period. Test the borders: what if one ends on the day when the other one starts? What if you are changing a rental that is already saved, and what about an item that has not been returned in time?
