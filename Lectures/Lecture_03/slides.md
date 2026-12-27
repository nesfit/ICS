---
theme: ../_theme
title: Architectures and the Domain
footer: ICS – Lecture 3 – Architectures and the Domain
layout: cover
---

# Architectures and the Domain

## What the whole application looks like and where its rules live

Jan Pluskal

<!--
Two hours. Break after the part about architectures, the second hour is the domain.

When time runs out, skip Domain-Driven Design, the lasagna and the folder structure.
-->

---

# Lecture Outline
1. The whole application: layers and one click through all of them
2. Architectures: from one tier to Clean Architecture
3. The Domain layer: entities, value objects, aggregates
4. Phase 1 of the project

<!--
First the whole application from above, then why it looks like this, then its most important part. The last ten minutes are about your project.
-->

---

# Three versions of CookBook

| Folder | What it shows | Use it for |
|---|---|---|
| `1-simple` | classes, rules and a console | the first two lectures and exercises |
| `2-clean-services` | Clean Architecture, database, MAUI | **the model for your project** |
| `3-clean` | MediatR, CQRS, domain events | optional extensions |

This lecture uses the code of `2-clean-services`. Slides about the extensions are marked **Version 3**.

<!--
You know the first version from the exercises. The second one is what your project should look like. Say clearly that Clean Architecture is mandatory and N-tier is not accepted, we will see the difference today.
-->

---
layout: section
---

# The Whole Application

---

# What can the user do?

- browse, filter and sort recipes;
- create, edit and delete a recipe;
- add ingredients with an amount and a unit;
- write reviews.

Everything else in the application exists to support these operations.

**Where in the code would you look for the rule "a recipe has 1–10 ingredients"?**

<!--
We start with the user, not with the code. Ask the last question and collect answers, do not say who is right yet.
-->

---

# Four projects, one direction

![Layers of the CookBook application](./assets/img/cookbook-layers.svg)

<!--
Read it from top to bottom, every full arrow is a reference between projects and all of them end in the domain. The dotted one is only communication with the database. Point at Infrastructure: it is above Application, not below it. We come back to this in a few slides.
-->

---

# What each layer is responsible for

| Layer | Question it answers | Must not contain |
|---|---|---|
| **Presentation** | What does the user see and click? | business rules, SQL |
| **Application** | What steps does the operation have? | UI, SQL details |
| **Domain** | What is allowed? | UI, database, frameworks |
| **Infrastructure** | How is it stored? | decisions about business rules |

The Domain project has **no reference** to any other project or package.

<!--
Read the questions, not the table. When you do not know where a piece of code belongs, ask these four questions.
-->

---

# Where does it belong?

1. A recipe has 1–10 ingredients.
2. Two ingredients can not have the same name.
3. The button **Save** can not be clicked twice.
4. Ingredients are loaded together with the recipe.

<v-click>

<div class="callout">

1. **Domain:** the recipe has everything it needs to decide.
2. **Application:** one ingredient does not know the others, somebody has to ask the database.
3. **Presentation:** it is about the button, not about recipes.
4. **Infrastructure:** it is about how the data are read.

</div>

</v-click>

<!--
Let students vote on every line before the click. The second one is the interesting one, there will be similar rules in the project.

[click] The first rule needs only the recipe. The second one needs data of other objects, so the service asks a repository before it calls the domain. CookBook does not have this rule, it is only an example.
-->

---
class: large-code
---

# Expected failure is not exceptional

| | Use | Example |
|---|---|---|
| **`Result`** | a known outcome the user can cause | name too short, recipe not found |
| **Exception** | something that should not happen | lost database, error in the code |

```csharp
var result = recipe.RemoveIngredientByEntryId(entryId);

if (result.IsFailure)
    return result; // the caller decides what to do
```

The return type tells the caller that the operation may fail. An exception is not visible in the signature.

**`Result<T>`** has `IsSuccess`, then a `Value`, or `IsFailure`, then an `Error` with a code and a message.

<!--
In the second lecture we threw an exception for a broken rule. Version 2 returns a value instead, and you will see it on each of the next slides.

An exception stays for things we do not expect. We write the class Result itself in the exercise.
-->

---

# One click through all layers

The user renames a recipe and clicks **Save**:

