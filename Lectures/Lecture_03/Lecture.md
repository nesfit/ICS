---
title: ICS 03 - Architectures and the Domain
css: _reveal-md/theme.css,assets/lecture.css
theme: simple
separator: "^---$"
verticalSeparator: "^\\+\\+\\+$"
highlightTheme: "vs"
revealOptions:
  navigationMode: linear
  slideNumber: "c/t"
  showSlideNumber: all
---

# Architectures and the Domain

## What the whole application looks like and where its rules live

<div class="right">[ Jan Pluskal &lt;pluskal@vut.cz&gt;  ]</div>

---

## Lecture Outline
1. The whole application: layers and one click through all of them
2. Architectures: from one tier to Clean Architecture
3. The Domain layer: entities, value objects, aggregates and errors
4. What to do in phase 1 of the project

+++

### Three versions of CookBook

| Folder | What it shows | Use it for |
|---|---|---|
| `1-simple` | classes, rules and a console | the first two lectures |
| `2-layered` | layers, database, MAUI | **the mandatory base of your project** |
| `3-clean` | MediatR, CQRS, domain events | optional extensions |

This lecture uses the code of `2-layered`. Slides about the extensions are marked **Version 3**.

---

# The Whole Application

+++

### What can the user do?

- browse, filter and sort recipes;
- create, edit and delete a recipe;
- add ingredients with an amount and a unit;
- write reviews.

Everything else in the application exists to support these operations.

**Where in the code would you look for the rule "a recipe has 1–10 ingredients"?**

+++

### Four projects, one direction

![Layers of the CookBook application](assets/img/cookbook-layers.svg) <!-- .element: class="architecture-diagram" -->

+++

### What each layer is responsible for

| Layer | Question it answers | Must not contain |
|---|---|---|
| **Presentation** | What does the user see and click? | business rules, SQL |
| **Application** | What steps does the operation have? | UI, SQL details |
| **Domain** | What is allowed? | UI, database, frameworks |
| **Infrastructure** | How is it stored? | decisions about business rules |

The Domain project has **no reference** to any other project or package.

+++

### One click through all layers

The user renames a recipe and clicks **Save**:

![Sequence of calls when a recipe is saved](assets/img/save-recipe-flow.svg) <!-- .element: class="architecture-diagram flow-diagram" -->

+++

### Step 1: the view binds a button

`RecipeFormBaseControl.xaml` (shortened)

```xml
<Button Text="{x:Static t:RecipeFormBaseControlTexts.Save_Button_Text}"
        Command="{Binding Source={x:Reference Root},
                          Path=SaveCommand}" />
```

- The view knows which command to run, not what the command does.
- `RecipeEditView` connects `SaveCommand` to `SaveRecipeCommand` of the view model.

Details come in the lectures on MVVM and MAUI.

+++

### Step 2: the view model calls a service

`RecipeEditViewModel.cs` (shortened)

```csharp
[RelayCommand]
private async Task SaveRecipeAsync()
{
    if (!await ValidateRecipeAsync())
        return;

    var request = new RecipeUpdateWithIngredientsRequest(
        /* form values */);
    var updateResult = await recipeService.UpdateAsync(request);
    if (!updateResult.IsSuccess)
        return;

    NavigationService.SendBackButtonPressed();
}
```

It translates the form into a request. It does not know that a database exists.

+++

### Step 3: the service runs the operation

`RecipeService.UpdateAsync` (shortened to the name)

