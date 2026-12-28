# Exercise 03: the domain model

A demonstration exercise of 50 minutes after lecture 3. The teacher writes the code and comments on it, students watch and can repeat it at home.

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-03%2Fdevcontainer.json&quickstart=1) runs this exercise with its tests and the debugger in the browser, without installing anything, see [how to start](../README.md).

We start with a recipe that accepts every nonsense and end with an aggregate that protects its rules. The result is a smaller version of the domain in [CookBook](https://github.com/nesfit/ICS_IW5_CookBook), folder `2-clean-services`, with the same names. It leaves out images, reviews, recipe types and dates.

**Goal:** students know what the domain for phase 1 of the project looks like and can explain why the rules are in it.

## The solution

```
BadDesign                    a recipe without any protection     finished
CookBook.Domain              the domain                          we write it
CookBook.Domain.UnitTests    tests of the rules                  we write some of them
```

There is no application, only tests. We do not need anything else to find out that the rules work.

These files are ready, because there is nothing interesting in writing them: `Error`, the lists of errors for ingredients and value objects, `MeasurementUnit` and the folder `Shared` with `EntityBase` and three small interfaces. Show them when we need them.

The code after each step is in the folder [steps](steps). When time runs out, jump to any step. It **overwrites** your changes in the files of the exercise:

```sh
dotnet run steps/apply.cs -- 3      # the code after step 3
dotnet run steps/apply.cs -- 0      # back to the beginning
```

Run the tests after every step:

```sh
dotnet test CookBook.slnx
```

## Plan

| Min | Part | From the lecture |
|---|---|---|
| 5 | Bad design | why the domain exists |
| 9 | [1](steps/1) Result | expected failure |
| 9 | [2](steps/2) Value objects | value object, private constructor |
| 6 | [3](steps/3) Entities | identity |
| 11 | [4](steps/4) Recipe | aggregate root, factory |
| 7 | [5](steps/5) Removing an ingredient | invariant, test first |
| 3 | What to do in the project | phase 1 |

When time runs out: apply step 3 instead of writing it. Do not leave out steps 4 and 5.

### Bad design

1. Open `BadDesign/Recipe.cs`. It looks simple and tidy.
2. Open `BadDesignTests`. An empty name, a negative duration, no ingredients. Run the tests: **all of them pass, and that is the problem.**

Ask: where would you put the check? What happens when the application has three forms that edit a recipe?

### 1. Result

1. Show the record `Error`: a code for software, a message for people.
2. Write `Result` with `IsSuccess`, `IsFailure` and `Error`, and the methods `Success` and `Failure`.
3. An operation often returns a value too. Write `Result<T>` derived from `Result`.
4. Apply step 1 to get the tests and run them.

Ask: why does `Value` throw for a failure and not return `null`? A forgotten check shows up at once and in the right place.

### 2. Value objects

1. Write `RecipeName` as a record: `Value` without a setter, a private constructor, the method `CreateObject`.
2. Try `new RecipeName("ab")` in a test. It does not compile.
3. Write a test that two names with the same text are equal. We did not write any comparison, the record did.
4. `RecipeDuration` and `IngredientAmount` look the same, so apply step 2 and only show them.

Ask: `Duration = 5` was unclear in the bad design. What does `TimeSpan` solve, and what does `RecipeDuration` add? The first one the units, the second one the rule.

### 3. Entities

1. Write `Ingredient` with a private constructor and `Create`. It gets its `Id` from `EntityBase`.
2. Its name is an ordinary `string`: one rule in one place does not need its own type.
3. Write `RecipeIngredient`. The constructor is `internal`, only the domain can call it.
4. Take `RecipeIngredientData` from [step 3](steps/3/CookBook.Domain/Recipes/RecipeIngredientData.cs). It is the same data without an id: other layers can not create a `RecipeIngredient`, so they pass this record to the recipe.

Show: the test with two lemons. They have the same name and they are not the same ingredient.

`EntityBase` is a record, as in CookBook. Records compare all values, so to find out whether two objects are the same entity, compare their `Id`. For the same reason never copy an entity by `with`: both copies would share one list of ingredients.

### 4. Recipe

1. Take the list of errors `RecipeErrors` from [step 4](steps/4/CookBook.Domain/Recipes/Errors/RecipeErrors.cs). It uses the limits of the recipe, so it compiles only with the next point.
2. The limits `MinIngredients` and `MaxIngredients`, the private list and the read-only `Ingredients`. Say aloud what would happen with a public `List`.
3. The private constructor and `Create`. A recipe without ingredients is a failure.
4. `AddIngredient`: at most ten. `Create` uses it too, so the rule is written only once.
5. `UpdateName`: there is no check, the type `RecipeName` has done it.
6. Apply step 4 to get the tests. Run them with 0, 1, 10 and 11 ingredients. **Test the values around the limit**, mistakes are usually there.

Ask: why does the recipe remember `IngredientId` and not the whole `Ingredient`? It belongs to another aggregate.

### 5. Removing an ingredient

1. Write the test first: removing the last ingredient fails and the ingredient stays.
2. Write `RemoveIngredientByEntryId` without the rule. Run the test and watch it fail.
3. Add the rule. The test passes.

Show: the check is before the change. After a failure the recipe is the same as before.

### What to do in the project

Go back to the bad design and compare it with `Recipe`. Phase 1 of the [project](../../Project/README.md) is the same work for the rental of equipment: find the rules, write a type for each concept, put the rules inside and test them.

`Result` and `Error` can be taken from CookBook. The domain of the rental has to be your own.

## Homework

- The same ingredient can not be added to a recipe twice. Start with a test. CookBook does not have this rule, there one recipe can use lemon twice.
- `UpdateIngredientEntry` changes the amount and the unit of one entry. Compare your solution with CookBook.
- A recipe can have reviews with a mark from 1 to 5 and a required description. In the lecture a review was an entity. Explain why, write it and compare it with CookBook.
- Write down the entities, value objects and aggregates of your project and discuss them in the team.