![Sequence of calls when a recipe is saved](./assets/img/save-recipe-flow.svg)

<!--
One click of the user, seven numbered calls. The next slides show the code layer by layer, their numbers are not the numbers in the picture. Do not explain the picture in detail now.
-->

---
class: large-code
---

# Step 1: the view binds a button

```xml {all|2-3}
<Button Text="{x:Static t:RecipeFormBaseControlTexts.Save_Button_Text}"
        Command="{Binding Source={x:Reference Root},
                          Path=SaveCommand}" />
```

<CodeSource name="L03/save-button"> (shortened)</CodeSource>

- The view knows which command to run, not what the command does.
- `RecipeEditView` connects `SaveCommand` to `SaveRecipeCommand` of the view model.

Details come in the lectures on MVVM and MAUI.

<!--
This is XAML, the user interface of MAUI. Today only one thing matters.

[click] The button knows the name of a command. It does not know what the command does.
-->

---
class: large-code
---

# Step 2: the view model calls a service

```csharp {all|4-5|7-8|9-11|13}
[RelayCommand]
private async Task SaveRecipeAsync()
{
    if (!await ValidateRecipeAsync())
        return;

    var request = new RecipeUpdateWithIngredientsRequest(
        /* form values */);
    var updateResult = await recipeService.UpdateAsync(request);
    if (updateResult.IsFailure)
        return;    // and show the error

    await NavigationService.GoBackAsync();
}
```

<CodeSource name="L03/save-recipe"> (shortened)</CodeSource>

It translates the form into a request. It does not know that a database exists.

<!--
A command is a method of the view model.

[click] First it checks the form, so the user sees mistakes next to the fields.

[click] The values of the form become a request, a simple record.

[click] The service does the work and returns a result. We do not go on after a failure.

[click] Everything is saved, so we go back to the previous screen.
-->

---
class: large-code
---

# Step 3: the service runs the operation

```csharp {all|1-4|6-8|10}
var recipe = await recipeRepository.GetByIdAsync(request.Id);
if (recipe is null)
    return Result.Failure<Guid>(
        RecipeErrors.RecipeNotFoundError(request.Id));

var result = recipe.UpdateName(request.Name);
if (result.IsFailure)
    return Result.Failure<Guid>(result.Error);

await dbContext.SaveChangesAsync(cancellationToken);

return Result.Success(recipe.Id);
```

<CodeSource name="L03/service-update"> (shortened to the name)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0>Most operations that change data look like this.</template>
<template #1><b>Load</b> the recipe, or return an error.</template>
<template #2><b>Let the domain decide.</b> The service only passes the answer on.</template>
<template #3><b>Save.</b> After a failure the code never gets here.</template>
</v-switch>
</div>

<!--
Load, decide, save. Remember these three words, almost every operation looks like this.

[click] Load. The recipe may not exist, somebody else could have deleted it.

[click] Decide. The service does not know the rules, it only asks the recipe and passes the answer on.

[click] Save. This line runs only when everything before it succeeded.
-->

---
class: large-code
---

# Step 4: the domain applies its rules

<<< ../_snippets/L03/update-name.cs {all|1}

<CodeSource name="L03/update-name.cs" />

There is no check of the length here. Why?

<div v-click="1">

A `RecipeName` with fewer than three characters **can not be created**, so the method can not receive one.

</div>

<!--
Ask why nobody checks the length of the name here.

[click] The type of the parameter is the answer. A RecipeName that is too short does not exist.
-->

---
class: dense
---

# Step 5: the infrastructure talks to the database

The application layer defines what it needs:

<<< ../_snippets/L03/recipe-repository.cs {all|1}

<CodeSource name="L03/recipe-repository.cs"> · it inherits <code>GetByIdAsync</code></CodeSource>

The infrastructure layer implements it:

<<< ../_snippets/L03/ef-recipe-repository.cs {all|3-4}{at:2}

<CodeSource name="L03/ef-recipe-repository.cs" />

<!--
Two files in two projects. The interface is in the application layer, the class in the infrastructure.

[click] The interface says what the application needs. There is no word about a database.

[click] The implementation says how. Include loads the ingredients and reviews together with the recipe.
-->

---

# And back to the user

