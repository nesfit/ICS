# Exercise 07: this is how you can write the project

A demonstration exercise of 50 minutes after lecture 11, three weeks before phase 3 is submitted. The teacher writes the code and comments on it, students watch and can repeat it at home.

Exercises 3 to 6 went through the application layer by layer. Now we go the other way: **one new feature from the rule to the screen**, the way a member of a team works on the project. We continue with the result of [exercise 6](../Exercise-06-Maui/README.md).

**Goal:** students know in what order to write a feature, how to divide it into commits, and what to check before they submit the project.

![Detail of a recipe with the days when it was cooked](images/detail.png)

## What the customer wants

> I want to see a recipe with its ingredients, and mark that I cooked it. Sometimes I remember only the next day. And I want to see when I cooked it before.

## The solution

```
CookBook.Domain              + CookBook.Domain.UnitTests       step 1
CookBook.Infrastructure      + CookBook.IntegrationTests       step 2
CookBook.Application         + CookBook.IntegrationTests       step 3
CookBook.Presentation        + CookBook.Presentation.Tests     step 4
```

Everything from the previous exercises is finished, with all tests. You need the MAUI workload and Windows or macOS for the application, the tests run everywhere:

```sh
dotnet test CookBook.slnx
dotnet run --project CookBook.Presentation --framework net11.0-windows10.0.19041.0
```

The code after each step is in the folder [steps](steps). When time runs out, jump to any step. It **overwrites** your changes in the files of the exercise. A migration that you have created stays, unless you go back before step 2.

```sh
dotnet run steps/apply.cs -- 3      # the code after step 3
dotnet run steps/apply.cs -- 0      # back to the beginning
```

When you repeat the exercise from the beginning, also delete the database of the application, because it already contains the new table. The files `cookbook-07.db*` are in the folder `FileSystem.AppDataDirectory`, on Windows it is `%LocalAppData%\CookBook.Presentation\CookBook.Presentation\Data`.

## Plan

| Min | Part | Commit |
|---|---|---|
| 5 | The beginning: rules from a sentence | |
| 9 | [1](steps/1) Domain | `feat(domain): mark a recipe as cooked` |
| 7 | [2](steps/2) Database | `feat(infrastructure): save when a recipe was cooked` |
| 8 | [3](steps/3) Service | `feat(application): detail of a recipe and its history` |
| 13 | [4](steps/4) Screen | `feat(presentation): screen with a detail of a recipe` |
| 8 | Before you submit | |

When time runs out: apply step 2 instead of writing it. Do not leave out the last part.

**Commit after every step.** Every commit can be built and passes all tests, so a colleague can take it at any time.

Before the exercise build and run the application once. The first build takes long, and the application creates the database that step 2 will change.

### The beginning

1. Read the sentence of the customer. Ask students what it does **not** say. Can I mark tomorrow? Can I mark the same day twice?
2. Write down the rules: the day is not in the future, and one day only once.
3. Divide the work before writing any code:

| Question | Answer |
|---|---|
| Who checks the rules? | the recipe, it knows its own history |
| Who knows what day is today? | not the domain, it gets it as a parameter |
| What is saved? | days, in their own table |
| What does the screen need? | one detail, and one operation |

### 1. Domain

1. Create the file `CookingTests.cs` and first write the test `MarkCooked_AcceptsOnlyTodayAndThePast`. Three lines of data: yesterday, today, tomorrow.
2. Write `Cooking` with a `Day`, the collection `Recipe.Cookings` and the method `MarkCooked(DateOnly day, DateOnly today)`. Its errors are `Recipes.CookedInTheFuture` and `Recipes.CookedTwice`. Run the tests of the domain.
3. Write the test for the same day twice, then the condition.
4. **Run all tests.** The ones with the database fail: EF found the new collection and does not know how to create a `Cooking` ("No suitable constructor was found"). Add `Ignore` to `RecipeConfiguration`, the next step removes it.
5. Commit.

Ask: why does `MarkCooked` get `today`, and does not take it from `DateTime.Now`? The test would give another result tomorrow.

### 2. Database

1. Write `CookingConfiguration`: the id is created in the domain, so `ValueGeneratedNever()`, and `Day` has to be named, because it has no setter. Add the relationship to `RecipeConfiguration` and remove `Ignore`. Keep the default name of the table, `Cooking`.
2. Add a unique index for the recipe and the day.
3. Create the migration **and read it**. It only adds a table, so recipes of the user stay.

   ```sh
   dotnet tool restore
   dotnet ef migrations add RecipeCookings --project CookBook.Infrastructure
   ```

