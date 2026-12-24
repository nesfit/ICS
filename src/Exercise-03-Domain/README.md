# Exercise 03: OOP and the domain model

Follows lecture 03. The code is written live from an empty solution, this folder contains the final state.

The result is a smaller version of the domain in the CookBook sample application (`2-layered`) with the same names and structure. It leaves out images, reviews, recipe types and dates.

**Goal:** students can write the domain for phase 1 of the project and explain why the rules are in it.

| Step | Topic | OOP concept | Minutes |
|---|---|---|---|
| 1 | Bad design | encapsulation | 15 |
| 2 | Result and errors | generics, inheritance | 15 |
| 3 | Value objects | records, interfaces | 15 |
| 4 | Entities | abstract types, inheritance | 10 |
| 5 | Recipe as an aggregate | private state, factory method | 25 |
| 6 | Own work | | 20 |

After each step the solution compiles and the tests pass. Commit after each step.

## 1. Bad design

Project `BadDesign`, tests `BadDesignTests`.

1. Write `Recipe` with public setters and a public `List`.
2. Ask students to break it: an empty name, a negative duration, no ingredients.
3. Show that all of it compiles and passes.

**Ask:** Where would you put the check? What happens when the application has three forms that edit a recipe?

## 2. Result and errors

`Error.cs`, `Result.cs`

1. Write `Error` as a record: a code for software, a message for people.
2. Write `Result` with `IsSuccess` and `Error`.
3. An operation also needs to return a value. Start with `RecipeNameResult`, then `DurationResult`, and let students notice the repetition. Replace them with `Result<T>`.

**Ask:** Why does `Value` throw for a failure instead of returning `null`?

## 3. Value objects

`Recipes/ValueObjects`, tests `ValueObjectTests`

1. Write `RecipeName` with a private constructor and `CreateObject`.
2. Show that two names with the same text are equal, because it is a record.
3. Let students write `RecipeDuration` and `IngredientAmount`.
4. Extract the interface `IValueObject<TValue>`.

**Ask:** `Duration = 5` was unclear in step 1. What does `TimeSpan` solve and what does `RecipeDuration` add?

## 4. Entities

`Shared`, `Ingredients/Ingredient.cs`

1. Write `Ingredient` with an `Id`.
2. Start `Recipe` and notice that `Id` repeats. Move it to `EntityBase`.
3. Explain `IAggregateRoot`: an empty interface that only marks a type.

**Ask:** Is the name of an ingredient worth a value object? Here it has one rule in one place, so a check in `Create` is enough.

> `EntityBase` is a record, as in the sample application. Records compare all values, so to find out whether two objects are the same entity, compare their `Id`.

## 5. Recipe as an aggregate

`Recipes/Recipe.cs`, tests `RecipeTests`

1. Private constructor and `Create`.
2. Private list, public `IReadOnlyCollection`. Try `recipe.Ingredients.Clear()` again.
3. `AddIngredient`: at most ten.
4. `RemoveIngredientByEntryId`: write the test for the last ingredient first and watch it fail.

**Ask:** Why does the recipe store `IngredientId` and not the whole `Ingredient`? Why is the constructor of `RecipeIngredient` internal?

## 6. Own work

Choose one, use the sample application to compare afterwards:

- a recipe can have reviews with a mark from 1 to 5 and a required description;
- the same ingredient can not be added to a recipe twice;
- write down the entities, value objects and aggregates of your own project and show them to the teacher.

## Run

```
dotnet test CookBook.slnx
```
