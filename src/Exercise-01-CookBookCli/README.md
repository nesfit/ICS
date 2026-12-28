# Exercise 01: a command line for CookBook

A demonstration exercise of 50 minutes after lecture 1. The teacher writes the code and comments on it, students watch and can repeat it at home.

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-01%2Fdevcontainer.json&quickstart=1) runs this exercise with its tests and the debugger in the browser, without installing anything, see [how to start](../README.md).

The domain of CookBook (recipes and ingredients) is finished. We write only `src/CookBook.ConsoleApp/Program.cs` with three commands:

```sh
dotnet run --project src/CookBook.ConsoleApp -- list
dotnet run --project src/CookBook.ConsoleApp -- find lemon
dotnet run --project src/CookBook.ConsoleApp -- show 1
```

The code after each step is in the folder [steps](steps). How the domain works inside is the topic of lecture 2.

## Prepare your computer

```pwsh
winget install Git.Git
winget install Microsoft.DotNet.SDK.11
```

- **Visual Studio 2026** (Community is enough) with the workloads *.NET desktop development* and *.NET Multi-platform App UI*, optionally with ReSharper. Without the second one, the MAUI application of the project will not run.
- or **Rider**

JetBrains tools are [free for students](https://www.jetbrains.com/community/education/#students). Benefits of Microsoft are at [Azure for Students](https://azure.microsoft.com/free/students/).

## Plan

| Min | Part |
|---|---|
| 5 | The solution in Visual Studio |
| 16 | The commands `list`, `find` and `show` |
| 11 | Debugging |
| 16 | The start of the team project in Azure DevOps |
| 2 | Summary |

When time runs out: leave out `find`, only mention the exception in `show 3`, or copy a step from `steps` instead of writing it. Do not leave out the project.

### 1. The solution in Visual Studio

- Solution Explorer: two projects and the tests, the reference from the application to the domain
- Build, Error List, Output
- Test Explorer: run the tests of the domain
- Run the application. It prints the number of arguments.

### 2. The commands

| Step | What we write | From the lecture |
|---|---|---|
| [1](steps/1.cs) | choice of the command | `args`, `?:`, `switch` |
| [2](steps/2.cs) | `list` | `using`, a method, `for`, `$""` |
| [3](steps/3.cs) | `find <text>` | a method called again with other data |
| [4](steps/4-bug.cs) | `show <number>` | `string?`, `out`, `foreach` |

Two things are used before they are explained:

- `recipe.Name` reads a value of an object, similar to a member of a struct in C.
- `IReadOnlyList<Recipe>` is a list of recipes for reading. What `<…>` means comes in lecture 2.

### 3. Debugging

**Step 4 contains a bug on purpose.** Do not tell the students in advance.

1. `show 1` prints Lemonade, but number 1 in the list is Boiled eggs. There is no error, only a wrong result.
2. Put a breakpoint at `Recipe recipe = …`, choose the profile **show 1** and press F5.
3. Locals: `number` is 1. Watch: `recipes[0].Name` and `recipes[1].Name`. Items are numbered from zero.
4. The profile **show 3** ends with `ArgumentOutOfRangeException`. Read the message, find our line in the Call Stack.
5. Fix it ([step 5](steps/5-fixed.cs)) and check `show 1`, `show 3`, `show 0` and `show 99`.

Show also: F10 step over, F11 step into, Shift+F11 step out, a conditional breakpoint, the Immediate Window.

### 4. The start of the team project

Prepare an organisation under a VUT login with an empty project in advance, and screenshots in case the login does not work.

1. Create an organisation **under the VUT login** and a project in [Azure DevOps](https://dev.azure.com/).
2. Go through Boards, Repos and Pipelines. Add a member of the team.
3. Create a task *Initial commit*.
4. Clone the empty repository and create the solution:

   ```sh
   dotnet new gitignore          # then add the line *.db* to it: a database does not belong to Git
   dotnet new sln -n TeamProject
   dotnet new console -o src/TeamProject.ConsoleApp
   dotnet sln add src/TeamProject.ConsoleApp
   dotnet build
   git add -A
   git commit -m "chore: create solution"
   git push
   ```

5. Explain the message of the commit. **[Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/)**: the first word says what kind of change it is.

   ```text
   feat(recipes): add filtering by type
   fix: do not save a recipe without a name
   feat!: remove the old format of recipes
   ```

   `feat` is a new feature, `fix` a corrected bug, `!` a change that breaks something for others. Also `docs`, `test`, `refactor`, `build`, `ci`, `chore`.

6. Finish the task.

The exact requirements are in the [assignment of the project](../../Project/README.md).

## Homework

- Every team has its organisation and repository. Another member clones it, builds it and stops at a breakpoint.
- `list` also prints the number of recipes.
- The command `type Drink` prints recipes of one type. Hint: `Enum.TryParse`.
- `find lemon` numbers its result from 1, but `show 1` shows another recipe. How would you solve it?

Why is there no command `add`? Recipes are only in memory, so the new one would be lost when the program ends. A menu solves it in [version 1 of CookBook](https://github.com/nesfit/ICS_IW5_CookBook/tree/main/1-simple), a database in version 2.

## Shortcuts

| Visual Studio | |
|---|---|
| F12 | go to definition |
| Ctrl+, | search in files, types and members |
| Ctrl+Shift+F | find in files |
| Ctrl+Space | code completion |
| Ctrl+K, Ctrl+D | format the document |
| Ctrl+R, Ctrl+M | extract a method |
| Ctrl+Shift+B | build |

| Debugging | |
|---|---|
| F9 | breakpoint |
| F5 / Shift+F5 | start or continue / stop |
| F10 / F11 / Shift+F11 | step over / into / out |

| ReSharper | |
|---|---|
| Alt+Enter | offers what can be done here |
| Ctrl+Shift+R | refactor this |
| Ctrl+Alt+Shift+Up/Down | move a member |