```csharp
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

**Load, let the domain decide, save.** Most operations that change data look like this.

+++

### Step 4: the domain applies its rules

`Recipe.cs`

```csharp
public Result UpdateName(RecipeName newName)
{
    if (Name != newName)
    {
        Name = newName;
    }

    return Result.Success();
}
```

There is no check of the length here. Why?

A `RecipeName` with fewer than three characters **can not be created**, so the method can not receive one.

+++

### Step 5: the infrastructure talks to the database

The application layer defines what it needs:

```csharp
public interface IRecipeRepository : IRepository<Recipe> { /* ... */ }
```

The infrastructure layer implements it:

```csharp
public class EfRecipeRepository(CookBookDbContext dbContext)
    : EfRepository<Recipe>(dbContext), IRecipeRepository
{
    public override async Task<Recipe?> GetByIdAsync(Guid id)
        => await DbSet
            .Include(recipe => recipe.Ingredients)
            .Include(recipe => recipe.Reviews)
            .SingleOrDefaultAsync(recipe => recipe.Id == id);
}
```

+++

### And back to the user

1. EF Core compares the loaded recipe with its current state and sends an `UPDATE`.
2. The service returns `Result.Success(recipe.Id)`.
3. The view model tells the other screens to refresh and navigates back.

**When something fails,** the service returns the error before `SaveChangesAsync`, so nothing is saved.

+++

### Calls and references are not the same

- **Call at runtime:** `RecipeService` → `EfRecipeRepository`
- **Reference in code:** `Infrastructure` → `Application`

The interface turns the arrow around: the service knows only `IRecipeRepository`.

This is **dependency inversion**. It lets you test the service without a database and replace the database without changing the service.

Presentation references Infrastructure only to register its classes when the application starts.

+++

### Do I need this layer?

| Layer | Why it exists | When something simpler is enough |
|---|---|---|
| **Domain** | rules in one place, tested in memory | the application only edits rows of a table |
| **Application** | one place for each operation, shared by several UIs | one small UI, operations with a single step |
| **Infrastructure** | database details do not leak into other code | a script or a prototype |
| **Presentation** | the UI can change without touching the rules | always needed, but may be a console |

`1-simple` has only a domain and a console, and that is right for its size.

In the project you use all four layers, because the goal is to learn them.

---

# Software Architectures

+++

### Basic terms

- **Framework**: reusable code that calls your code and gives it a structure, for example MAUI
- **Software architecture**: the main parts of a system, their responsibilities and dependencies
- **Layer**: logical division of the code, for example a project
- **Tier**: physical division, for example a separate server
- **Monolith**: one deployed application, it can still have clear layers

CookBook has **four layers** but only **one tier**: everything including SQLite runs on the user's device.

+++

### Layered architecture

Each layer **depends** on the layers beneath it and does not know the layers above it.

**Advantages**

- To work on a layer, you only need to understand the layers beneath it.
- A layer can be replaced by another implementation.
- Several higher layers can share a lower one.

**Disadvantages**

- Some changes go through all layers: a new field in the UI usually needs a column in the database.
- Extra layers cost time and code, extra tiers also cost performance.

[Read more](https://herbertograca.com/2017/08/03/layered-architecture/)

+++

### The 60s and 70s - 1 tier

- Applications were simple and difficult to scale.
- Users worked through a command-line interface on a terminal.
- The application and its data ran on the same computer.
- Most applications served a single user.

![](assets/img/1960s-70s-layered-architecture-1-tier.png) <!-- .element: class="r-stretch" -->

+++

### From one tier to two tiers

- During the 1980s and 1990s, client-server systems separated the client from shared infrastructure.
- Applications accessed shared data through the network.
- One server could support multiple users.

![](assets/img/2tier.drawio.png) <!-- .element: class="r-stretch" -->

+++

### Layering after the mid 90s - 3 tier / n-tier

- The user interface runs on a client or in a browser.
- Business logic runs on an application server.
- Data lives behind a separate data-access boundary.

![](assets/img/3tier.drawio.png) <!-- .element: class="r-stretch" -->

+++

### The traditional three layers

- **User Interface (Presentation)**
  - Receives input and presents output.
  - Calls operations offered by the business layer.
- **Business Logic (Domain)**
  - Implements application behavior and business rules.
  - Coordinates work required by a request.
- **Data Access**
  - Loads and stores data.
  - Contains repositories, queries and ORM-specific code.

Dependencies and calls normally point from the UI toward the data-access layer.

+++

### Domain-Driven Design

**Domain-Driven Design (DDD)** is a design approach introduced by Eric Evans in 2003.

- The **domain** is the real-world problem area addressed by the software.
- A **domain model** expresses its important concepts, behavior, rules and relationships.
- Developers and domain experts build a shared **ubiquitous language**.
- The model aims to represent business behavior, not merely database structure.

DDD does not prescribe one application architecture.

Note:
[Sources]
- Adam Varsányi, Migrace technologického kurzu ICS na Clean Architecture, section 3.4.
- Eric Evans, Domain-Driven Design, 2003.

+++

### Architectures commonly paired with DDD

- **Hexagonal Architecture (2005)** isolates the application behind ports and adapters.
- **Onion Architecture (2008)** places the Domain Model at the center.
- **Clean Architecture (2012)** separates enterprise rules, use cases, adapters and technical details.

They share an inside-outside boundary and protect business rules from infrastructure.

+++

### Onion Architecture

<div class="architecture-split onion-split">
  <div class="architecture-visual">
    <img src="assets/img/onion-architecture-supplied.png" alt="Onion Architecture diagram">
  </div>
  <div class="architecture-copy">
    <p>Jeffrey Palermo introduced Onion Architecture in <strong>2008</strong>.</p>
    <ul>
      <li>The application is built around an <strong>independent Domain Model</strong>.</li>
      <li>Dependencies point <strong>toward the center</strong>. Outer layers implement interfaces defined by inner layers.</li>
    </ul>
  </div>
</div>

Note:
[Sources]
- Jeffrey Palermo, The Onion Architecture: part 1, 2008: https://jeffreypalermo.com/2008/07/the-onion-architecture-part-1/
- Diagram supplied with the lecture materials.

+++

### Clean Architecture

![](assets/img/clean_arch_martin-en.png) <!-- .element: class="architecture-diagram clean-martin-diagram" -->

+++

### Clean Architecture layers

- **Domain / Entities**
  - Stable enterprise or domain-wide business rules.
- **Application / Use Cases**
  - Application-specific workflows that orchestrate the Domain.
- **Interface Adapters**
  - Controllers, presenters, repository implementations and data conversion.
- **Frameworks and Drivers**
  - UI frameworks, databases, devices and external services.

All source-code dependencies point toward the center.

Note:
[Sources]
- Robert C. Martin, The Clean Architecture, 2012: https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html
- Adam Varsányi, thesis section 3.3.

+++

### Layered and Clean Architecture

| | Traditional three-layer | Clean Architecture |
|---|---|---|
| Design starting point | Often the database model | Domain model and business rules |
| Dependency direction | Top-down toward data access | Inward toward business policy |
| Database | Foundation of lower layers | Replaceable implementation detail |
| Business logic tests | Often require lower-layer substitutes | Run without UI, database or external systems |
| Technology changes | Can ripple into higher layers | Mostly affect outer layers |

Note:
[Sources]
- Adam Varsányi, thesis section 3.5, pages 28-29.

+++

### Choosing between them

**Traditional three-layer architecture**

- Easy to understand and quick to implement.
- Fits smaller systems with limited business logic and fewer integrations.
- Database changes and cross-layer requirements may cause broad refactoring.
- Pass-through layers can add needless code and runtime overhead.

**Clean Architecture**

- Improves isolation, testability and technology replacement.
- Fits larger, long-lived systems with richer business rules.
- Requires more abstractions, interfaces and architectural discipline.
- Its initial cost may not be justified for a small CRUD application.

Note:
[Sources]
- Adam Varsányi, thesis section 3.5, pages 28-29.

+++

### Anti-pattern: Lasagna Architecture

Too many layers that only pass calls to the next one:

- proxy methods and classes without any logic of their own;
- **over-abstraction** in search of a perfect design;
- a small change has to be repeated in every layer.

**Before adding an abstraction, name the problem it solves.**

![](assets/img/lasagna.png) <!-- .element: class="r-stretch" -->

+++

### Where CookBook stands

- `2-layered` uses the dependency rule of Clean Architecture: everything points to the Domain.
- Its application layer consists of ordinary services.
- It is pragmatic: services query `DbSet` through `ICookBookDbContext`, so the application layer knows EF Core.

**Version 3** splits services into commands and queries and adds domain events. The dependencies between the layers stay the same.

+++

### Version 3 on one picture

![Clean Architecture in version 3](assets/img/navrh_architektura-en.png) <!-- .element: class="architecture-diagram course-diagram" -->

Commands, queries and event handlers replace the services. The arrows still point to the center.

---

# The Domain Layer

+++

### Start with the language of the problem

The CookBook domain talks about:

- recipes and ingredients;
- preparation duration and recipe type;
- ingredient amounts and measurement units;
- adding, updating and removing ingredients;
- reviews and their marks.

Good domain code uses the same vocabulary as the requirements.

Note:
[Sources]
- Adam Varsányi, Migrace technologického kurzu ICS na Clean Architecture, sections 3.4 and 5.1.
- Eric Evans, Domain-Driven Design, 2003.

+++

### Business rules are executable constraints

Examples from CookBook:

- a recipe name has at least three characters;
- preparation duration is positive;
- ingredient amount is positive;
- a recipe contains between one and ten ingredients;
- a review mark is between one and five.

The Domain must prevent states that violate these rules.

+++

### From version 1 to version 2

`1-simple` checks the rule when the recipe is created:

```csharp
public Recipe(string name, /* ... */)
{
    CheckName(name); // throws CookBookException
```

`2-layered` moves the rule to a type of its own:

```csharp
public static Result<Recipe> Create(RecipeName name, /* ... */)
```

The rules are the same. Version 2 makes them visible in method signatures.

+++

### An entity has an identity

An **entity** stays the same even when its values change.

```csharp
public abstract record EntityBase(Guid Id) : IEntity
{
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
}
```

- A recipe remains the same recipe after it is renamed.
- Two recipes called "Pancakes" are still two different recipes.

Examples: `Recipe`, `RecipeIngredient`, `RecipeReview`, `Ingredient`

+++

### A value object is defined by its value

A **value object**:

- has no independent identity;
- represents one meaningful concept;
- validates its own allowed values;
- is preferably immutable;
- compares by value.

Examples: `RecipeName`, `RecipeDuration`, `IngredientAmount`, `ImageUrl`.

+++

### A value object makes invalid input explicit

```csharp
public record RecipeName // interfaces omitted
{
    public string Value { get; }

    private RecipeName(string value) => Value = value;

    public static Result<RecipeName> CreateObject(string value)
        => string.IsNullOrWhiteSpace(value) || value.Length < 3
            ? Result.Failure<RecipeName>(
                RecipeValueObjectsErrors.RecipeNameNotInvalidError())
            : Result.Success(new RecipeName(value));
}
```

+++

### Primitive versus domain type

```csharp
Result UpdateName(string newName)
```

What does the string contain? Has it been validated?

```csharp
Result UpdateName(RecipeName newName)
```

The type communicates meaning and guarantees that its creation rules passed.

+++

### Not everything needs its own type

`Ingredient.Name` is an ordinary `string`:

```csharp
public static Result<Ingredient> Create(
    string name, string? description, ImageUrl? imageUrl)
{
    if (string.IsNullOrEmpty(name))
        return Result.Failure<Ingredient>(
            IngredientErrors.IngredientNameEmptyError());
    // ...
}
```

A value object pays off when the value has rules **and** appears in several places. A single check used in one entity can stay in that entity.

+++

### An aggregate is a consistency boundary

An **aggregate** is a group of related domain objects changed as one unit.

It has exactly one public entry point: the **aggregate root**.

The root:

- protects invariants;
- controls modifications to child entities;
- is loaded and saved together with everything it owns.

In code it is marked by `IAggregateRoot`. Only aggregate roots have a repository.

+++

### CookBook has two aggregates

![Recipe and Ingredient aggregates](assets/img/domain-model-layered.svg) <!-- .element: class="domain-model" -->

`Recipe` owns its ingredient entries and reviews. `Ingredient` lives on its own, so recipes refer to it only by its id.

+++

### The root owns changes

External code should not do this:

```csharp
recipe.Ingredients.Add(item); // not available
```

It asks the aggregate to perform a meaningful operation:

```csharp
var result = recipe.AddIngredient(ingredientId, amount, unit);
```

The method can enforce every rule involved in that change.

+++

### Expose collections as read-only

```csharp
private readonly List<RecipeIngredient> _ingredients = [];

public IReadOnlyCollection<RecipeIngredient> Ingredients
    => _ingredients.AsReadOnly();
```

With a public `List<RecipeIngredient>`, anyone could do this:

```csharp
recipe.Ingredients.Clear(); // a recipe without ingredients
```

With a read-only collection this does not compile.

+++

### An invariant lives next to the state

```csharp
public Result RemoveIngredientByEntryId(Guid entryId)
{
    var idx = _ingredients.FindIndex(i => i.Id == entryId);

    if (idx < 0)
        return Result.Failure(/* not found */);

    if (_ingredients.Count == MinIngredients)
        return Result.Failure(/* at least one required */);

    _ingredients.RemoveAt(idx);
    return Result.Success();
}
```

An **invariant** is a rule that holds all the time. Check first, change the state last.

+++

### Factories protect object creation

```csharp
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

A constructor can only create an object or throw. It can not return a `Result`.

The private constructor leaves a single way to create a recipe.

+++

### Expected failure is not exceptional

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

+++

### `Result<T>` carries one of two outcomes

```csharp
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

Accessing the value of a failure throws, so a forgotten check shows up quickly.

+++

### Errors are data

```csharp
public sealed record Error
{
    public required string Code { get; init; }
    public required string Message { get; init; }
    public object[] Arguments { get; init; } = [];
}
```

An error code is stable for software. A message is useful for people.

Presentation decides how the error is displayed, for example in Czech or English.

+++

### Organize by domain concept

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

+++

### Domain tests read like rules

```csharp
[Fact]
public void Creating_Recipe_Without_Ingredients_Should_ReturnFailure()
{
    var result = Recipe.Create(
        RecipeName.CreateObject(ValidName).Value,
        ValidDescription,
        null,
        RecipeDuration.CreateObject(TimeSpan.FromMinutes(5)).Value,
        RecipeType.Drink,
        []);

    Assert.True(result.IsFailure);
}
```

No database or mock is needed. Testing is the topic of the next lecture.

+++

### Version 3: strongly typed ids

```csharp
public record RecipeId(Guid Value) : StronglyTypedId(Value);
public record IngredientId(Guid Value) : StronglyTypedId(Value);
```

```csharp
recipe.AddIngredient(recipe.Id, amount, unit); // wrong id
```

- With `Guid` this compiles and fails later.
- With `IngredientId` it is a **compile-time error**.

The price: a type and a database conversion for each entity. **Optional in the project.**

+++

### Version 3: domain events

```csharp
public Result UpdateName(RecipeName newName)
{
    if (Name != newName)
    {
        RaiseEvent(new RecipeNameUpdatedEvent(
            Id, Name.Value, newName.Value));
        Name = newName;
    }

    return Result.Success();
}
```

The Domain records **what happened**. Application and Infrastructure decide what happens next.

For example, renaming a recipe sends an e-mail and the recipe does not know about it. **Optional in the project.**

---

# Your Project

+++

### A useful modeling sequence

1. Write the requirements in domain language.
2. Identify identities and value-like concepts.
3. Group objects that must stay consistent together.
4. Choose an aggregate root for each group.
5. Put state changes behind meaningful methods.
6. Return explicit failures when a rule rejects an operation.
7. Test each invariant in memory.

+++

### Phase 1: the domain and its tests

- aggregates and entities with `Guid` ids;
- value objects where they pay off;
- methods for creating and changing objects;
- errors returned as `Result`;
- tests of valid and invalid operations.

Start with the domain. **You do not need a database or a UI yet.**

Next week: how to write the tests and run them in CI.

+++

### Common mistakes

- **Public setters everywhere:** anyone can break the rules.
- **Rules in the view model:** another screen forgets them.
- **Starting with database tables:** start with the language of the problem.
- **A public `List`:** the aggregate loses control of its content.
- **Copying CookBook without understanding it:** a simpler solution you can explain is better.

---

## Check your understanding

1. In which layer is the rule "a recipe has 1–10 ingredients" and why there?
2. Why is `IRecipeRepository` in the application layer and not in the infrastructure?
3. What is the difference between an entity and a value object?
4. Why is `Recipe.Ingredients` read-only outside `Recipe`?
5. When would you return a `Result` and when throw an exception?
6. Is Clean Architecture the right choice for every application?

---

## The main idea

The database, the UI and frameworks matter, but they do not define CookBook.

> Model the rules first. Attach the technical details afterwards.

---

## References and further reading

- Milan Jovanović, [**The Beginner's Guide to Clean Architecture**](https://youtu.be/TQdLgzVk2T8?si=rTar0PI-i6nP2eWu).
- Robert C. Martin, *Clean Architecture*, 2017.
- Eric Evans, *Domain-Driven Design*, 2003.
- Alistair Cockburn, [Hexagonal Architecture](https://alistair.cockburn.us/hexagonal-architecture), 2005.
- Jeffrey Palermo, [The Onion Architecture](https://jeffreypalermo.com/2008/07/the-onion-architecture-part-1/), 2008.
- Robert C. Martin, [The Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html), 2012.
- Microsoft, [Domain model structure](https://learn.microsoft.com/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/microservice-domain-model).
- Adam Varsányi, *Migrace technologického kurzu ICS na Clean Architecture*, 2026.

This lecture is based on the draft and sample code by Adam Varsányi.

---

<!-- Has to stay, because otherwise static build would not contain logo resources referenced in CSS theme -->
![](_reveal-md/img/logo-ics.svg)

---

![](_reveal-md/img/logo.png)