1. EF Core compares the loaded recipe with its current state and sends an `UPDATE`.
2. The service returns `Result.Success(recipe.Id)`.
3. The view model tells the other screens to refresh and navigates back.

**When something fails,** the service returns the error before `SaveChangesAsync`, so nothing is saved.

<!--
The way back is short. Nobody wrote an UPDATE, Entity Framework found out what has changed. More about it in lecture 5.
-->

---
class: dense
---

# Calls and references are not the same

<img src="./assets/img/call-and-reference.svg" alt="RecipeService knows the interface, EfRecipeRepository implements it" class="max-h-72">

The service **calls** the repository, but it does not **know** its class. Both know only the interface.

This is **dependency inversion**: the service can be tested without a database, and the database can be replaced without changing the service.

<!--
The red arrow is what happens when the program runs. The black arrows are what is written in the code.

Without the interface, both arrows would go from left to right and the application would depend on the database.
-->

---
class: large-code
---

# Who creates `EfRecipeRepository`?

```csharp {all|1-2|4-5|7-10}
// Application: the service says what it needs
public class RecipeService(IRecipeRepository recipeRepository, /* ... */)

// Infrastructure: which class it gets
services.AddScoped<IRecipeRepository, EfRecipeRepository>();

// Presentation: everything is put together when the application starts
builder.Services
    .AddApplicationServices()
    .AddInfraServices(options);
```

<CodeSource name="L03/register-services"> (shortened)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0><b>Dependency injection:</b> a class does not create what it needs, it gets it in the constructor.</template>
<template #1>No <code>new EfRecipeRepository()</code> in the service. A test can pass another implementation.</template>
<template #2>Who asks for the interface gets this class.</template>
<template #3>This is the only reason why Presentation references Infrastructure.</template>
</v-switch>
</div>

<!--
The service knows only the interface, but somebody has to create the real object. Ask who.

[click] The service only says what it needs. It is an ordinary parameter of a constructor.

[click] One line connects the interface with the class. The container creates the objects, we do not write new.

[click] The application calls both methods when it starts. You will need this in phase 2, for phase 1 it is enough to know that it exists.
-->

---
clicks: 4
---

# What if the domain wants the database?

<script setup>
import session from './assets/terminal/dependency.cast?raw'
</script>

<Terminal :cast="session" />

<!--
Somebody in the team wants to save the recipe directly from the domain. One click plays one command.

[click] Read the code. Ask what the compiler will say.

[click] The domain has no reference to the infrastructure, so it does not know the class. The mistake is on the first line.

[click] The colleague does not give up and adds the reference.

[click] It does not help. Infrastructure already depends on the domain, and a circle is not allowed. The projects guard the direction for us, that is why layers are projects and not only folders.
-->

---

# Do I need this layer?

| Layer | Why it exists | When something simpler is enough |
|---|---|---|
| **Domain** | rules in one place, tested in memory | the application only edits rows of a table |
| **Application** | one place for each operation, shared by several UIs | one small UI, operations with a single step |
| **Infrastructure** | database details do not leak into other code | a script or a prototype |
| **Presentation** | the UI can change without touching the rules | always needed, but may be a console |

`1-simple` has only a domain and a console, and that is right for its size.

In the project you use all four layers, because the goal is to learn them.

<!--
Every layer costs something, so there has to be a reason for it. For a small script one project is right. In your project all four are mandatory, because you are learning them.
-->

---
layout: section
---

# Software Architectures

---

# Basic terms

- **Framework**: reusable code that calls your code and gives it a structure, for example MAUI
- **Software architecture**: the main parts of a system, their responsibilities and dependencies
- **Layer**: logical division of the code, for example a project
- **Tier**: physical division, for example a separate server
- **Monolith**: one deployed application, it can still have clear layers

CookBook has **four layers** but only **one tier**: everything including SQLite runs on the user's device.

<!--
The important pair is layer and tier. A layer is about code, a tier is about computers. People mix them all the time.
-->

---
class: dense
---

# Layered architecture

Each layer **depends** on the layers beneath it and does not know the layers above it.

**Advantages**

- To work on a layer, you only need to understand the layers beneath it.
- A layer can be replaced by another implementation.
- Several higher layers can share a lower one.

**Disadvantages**

- Some changes go through all layers: a new field in the UI usually needs a column in the database.
- Extra layers cost time and code, extra tiers also cost performance.

