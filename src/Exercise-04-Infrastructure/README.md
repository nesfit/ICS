# Exercise 04: the database

A demonstration exercise of 50 minutes after lecture 5. The teacher writes the code and comments on it, students watch and can repeat it at home.

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-04%2Fdevcontainer.json&quickstart=1) runs this exercise with its tests and the debugger in the browser, without installing anything, see [how to start](../README.md).

We take the domain from [exercise 3](../Exercise-03-Domain/README.md) and save it to a database. **We do not change a single line of the domain.** The result is a smaller version of the project `CookBook.Infrastructure` in [CookBook](https://github.com/nesfit/ICS_IW5_CookBook), folder `2-clean-services`.

**Goal:** students know how to write the infrastructure for phase 2 of the project and how to look at what Entity Framework does.

## The solution

```
CookBook.Domain              the result of exercise 3          finished
CookBook.Application         the interface of the repository   finished
CookBook.Infrastructure      the database                      we write it
CookBook.IntegrationTests    tests with a real SQLite          we write some of them
```

There is no application, only tests. Every test has its own database in memory and **its output contains the SQL**: click the test in Test Explorer, or run

```sh
dotnet test CookBook.slnx --logger "console;verbosity=detailed"
```

`CookBook.Infrastructure` already has two packages: `Microsoft.EntityFrameworkCore.Sqlite` for the application and `Microsoft.EntityFrameworkCore.Design` for the command `dotnet ef`. The command itself is a tool of this folder, install it before the exercise:

```sh
dotnet tool restore
```

The code after each step is in the folder [steps](steps). When time runs out, jump to any step. It **overwrites** your changes in the files of the exercise, and deletes your migrations and the file `cookbook.db`:

```sh
dotnet run steps/apply.cs -- 3      # the code after step 3
dotnet run steps/apply.cs -- 0      # back to the beginning
```

## Plan

| Min | Part | From the lecture |
|---|---|---|
| 4 | The beginning | where the database belongs |
| 10 | [1](steps/1) `DbContext` | context, two contexts in a test, SQL in the output |
| 8 | [2](steps/2) Value objects | configuration outside of the domain, conversion |
| 11 | [3](steps/3) Ingredients of a recipe | M:N with its own entity, cascade delete |
| 9 | [4](steps/4) Migrations | first the model, then the migration |
| 6 | [5](steps/5) Repository | interface in the application, load, change, save |
| 2 | What to do in the project | phase 2 |

When time runs out: apply step 2 instead of writing it. Do not leave out steps 3 and 4.

### The beginning

1. Open `Recipe` and `RecipeIngredient` from the last exercise. Private constructors, no public setters, nothing about a database.
2. Show the references between projects: `Infrastructure` knows the domain, the domain does not know anybody.

Ask: which tables do we need? Three of them, and the middle one has an amount and a unit.

### 1. DbContext

1. Write `CookBookDbContext` with one `DbSet<Ingredient>`.
2. Apply step 1 to get the tests. You know `SqliteTest` from lecture 4, only the output of the SQL is new.
3. Show the test in `IngredientTests`: it saves an ingredient in one context and reads it in another one.
4. Run it and read the output: `CREATE TABLE`, `INSERT`, `SELECT`. **We have not written any of it.**

Ask: why two contexts? The first one would return the object it already has in memory.

Try: delete `await dbContext.SaveChangesAsync()`. There is no `INSERT` in the output and the test fails.

### 2. Value objects

1. Add `DbSet<Recipe>` and run the test. **It fails**, although it does not work with recipes at all: Entity Framework builds the whole model at once and does not know what to do with a value object.
2. Write `RecipeConfiguration`: `RecipeName` to text and back, `RecipeDuration` to seconds and back. Ignore `Ingredients` for now.
3. Add `ApplyConfigurationsFromAssembly` to the context. Without it nobody uses the configuration.
4. Write the test that reads the recipe and compares both value objects.

Ask: what happens when somebody writes a name with two letters directly to the database? `CreateObject` fails and `Value` throws. The rules of the domain hold also for data from outside.

### 3. Ingredients of a recipe

1. Replace `Ignore` with `HasMany`. The recipe owns its entries, so they are deleted with it: `Cascade`.
2. Write `RecipeIngredientConfiguration`. An entry points to an ingredient and the ingredient does not know about it: `HasOne<Ingredient>().WithMany()`.
3. `Restrict`: an ingredient used in a recipe can not be deleted.
4. In the same configuration: `Unit` is saved as a text, `Amount` has a conversion as in part 2, and the id has `ValueGeneratedNever()`, because the domain creates it. We will see in part 5 what happens without it.
5. Apply step 3 to get the tests. Run `Ingredients_WithoutInclude_AreEmpty`. **It passes, and that is the trap:** no exception, only an empty list. Compare the SQL with the next test, which has `Include`.
6. Run the two tests with deleting.

Try: change `Restrict` to `Cascade`. The ingredient is deleted, and the recipe is left without ingredients, although our domain does not allow it.

### 4. Migrations

1. Write `DesignTimeDbContextFactory`. The command `dotnet ef` needs to know which database we use.
2. Create the migration and **read it**. It is ordinary C# code, three tables and two foreign keys:

   ```sh
   dotnet ef migrations add Init --project CookBook.Infrastructure
   dotnet ef database update --project CookBook.Infrastructure
   ```

3. Open the file `CookBook.Infrastructure/cookbook.db` in the IDE or in [DB Browser for SQLite](https://sqlitebrowser.org). Show the table `__EFMigrationsHistory`.
4. A new requirement: names of ingredients are unique. Change **the model first**, write `IngredientConfiguration`, then:

   ```sh
   dotnet ef migrations add UniqueIngredientName --project CookBook.Infrastructure
   dotnet ef database update --project CookBook.Infrastructure
   ```

5. The second migration contains only the difference, one index. Look at the database again.
6. In `SqliteTest`, replace `EnsureCreated` with `Migrate`. The tests now check the migrations too. Apply step 4 to get `MigrationTests`.

Try: change `IsUnique()` to `IsUnique(false)` and run the tests. **All of them fail**, because `Migrate` refuses a model with changes that are not in any migration. The message says what to do. The test `Model_HasNoChangesWithoutMigration` checks the same and has a name that explains it.

### 5. Repository

1. Show `IRecipeRepository` in the project `CookBook.Application`. It does not say anything about a database.
2. Write `EfRecipeRepository`. The recipe is an aggregate, so it is always loaded with its ingredients. Nobody can forget `Include` any more.
3. Write the test that adds an ingredient to a saved recipe: load, call the domain, save. **There is no `Update`**, the context finds the change itself.

Try: delete the line with `ValueGeneratedNever()` in `RecipeIngredientConfiguration` and run the last test. The message talks about concurrency, and the cause is something completely different: the entry already has an id, so Entity Framework believes that it is in the database, and sends `UPDATE` instead of `INSERT`.

### What to do in the project

Phase 2 of the [project](../../Project/README.md) needs the same: a configuration for every entity, M:N in its own table with its own data, migrations, repositories and tests with SQLite. Copy `SqliteTest`, write the rest yourself.

The application layer comes next week.

## Homework

Compare your solution with CookBook afterwards.

- Add a description to an ingredient, at most 200 characters. First the domain and its test (it can be in `CookBook.IntegrationTests`, there is no other project with tests here), then the configuration, and the migration at the end. Look at what is in it.
- Add reviews of a recipe from the homework of exercise 3. Are they deleted with the recipe?
- Write a repository for ingredients. What do both repositories have in common?
- Sketch the tables of your project on paper (the diagram that you submit has to be generated from the code): which relationships are M:N and which data do they have? What must not be deleted?