4. Add `Include(recipe => recipe.Cookings)` to the repository.
5. Apply step 2 to get the tests, your migration stays. Run them and commit.

Ask: what happens without `Include`? The recipe has an empty history, so it allows the same day again. **The rule is correct and it does not work.** The unique index still stops it, but the user gets a general message instead of ours. Only a test with a new `DbContext` finds it.

Show: `SameDay_FromTwoWindows_IsRefusedByTheDatabase`. The domain said yes twice, the index says no.

### 3. Service

1. Write `RecipeDetailResponse`. Start from the screen: what does the user see? The days are in `CookedDays`, the newest one is the first.
2. Write `GetDetailAsync`. The entry knows only the id of an ingredient, so its name comes from `Join`. It was in the homework of exercise 5. For a recipe that does not exist add the error `RecipeNotFoundError`.
3. The next method needs to know what day is today. Add `TimeProvider` as the last parameter of the constructor, and to `MauiProgram`.
4. Write `MarkCookedAsync`: load, let the domain decide, save. **There is no rule in it.** The tests do not compile now, because they create the service by hand.
5. Apply step 3 to get the tests. `FixedTime` always returns the same day, and `ServiceTest` and `PresentationTest` give it to the service.
6. Run the tests and commit.

Ask: why does the first method use the `DbContext` and the second one a repository? Reading wants only what is on the screen, a change needs the whole aggregate with its rules.

### 4. Screen

The XAML of the page is long and there is nothing new in it, so we do not write it. Everything else is written.

1. Write `RecipeDetailViewModel`. It gets the parameter `Id` in `ApplyQueryAttributes`. It has the properties `Recipe` and `Day` (`DateTime?`, because of `DatePicker`), and the commands `LoadAsync` and `MarkCookedAsync`. Today comes from `TimeProvider`, the same as in the service.
2. Copy `RecipeDetailPage.xaml` and `RecipeDetailPage.xaml.cs` from [step 4](steps/4/CookBook.Presentation/Recipes) and find the bindings to the view model in them. Register the page, the view model and the address `/detail`. A forgotten view model is found at the start in Debug (lecture 9), **a forgotten page or address only when the page opens.**
3. In the list, add a tap on a row and the command `GoToDetailAsync`.
4. Run it and open a recipe.
5. Mark today, and then once more. The message comes from the domain.
6. Close the application and start it again. The history is still there.
7. Apply step 4 to get the tests, run them and commit.

Ask: `DatePicker` could forbid the future by `MaximumDate`. Would we still need the rule in the domain? Yes. The control only helps the user, the next screen may not have it.

### Before you submit

**The application works on your computer. Does it work on ours?** Now we only read this list. Go through it in your team before you submit, it takes about ten minutes:

1. `git status` is empty. A file that is not in the commit does not exist for us.
2. Clone the repository to a **new folder**, build it without warnings and run the tests there.
3. Delete the database and start the application. It has to create everything itself.
4. Go through all required screens. Try an empty form, letters in a number, and a rule that is broken.
5. `docs/rules.md` is true: every rule has its place in the code and its test.
6. Remarks from phase 2 are fixed, otherwise they cost up to 10 points.
7. The tag `review3` is on the last commit, and CI is green.

In the defence, a random member of the team answers. Try it on the code that we have just written:

| Question | What we want to hear |
|---|---|
| Where is it checked that the day is not in the future? | in `Recipe.MarkCooked`, nobody can go around it |
| Two windows save the same day at once. What happens? | both recipes allow it, the unique index refuses the second one, and the user sees a general message |
| Why does the view model not call `recipe.MarkCooked`? | it does not know entities, it calls the service |
| Which SQL runs when the detail opens? | one query, only with columns from the screen |
| What would you change if a recipe could be cooked twice a day? | the rule, its test and the index with a migration; the screen stays |

**Everybody should be able to answer for the whole feature, not only for their own layer.**

## Homework

- Remove a day that was marked by mistake. In what order will you write it, and how many commits will it have?
- Show in the list of recipes when each one was cooked last. Where does the SQL change?
- Two windows mark the same day at the same moment and the user of one of them gets "Something went wrong". You can hardly do it by hand, `SameDay_FromTwoWindows_IsRefusedByTheDatabase` shows how to do it in a test. Return the error of the domain instead. In which layer will you catch the exception of the database?
- Write the five questions of the defence for a feature of your project, and ask them a colleague who did not write it.
