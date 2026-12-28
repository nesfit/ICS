# Exercise 02: export and import of recipes

A demonstration exercise of 50 minutes after lecture 2. The teacher writes the code and comments on it, students watch and can repeat it at home.

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-02%2Fdevcontainer.json&quickstart=1) runs this exercise with its tests and the debugger in the browser, without installing anything, see [how to start](../README.md).

We continue with the command line of CookBook from [exercise 1](../Exercise-01-CookBookCli/README.md). It learns to export recipes to several formats and to import them back:

```sh
dotnet run --project src/CookBook.ConsoleApp -- export text
dotnet run --project src/CookBook.ConsoleApp -- export json
dotnet run --project src/CookBook.ConsoleApp -- import data/soup.json
```

On this task we show an interface, an abstract class, a record, our own exception and an event. The last part shows where the same ideas are in the complete CookBook.

## The solution

```
CookBook.ConsoleApp   reads the arguments and prints    the end of exercise 1
CookBook.Export       formats                           empty, we write it
CookBook.Domain       recipes and their rules           finished, we add an event and a cause of an error
```

The arrows go only down: the application knows the formats and the domain, the domain knows nobody.

The code after each step is in the folder [steps](steps). When time runs out, jump to any step. It **overwrites** your changes in the files of the exercise:

```sh
dotnet run steps/apply.cs -- 3      # the code after step 3
dotnet run steps/apply.cs -- 0      # back to the beginning
```

## Plan

| Min | Part | From the lecture |
|---|---|---|
| 3 | The solution and its projects | |
| 8 | [1](steps/1) Export to text | interface |
| 8 | [2](steps/2) Export to JSON | polymorphism, record |
| 8 | [3](steps/3) Unknown format | exceptions |
| 8 | [4](steps/4) Export to Markdown | abstract class, `virtual`, `protected` |
| 10 | [5](steps/5) Import | event, exception with a cause, encapsulation |
| 5 | The same ideas in CookBook | |

When time runs out: apply step 4 instead of writing it, or leave the end for self-study. Do not leave out steps 3 and 5.

### 1. Export to text

1. In `CookBook.Export` write the interface `IRecipeExporter`: the name of the format and one method.
2. Write `TextExporter`. Let the IDE generate the members of the interface.
3. Add the command `export` to `Program.cs`. The variable has the type `IRecipeExporter`, not `TextExporter`.

Ask: why do we need the interface when there is only one format? **So far we do not.** We will see in the next step.

### 2. Export to JSON

1. Write the records `RecipeRecord` and `IngredientRecord`. They describe the file, not the domain.
2. Write `JsonExporter`. `System.Text.Json` does the work.
3. In `Program.cs` create an array of exporters and the method `FindExporter`.
4. Run `export json`, then `export pdf`.

Show: the line that calls `exporter.Export(…)` has not changed. It does not know which class it uses.

**The last step contains a mistake on purpose:** `export pdf` prints text and pretends that everything is fine.

### 3. Unknown format

1. Write `UnknownFormatException`. It is derived from `CookBookException` and remembers the format.
2. Throw it in `FindExporter`, do not catch it yet. Run `export pdf` and read the output from the top: type, message, our first line.
3. Put `try` and `catch (CookBookException exception)` around the `switch`.

Ask: why not `catch (Exception exception)`? An error in our code would look like a mistake of the user.

### 4. Export to Markdown

1. A Markdown exporter would have the same two loops as the text one. Move them to the abstract class `LineExporter`.
2. `FormatRecipe` is `abstract`, every format has to write it. `FormatIngredient` is `virtual`, it has a usual form that can be replaced.
3. Shorten `TextExporter`, write `MarkdownExporter` and add it to the array.

Show: `JsonExporter` is not derived from `LineExporter`. It has nothing in common with it, except what it can do. That is why the interface stays.

### 5. Import

1. In `RecipeBook` add the event `RecipeAdded` and raise it in `Add`, after the change.
2. In `CookBookException` add the optional parameter `innerException` and pass it to `Exception`. An error of another library can then be the cause of ours.
3. Write `JsonImporter`. The constructors of the domain check every recipe.
4. Add the command `import`. Before the import, subscribe to the event and print every new recipe.
5. Run `import data/soup.json`, then `import data/broken.json`: the name `Te` is too short.
6. Run `import README.md`, in the IDE with the profile **import README**. The user reads a clear message. The original `JsonException` is in `InnerException`, show it with a breakpoint in `catch`.

Ask: who prints the line `+ Tomato soup`? The domain only announces the change, it knows nothing about the console.

Recipes still disappear when the program ends. We will save them to a database when we get to Entity Framework.

### 6. The same ideas in CookBook

Open [version 2 of CookBook](https://github.com/nesfit/ICS_IW5_CookBook/tree/main/2-clean-services), the starting point for team projects. Find what we have just written:

| In this exercise | In CookBook | What to notice |
|---|---|---|
| `IRecipeExporter` | [`IRepository<TAggregate>`](https://github.com/nesfit/ICS_IW5_CookBook/blob/main/2-clean-services/src/CookBook.Application/ExternalInterfaces/IRepository.cs) | the application says **what** it needs; generic, with constraints |
| `JsonExporter` | [`EfRepository<TAggregate>`](https://github.com/nesfit/ICS_IW5_CookBook/blob/main/2-clean-services/src/CookBook.Infrastructure/Repositories/EfRepository.cs) | another project says **how** |
| `TextExporter : LineExporter` | [`EfRecipeRepository`](https://github.com/nesfit/ICS_IW5_CookBook/blob/main/2-clean-services/src/CookBook.Infrastructure/Repositories/EfRecipeRepository.cs) | a base class with `override`, and an interface |
| `RecipeRecord` | [`RecipeCreateRequest`](https://github.com/nesfit/ICS_IW5_CookBook/blob/main/2-clean-services/src/CookBook.Application/Recipes/Models/RecipeCreateRequest.cs) | data that go between layers are records |
| `CookBookException` | [`Result`](https://github.com/nesfit/ICS_IW5_CookBook/blob/main/2-clean-services/src/CookBook.Domain/Result.cs) | a broken rule is a return value, not an exception |
| `CookBook.Export` | the projects `Application`, `Infrastructure`, `Presentation` | the same direction of dependencies |

Only show the table and open one or two files. The layers, and the way of one request through them, are the topic of lecture 3.

## Homework

- Write `CsvExporter`. Does it suit the base class `LineExporter`, or only the interface?
- `UnknownFormatException` also lists the known formats in the message.
- `import` skips a recipe with a name that is already in the book. Which layer should decide it?
- Add an event `RecipeRemoved` with the method `Remove`.

The tests for the finished state are in [steps/5/tests](steps/5/tests), `apply.cs` adds them to the solution.