[Read more](https://herbertograca.com/2017/08/03/layered-architecture/)

<!--
The general idea, older than Clean Architecture. The rule is the same as today: know only what is beneath you. The question is what is at the bottom.
-->

---
class: dense
---

# From one tier to three

<img src="./assets/img/tiers.svg" alt="One, two and three tiers" class="max-h-88">

The layers stay the same, only the number of computers grows.

<!--
The three boxes are the same in every column, only the dashed frames change. First one big computer, then a client and a server, then a separate server for the logic.

In all three pictures the arrows end in the data. CookBook is one tier, everything runs on one device.
-->

---
class: dense
---

# The traditional three layers

- **User Interface (Presentation)**
  - Receives input and presents output.
  - Calls operations offered by the business layer.
- **Business Logic (Domain)**
  - Implements application behavior and business rules.
  - Coordinates work required by a request.
- **Data Access**
  - Loads and stores data.
  - Contains repositories, queries and ORM-specific code.

Everything depends on data access, so the rules can not be compiled or tested without it. **In the project this is not accepted.**

<!--
This is N-tier: the logic stands on the database. It worked for many years and you will meet it in companies. In the project it is not accepted, because the rules can not live without the database here.
-->

---

# Domain-Driven Design

**Domain-Driven Design (DDD)** is a design approach introduced by Eric Evans in 2003.

- The **domain** is the real-world problem area addressed by the software.
- A **domain model** expresses its important concepts, behavior, rules and relationships.
- Developers and domain experts build a shared **ubiquitous language**.
- The model aims to represent business behavior, not merely database structure.

DDD does not prescribe one application architecture.

<!--
One idea is enough: the code speaks the same language as the people who asked for it. The author is Eric Evans, the book is from 2003.
-->

---

# Architectures commonly paired with DDD

- **Hexagonal Architecture (2005)** isolates the application behind ports and adapters.
- **Onion Architecture (2008)** places the Domain Model at the center.
- **Clean Architecture (2012)** separates enterprise rules, use cases, adapters and technical details.

They share an inside-outside boundary and protect business rules from infrastructure.

<!--
Three names for nearly the same idea: rules inside, technology outside. You only need to recognise the names. Onion Architecture is in the part for self-study.
-->

---
class: dense
---

# Clean Architecture

<div class="grid grid-cols-2 gap-6 items-center">

![Circles of Clean Architecture](./assets/img/clean_arch_martin-en.webp)

<div>

| Circle | In CookBook |
|---|---|
| **Entities** | `Recipe`, `RecipeName` |
| **Use cases** | `RecipeService` |
| **Interface adapters** | `EfRecipeRepository`, view models |
| **Frameworks, drivers** | MAUI, EF Core, SQLite |

**All references point to the center.**

</div>
</div>

<!--
Start in the middle: the rules, around them the operations, then everything that translates between us and the world. The picture is by Robert Martin, from 2012.

The number of circles is not important, the direction of the arrows is.
-->

---
class: dense
---

# Three layers, or Clean Architecture?

| | Three layers | Clean Architecture |
|---|---|---|
| What we start with | often the database | the rules |
| References point to | data access | the domain |
| Test of a rule | needs a replacement for data access | an ordinary object in memory |
| Another database | can change the logic | changes the infrastructure |
| Price | little code at the start | more projects, interfaces and mapping |
| Suits | small applications without many rules | rules that live for years |

Clean Architecture is **not** right for every application. A form over one table does not need it.

<!--
Read the row about tests, that is what you will feel first: phase 1 has tests and no database.

Then the last two rows. It is not free, and saying "we do not need it here" is sometimes the right answer. In our course you use it to learn it.
-->

---

# Anti-pattern: Lasagna Architecture

Too many layers that only pass calls to the next one:

- proxy methods and classes without any logic of their own;
- **over-abstraction** in search of a perfect design;
- a small change has to be repeated in every layer.

**Before adding an abstraction, name the problem it solves.**

![](./assets/img/lasagna.webp)

<!--
The other extreme. A method that only calls a method with the same name in the next layer is a warning. For every new layer or interface, say which problem it solves.
-->

---

# Where CookBook stands

- `2-clean-services` uses the dependency rule of Clean Architecture: everything points to the Domain.
- Its application layer consists of ordinary services.
- It is pragmatic: services query `DbSet` through `ICookBookDbContext`, so the application layer knows EF Core.

**Version 3** splits services into commands and queries and adds domain events. The dependencies between the layers stay the same.

<!--
CookBook follows the direction, but it is not perfect on purpose: the services know DbSet. We save many interfaces and pay with a dependency on EF Core. This is the kind of decision we will ask about at the defence. Then a break.
-->

---
layout: section
---

# The Domain Layer

---

# Start with the language of the problem

The CookBook domain talks about:

- recipes and ingredients;
- preparation duration and recipe type;
- ingredient amounts and measurement units;
- adding, updating and removing ingredients;
- reviews and their marks.

Good domain code uses the same vocabulary as the requirements.

<!--
Close the database and open the assignment. Nouns are candidates for types, verbs for methods.
-->

---

# Business rules are executable constraints

Examples from CookBook:

- a recipe name has at least three characters;
- preparation duration is positive;
- ingredient amount is positive;
- a recipe contains between one and ten ingredients;
- a review mark is between one and five.

The Domain must prevent states that violate these rules.

<!--
These five sentences are the whole reason for the domain. Each of them will be one check and at least two tests.
-->

---
class: large-code
---

# From version 1 to version 2

`1-simple` checks the rule when the recipe is created:

```csharp {all|1,3}
public Recipe(string name, /* ... */)
{
    CheckName(name); // throws CookBookException
```

<CodeSource name="L03/v1-constructor"> (shortened)</CodeSource>

`2-clean-services` moves the rule to a type of its own:

```csharp {all|1}{at:2}
public static Result<Recipe> Create(RecipeName name, /* ... */)
```

The rules are the same. Version 2 makes them visible in method signatures.

<!--
You know the first version from lecture 2. The constructor checks the name and throws.

[click] In version 1, every method that gets a name has to remember to check it.

[click] In version 2, the type says that the name has already been checked, and the result says that creating a recipe can fail.
-->

---
class: dense
---

# Entity, or value object?

| | Entity | Value object |
|---|---|---|
| Question | **which one** is it? | **what** is it? |
| Compared by | `Id` | all values |
| Changes | yes, and it is still the same one | never, we create another one |
| Checks | rules between its values | its own value |
| In CookBook | `Recipe`, `RecipeIngredient`, `RecipeReview`, `Ingredient` | `RecipeName`, `RecipeDuration`, `IngredientAmount`, `ImageUrl` |

A renamed recipe is still the same recipe. Two recipes called "Pancakes" are two recipes, but two names "Pancakes" are the same name. **Compare entities by `Id`, not by `==`.**

<!--
You know the technical part from lecture 2: EntityBase with an Id, and records compared by value. Here is the reason for it.

One detail of CookBook: its entities are records too, so the operator == compares all values. When you ask if it is the same recipe, compare the Id.
-->

---

# Which one is it?

1. The amount "200 g" in a recipe
2. A review of a recipe
3. The address of an image
4. A 100-crown banknote

<v-click>

<div class="callout">

1. **Value object:** 200 g is 200 g.
2. **Entity:** two people can write the same text, and there are still two reviews.
3. **Value object:** another address is another image.
4. **It depends.** In a shop only the value matters. For the bank that prints and registers it, every banknote has its number.

</div>

</v-click>

<!--
Let students vote line by line: hands up for an entity.

[click] The last one is the most important. The answer is not in the thing itself but in the application you write. You will have the same discussion in your team.
-->

---

# A value object makes invalid input explicit

Inside `record RecipeName`:

<<< ../_snippets/L03/recipe-name.cs {all|1|3-6|8-13}

<CodeSource name="L03/recipe-name.cs" />

<div class="callout">
<v-switch at="1">
<template #0>A name that breaks the rule does not exist as an object.</template>
<template #1><b>No setter:</b> the value never changes.</template>
<template #2><b>Private constructor:</b> nobody can skip the check.</template>
<template #3><b>One way in:</b> the method returns a name, or an error.</template>
</v-switch>
</div>

<!--
The usual shape of a value object. You can use it for all of them.

[click] The value can be read, but there is no setter.

[click] The constructor is private, so nobody outside can create a name without the check.

[click] The only way in. The caller gets a name or an error, never a wrong name.
-->

---
class: large-code
---

# Primitive versus domain type

```csharp
Result UpdateName(string newName)
```

What does the string contain? Has it been validated?

```csharp
Result UpdateName(RecipeName newName)
```

The type communicates meaning and guarantees that its creation rules passed.

<!--
Read only the signatures. In the first one you have to look inside, or trust the caller. The second one answers both questions.
-->

---
class: large-code
---

# A value object with two values

For how many people is a meal? **From – to**:

<<< ../Lecture_05/assets/sln/Tests/PortionsTests.cs#portions {all|3-4|6-9|11}

<div class="callout">
<v-switch at="1">
<template #0>One number alone is right or wrong. Two numbers can be wrong <b>together</b>.</template>
<template #1>Both values are in one object, one without the other makes no sense.</template>
<template #2>The rule <b>between them</b> is checked in one place: the lower number first.</template>
<template #3>A question about the value belongs to the value.</template>
</v-switch>
</div>

<!--
So far each value object had one value inside. Then somebody could say that it is only a number with a check.

[click] The numbers belong together, like a start and an end.

[click] Without this type, every method with two numbers would have to check their order. And one day somebody would swap them.

[click] The knowledge is next to the data, not in a service.

Look for something like this in your assignment. How to save it to a database comes in lecture 5.
-->

---

# Not everything needs its own type

`Ingredient.Name` is an ordinary `string`:

<<< ../_snippets/L03/create-ingredient.cs {all|3-4}

<CodeSource name="L03/create-ingredient.cs" />

A value object pays off when the value has rules **and** appears in several places. A single check used in one entity can stay in that entity.

<!--
Do not write a value object for every string, it would be a lasagna.

[click] One rule in one place, so an ordinary check is enough. If the same rule appeared in a second entity, I would create the type.
-->

---

# An aggregate is a consistency boundary

An **aggregate** is a group of related domain objects changed as one unit.

It has exactly one public entry point: the **aggregate root**.

The root:

- protects invariants;
- controls modifications to child entities;
- is loaded and saved together with everything it owns.

In code it is marked by `IAggregateRoot`. Only aggregate roots have a repository.

<!--
One object is responsible for a whole group. Whoever wants to change anything inside has to go through it. The test: what has to be loaded together to check the rules?
-->

---
class: dense
---

# CookBook has two aggregates

<img src="./assets/img/domain-model-layered.svg" alt="Recipe and Ingredient aggregates" class="max-h-88">

`Recipe` owns its ingredient entries and reviews. `Ingredient` lives on its own, so recipes refer to it only by its id.

<!--
The two large frames are aggregates. A review makes no sense without its recipe, so it is inside. An ingredient is used by many recipes, so it stands alone and the recipe remembers only its id. Notice that RecipeIngredient connects a recipe with an ingredient and has its own data: the amount and the unit.
-->

---
class: dense
---

# The root owns changes

The list is private, so `recipe.Ingredients.Add(item)` does not compile. Everybody asks the recipe:

<<< ../_snippets/L03/add-ingredient.cs {all|3-4|6-9|11-13}

<CodeSource name="L03/add-ingredient.cs" />

<div class="callout">
<v-switch at="1">
<template #0>The method can enforce every rule involved in the change.</template>
<template #1><b>Limit:</b> a recipe has at most ten ingredients.</template>
<template #2><b>Delegate:</b> the ingredient entry is created by its own factory.</template>
<template #3><b>Change the state</b> only when everything is valid.</template>
</v-switch>
</div>

<!--
The private list with a read-only view is from lecture 2. Now we see why the method is worth it.

[click] First the rule of the whole recipe: at most ten.

[click] Then the rules of the entry itself, it checks them on its own.

[click] The list changes in the last step, when nothing can fail.
-->

---
class: dense
---

# An invariant lives next to the state

<<< ../_snippets/L03/remove-ingredient.cs {all|5-6|8-9|11}

<CodeSource name="L03/remove-ingredient.cs" />

<div class="callout">
<v-switch at="1">
<template #0>An <b>invariant</b> is a rule that holds all the time.</template>
<template #1>The entry has to exist.</template>
<template #2><b>The invariant:</b> the last ingredient can not be removed.</template>
<template #3>Check first, change the state last.</template>
</v-switch>
</div>

<!--
Invariant is a long word for a simple thing: a rule that is true before and after every method.

[click] The user may work with old data, so the entry does not have to exist.

[click] The last ingredient can not be removed. No other place in the application has to think about it.

[click] All checks have passed, now we can change the state.
-->

---
class: large-code
---

# Factories protect object creation

```csharp {all|1|5-6|8-10}
private Recipe(/* valid values */) : base(id) { /* ... */ }

public static Result<Recipe> Create(/* ... */)
{
    if (ingredients.Count == 0)
        return Result.Failure<Recipe>(/* error */);

    var recipe = new Recipe(id, name, /* ... */);
    // adds ingredients, returns a failure if any of them is refused
    return Result.Success(recipe);
}
```

<CodeSource name="L03/create-recipe"> (shortened)</CodeSource>

A constructor can only create an object or throw. It can not return a `Result`.

The private constructor leaves a single way to create a recipe.

<!--
How to create an object that can fail without an exception?

[click] Nobody outside can call the constructor.

[click] The method checks the rules first and returns a failure.

[click] Only then it creates the recipe. We will write this in the exercise.
-->

---

# Organize by domain concept

```text
CookBook.Domain/
├── Ingredients/
│   ├── Errors/
│   └── Ingredient.cs
├── Recipes/
│   ├── Enums/
│   ├── Errors/
│   ├── ValueObjects/
│   ├── Recipe.cs
│   ├── RecipeIngredient.cs
│   └── RecipeReview.cs
├── Shared/
├── Error.cs
└── Result.cs
```

Related behavior stays close to the vocabulary it implements.

<!--
When you look for a rule about recipes, you open the folder Recipes. A folder called Entities or Helpers would not tell you anything.
-->

---

# Domain tests read like rules

<<< ../_snippets/L03/test-without-ingredients.cs {all|2|4-10|12-13}

<CodeSource name="L03/test-without-ingredients.cs" />

No database or mock is needed. Testing is the topic of the next lecture.

<!--
A rule and its test. Read the name of the method aloud, it is a sentence.

[click] The name says what is done and what should happen.

[click] A recipe without ingredients: the empty brackets at the end.

[click] It has to fail, and for the right reason. No database, it takes a few milliseconds. How to write good tests is the topic of the next lecture.
-->

---
layout: section
---

# Your Project

---
class: dense
---

# From the assignment to the domain

| Step | Ask about the rental |
|---|---|
| 1. Write the rules down | What is forbidden? |
| 2. Find entities and values | Is a period of days a value? |
| 3. Group what changes together, choose its root | Whom do you ask when a piece is returned? |
| 4. Write methods, not setters | What is the operation called in the assignment? |
| 5. Return failures | What will the user read? |
| 6. Test every rule | What is just inside and just over the limit? |

Some rules need to know **other rentals**. Which layer checks them?

<!--
The assignment is a rental of equipment. The questions are on purpose without answers, this is what phase 1 is about.

Stop at the last question and remind the slide where we voted about the ingredient with the same name.
-->

---

# Phase 1: the domain and its tests

- entities, value objects and aggregates for the whole topic, including the many-to-many relationship;
- methods that guard the rules, no public setters, no public `List`;
- expected errors returned as `Result`;
- tests of every rule in the domain: a valid and an invalid case;
- `docs/rules.md`: all rules, with at least three of your own;
- wireframes of the screens;
- a project in Azure DevOps and a request for CI.

**You do not need a database or a UI yet.** Submission: 14 March 2027.

<!--
The database, migrations and the diagram are in phase 2. Do not wait with the request for CI, the approval can take several days. Next week: how to write the tests and run them in CI.
-->

---

# Common mistakes

- **Public setters everywhere:** anyone can break the rules.
- **Rules in the view model:** another screen forgets them.
- **Starting with database tables:** start with the language of the problem.
- **A public `List`:** the aggregate loses control of its content.
- **Copying CookBook without understanding it:** at the defence you explain your code.

<!--
All of these come from real projects. The first four are the same mistake: the rule is not where the data are.
-->

---

# What to remember

- **All references point to the domain.** The domain knows nobody.
- A service **loads, lets the domain decide and saves**.
- The application says **what** it needs with an interface, the infrastructure says **how**.
- An entity has an **identity**, a value object is **its value**.
- An aggregate root is the **only way** to change what it owns.
- An expected failure is a **return value**, not an exception.

> Model the rules first. Attach the technical details afterwards.

**Next: the exercise.** We take a recipe that accepts every nonsense and turn it into an aggregate.

<!--
If students remember only one thing, it should be the first line. Then the break, and in the exercise we write most of this.
-->

---
layout: section
---

# For Self-Study

---

# Check your understanding

1. In which layer is the rule "a recipe has 1–10 ingredients" and why there?
2. Why is `IRecipeRepository` in the application layer and not in the infrastructure?
3. What is the difference between an entity and a value object?
4. Why is `Recipe.Ingredients` read-only outside `Recipe`?
5. When would you return a `Result` and when throw an exception?
6. Is Clean Architecture the right choice for every application?
7. Why is a circular reference between two projects an error and not a warning?
8. What does the container do when a class asks for `IRecipeRepository`?

---
class: dense
---

# `Result<T>` carries one of two outcomes

```csharp {all|10-11|3-5|12-14}
public class Result<T> : Result
{
    public T Value => IsSuccess
        ? field!
        : throw new InvalidOperationException();
}

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error => IsFailure
        ? field!
        : throw new InvalidOperationException();
}
```

<CodeSource name="L03/result"> (shortened)</CodeSource>

Accessing the value of a failure throws, so a forgotten check shows up quickly.

---
class: large-code
---

# Errors are data

```csharp {all|3|4-5}
public sealed record Error
{
    public required string Code { get; init; }
    public required string Message { get; init; }
    public object[] Arguments { get; init; } = [];
}
```

<CodeSource name="L03/error"> (shortened)</CodeSource>

An error code is stable for software. A message is useful for people.

Presentation decides how the error is displayed, for example in Czech or English.

---

# Onion Architecture

<div class="grid grid-cols-2 gap-8 items-center">

![Onion Architecture](./assets/img/onion-architecture.svg)

<div>

Jeffrey Palermo introduced Onion Architecture in **2008**.

- The application is built around an **independent Domain Model**.
- Dependencies point **toward the center**. Outer layers implement interfaces defined by inner layers.

</div>
</div>

---

# Version 3 on one picture

<img src="./assets/img/navrh_architektura-en.webp" alt="Clean Architecture in version 3" class="max-h-72">

Commands, queries and event handlers replace the services. The arrows still point to the center.

---
class: large-code
---

# Version 3: strongly typed ids

<<< ../_snippets/L03/v3-recipe-id.cs

<<< ../_snippets/L03/v3-ingredient-id.cs

<CodeSource name="L03/v3-ingredient-id.cs" />

```csharp
recipe.AddIngredient(recipe.Id, amount, unit); // wrong id
```

- With `Guid` this compiles and fails later.
- With `IngredientId` it is a **compile-time error**.

The price: a type and a database conversion for each entity. **Optional in the project.**

---
class: large-code
---

# Version 3: domain events

<<< ../_snippets/L03/v3-update-name.cs {all|5}

<CodeSource name="L03/v3-update-name.cs" />

The Domain records **what happened**. Application and Infrastructure decide what happens next.

For example, renaming a recipe sends an e-mail and the recipe does not know about it. **Optional in the project.**

---
class: dense
---

# References and further reading

- Milan Jovanović, [**The Beginner's Guide to Clean Architecture**](https://youtu.be/TQdLgzVk2T8?si=rTar0PI-i6nP2eWu).
- Robert C. Martin, *Clean Architecture*, 2017.
- Eric Evans, *Domain-Driven Design*, 2003.
- Alistair Cockburn, [Hexagonal Architecture](https://alistair.cockburn.us/hexagonal-architecture), 2005.
- Jeffrey Palermo, [The Onion Architecture](https://jeffreypalermo.com/2008/07/the-onion-architecture-part-1/), 2008.
- Robert C. Martin, [The Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html), 2012.
- Microsoft, [Domain model structure](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/microservice-domain-model).
- Adam Varsányi, *Migrace technologického kurzu ICS na Clean Architecture*, 2026.

This lecture is based on the draft and sample code by Adam Varsányi.
