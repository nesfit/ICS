# Exercises

| Exercise | Topic | In the browser |
|---|---|---|
| [01](Exercise-01-CookBookCli/README.md) | a command line for CookBook, debugging | yes |
| [02](Exercise-02-CookBookExport/README.md) | export and import of recipes | yes |
| [03](Exercise-03-Domain/README.md) | the domain model | yes |
| [04](Exercise-04-Infrastructure/README.md) | the database | yes |
| [05](Exercise-05-Application/README.md) | queries and the application layer | yes |
| [06](Exercise-06-Maui/README.md) | a list and a form in MAUI | only the code and the tests |
| [07](Exercise-07-WholeFeature/README.md) | one feature through all layers | only the code and the tests |

## GitHub Codespaces

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/nesfit/ICS?quickstart=1)

A codespace is VS Code in the browser with .NET 11 and the debugger. You need only an account on GitHub. The first start takes a few minutes.

1. Open the folder of an exercise in the terminal, for example:

   ```sh
   code -r src/Exercise-05-Application
   ```

2. Work as the README of the exercise says: `dotnet test CookBook.slnx`, `dotnet run steps/apply.cs -- 3`...
3. To debug, put a breakpoint next to a line. Then open the view **Testing** and choose **Debug Test**, or press F5 in an application.

**Watch your hours.** Every account has a [free quota for each month](https://docs.github.com/en/billing/concepts/product-billing/github-codespaces), about 60 hours with two processors. Stop the codespace when you finish: *Codespaces: Stop Current Codespace* in the command palette. Without a payment card nothing is charged, the codespace only stops working until the next month.

The window of a MAUI application can not be opened there. For exercises 6 and 7 and for the project you need Windows, or a Mac.
