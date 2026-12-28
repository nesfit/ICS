# Exercises

| Exercise | Topic | In the browser |
|---|---|---|
| [01](Exercise-01-CookBookCli/README.md) | a command line for CookBook, debugging | [open](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-01%2Fdevcontainer.json&quickstart=1) |
| [02](Exercise-02-CookBookExport/README.md) | export and import of recipes | [open](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-02%2Fdevcontainer.json&quickstart=1) |
| [03](Exercise-03-Domain/README.md) | the domain model | [open](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-03%2Fdevcontainer.json&quickstart=1) |
| [04](Exercise-04-Infrastructure/README.md) | the database | [open](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-04%2Fdevcontainer.json&quickstart=1) |
| [05](Exercise-05-Application/README.md) | queries and the application layer | [open](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-05%2Fdevcontainer.json&quickstart=1) |
| [06](Exercise-06-Maui/README.md) | a list and a form in MAUI | [open](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-06%2Fdevcontainer.json&quickstart=1), without the window |
| [07](Exercise-07-WholeFeature/README.md) | one feature through all layers | [open](https://codespaces.new/nesfit/ICS?devcontainer_path=.devcontainer%2Fexercise-07%2Fdevcontainer.json&quickstart=1), without the window |

## GitHub Codespaces

A codespace is VS Code in the browser with .NET 11, tests and the debugger. You need only an account on GitHub. Choose **open** in the table: every exercise has its own environment, so only its solution is loaded. The first start takes a few minutes, wait until the status bar shows `Solution: CookBook.slnx`.

**Run tests.** Open the view **Testing** (the flask on the left) and press ▶ next to a test, a class or the whole project. In the terminal: `dotnet test CookBook.slnx`.

**Debug a test.** Click to the left of a line number to put a breakpoint there, in the test or in the tested code. In the view **Testing** choose **Debug Test** (▶ with a bug).

**Debug an application** (exercises 1 and 2). Open the view **Run and Debug**, choose a profile, for example *show 1*, and press F5. F10 goes over a line, F11 into a method.

After `dotnet run steps/apply.cs -- 3` the new tests appear when the solution is built: press the button **Refresh Tests**.

**Watch your hours.** Every account has a [free quota for each month](https://docs.github.com/en/billing/concepts/product-billing/github-codespaces), about 60 hours with two processors. Stop the codespace when you finish: *Codespaces: Stop Current Codespace* in the command palette. Without a payment card nothing is charged, the codespace only stops working until the next month.

The window of a MAUI application can not be opened there. For exercises 6 and 7 and for the project you need Windows, or a Mac.
