# Exercise 06: a list and a form in MAUI

A demonstration exercise of 50 minutes after lecture 8. The teacher writes the code and comments on it, students watch and can repeat it at home.

We continue where [exercise 5](../Exercise-05-Application/README.md) ended: services can return a filtered list and create a recipe. Now we write two screens above them. The result is a smaller version of the project `CookBook.Presentation.MauiApplication` in [CookBook](https://github.com/nesfit/ICS_IW5_CookBook), folder `2-clean-services`.

**Goal:** students know how to write the two most difficult screens of phase 3, a list with a filter and a form with more items, and what to do when something goes wrong.

| The list | The form |
|---|---|
| ![List of recipes with a filter](images/filter.png) | ![Form of a recipe with two ingredients](images/form.png) |

## The solution

```
CookBook.Domain              the result of exercise 3          finished
CookBook.Application         the result of exercise 5          finished
CookBook.Infrastructure      the result of exercise 4 and 5    finished
CookBook.Presentation        the MAUI application              we write two screens
CookBook.Presentation.Tests  tests of view models              we look at them
```

You need the MAUI workload and Windows or macOS. In Visual Studio set `CookBook.Presentation` as the startup project. In the terminal on Windows:

```sh
dotnet workload install maui-windows
dotnet run --project CookBook.Presentation --framework net11.0-windows10.0.19041.0
```

The tests need no window and run everywhere, on Linux also without the workload:

```sh
dotnet test CookBook.slnx
```

What is prepared, so that we do not spend time on it:

- `MauiProgram` registers services, pages and view models. It creates the database and fills it when it is empty: four ingredients and five recipes, the same as in exercise 5.
- `AppShell` knows the address of the list and of the form. The button **New recipe** already opens the form.
- `UserInput` turns a text from the screen into a value object, or into an error.
- `ServiceRunner` runs every operation with its own `DbContext`. **Copy it into your project.** Why it is needed comes in lecture 9.
- `IngredientService.GetListAsync` is the only new method in the application, the form needs ingredients to choose from.

The code after each step is in the folder [steps](steps). When time runs out, jump to any step. It **overwrites** your changes in the files of the exercise:

```sh
dotnet run steps/apply.cs -- 3      # the code after step 3
dotnet run steps/apply.cs -- 0      # back to the beginning
```

## Plan

| Min | Part | From the lectures |
|---|---|---|
| 4 | The beginning | view model, dependency injection |
| 9 | [1](steps/1) List | `CollectionView`, template, `OnAppearing` |
| 10 | [2](steps/2) Search and filter | binding, `Picker`, exercise 5 |
| 14 | [3](steps/3) Form with more items | `ObservableCollection`, command in a row |
| 9 | [4](steps/4) Errors | `Result`, one place for exceptions |
| 4 | What to do in the project | phase 3 |

When time runs out: apply step 2 instead of writing it. Do not leave out step 3.

Before the exercise build the application once, the first build takes long. Keep the application running and use Hot Reload for changes in XAML.

### The beginning

1. Run the application. There is an empty page and a button that opens the form.
2. Draw both screens on paper: what the user reads, what the user writes, what can be pressed. Every item will be a property or a command of a view model.
3. Show `MauiProgram.AddServices` and `UserInput`.

Ask: the form has a field for minutes. Which type has the property in the view model? `string`, because the user can write "soon" and we have to keep it on the screen.

### 1. List

1. In `RecipeListViewModel` add `ServiceRunner<RecipeService>`, the collection `Recipes`, the number `TotalItemsCount` and the command `LoadAsync`.
2. In `RecipeListPage.xaml.cs` load the data in `OnAppearing`.
3. In `RecipeListPage.xaml` write the `CollectionView`. **First without the template**, and run it: every row shows the record as a text. Then add the template, `EmptyView` with the text "No recipe found.", and a label with the number of recipes.
4. Add the button **Refresh**. It is the same command.
5. Apply step 1 to get the tests and run them.

Ask: why do we load in `OnAppearing` and not in the constructor? A constructor can not wait, and the page appears again after the return from the form.

Show: the list is in the row `*`. In a `VerticalStackLayout` it would not scroll.

### 2. Search and filter

1. Add the properties `SearchText`, `MaximalMinutes`, `MaximalMinutesError` and `SortParameter`, and `SortParameters` with the values for the `Picker`. The names come from the drawing.
2. In `LoadAsync` build a `RecipeFilter`. An empty field means no condition.
3. In XAML add the fields. `SearchCommand`, `ReturnCommand` and the button run the same command `LoadCommand`. The button is now called **Search**.
4. Write "soon" into the duration. The error is next to the field and the list stays as it was.
5. Apply step 2 to get the tests and run them.

Ask: who filters the recipes? Not the view model, it only sends the filter. The database does it, as in exercise 5.

Ask: why not search after every letter? With a database on a server two searches would run at the same time, and the slower one could overwrite the newer result.

### 3. Form with more items

This is the most difficult part. In the project it is a rental with several pieces of equipment.

1. Load the ingredients for the `Picker` in `OnAppearing`.
2. Say aloud that there are **two different things**: the row that the user is filling in (`SelectedIngredient`, `Amount`, `Unit`), and the rows already added (`Entries`).
3. Write `RecipeFormEntry`. It has the id for the service and the name for the user.
4. Write `Add` and `Remove`. The collection tells the screen about the change, there is no `OnPropertyChanged`.
5. In XAML write the row with two pickers and then the list of entries. The button **Remove** is in the template of a row, so its command has to be found in the view model of the page.
6. Write `SaveAsync`: value objects, a request, the service, back.

Nothing is saved to the database before **Save**. When the user goes back, nothing has to be cleaned up.

Ask: what happens when the name is empty? Nothing at all, and the user does not know why. That is the next step.

Apply step 3 to get the tests and show `Save_RecipeWithTwoIngredients_IsInTheList`. It does the whole work of the user without a window.

### 4. Errors

There are three kinds of errors, and each has its place:

| Error | Example | Where the user sees it |
|---|---|---|
| wrong text in a field | the name "a" | next to the field |
| a rule was broken | a recipe without ingredients | above the button **Save** |
| nobody expected it | the database can not be read | the same sentence everywhere |

1. Add `NameError`, `MinutesError` and `EntryError`, and labels under the fields. Check **all fields at once**, not one after another.
2. Show the error of the service in `ErrorMessage`, for now a property of the form. `Add` clears it, otherwise an old error stays on the screen. The rule about ingredients is in the domain, the form does not repeat it.
3. Write `throw new InvalidOperationException("Test");` on the first line of `RecipeService.GetListAsync` and run the application **without the debugger**. The page opens with "No recipe found.", which is not true. Press **Search** and the application ends. (On Windows an exception from the opening of a page is lost, one from a button is not. Both are wrong.)
4. Write `ViewModelBase` with `RunSafelyAsync`: it catches the exception, writes it to `ILogger` from the constructor and sets `ErrorMessage` to "Something went wrong. Please try it again." Move `ErrorMessage` to it, use it in both view models and add the label to the list too. Run it again: there is a message in both cases and the application works. The exception itself is in the window Output, when you run with the debugger.
5. **Delete the `throw`.** Then apply step 4 to get the tests and run them.

Ask: why not `ErrorMessage = exception.Message`? The user does not understand it, and it can contain things that the user should not see.

### What to do in the project

Phase 3 of the [project](../../Project/README.md) needs these two screens and a detail. Start with the list, it is the easiest one. Then the form with more items, and leave the look for the end.

A view model works with services, responses and value objects. **It never touches an entity or the `DbContext`.**

## Homework

Compare your solution with CookBook afterwards.

- Add pages to the list: the buttons **Previous** and **Next**. The service can do it already, see `PagingOptions`. When must a button be disabled? What has to happen with the page number after a new search?
- Refuse the same ingredient twice in the form. In the project, a piece of equipment can be in a rental only once.
- Add a detail of a recipe with the button **Delete**. Ask the user before you delete it.
- Ask the user before leaving a form that is filled in and not saved.
