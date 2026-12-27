---
theme: ../_theme
title: MAUI – lifetimes, look and own controls
footer: ICS – Lecture 9 – MAUI, lifetimes, look and own controls
layout: cover
---

# MAUI

## Lifetimes, look and own controls

Jan Pluskal

<!--
110 minutes. Break after lifetimes.

When time runs out, skip static and dynamic resources, students can read them. Do not skip the DbContext in a window: nearly every project makes this mistake and nobody sees it.
-->

---

# Lecture Outline

1. How long an object lives
2. Look: styles, a light and a dark theme
3. Own controls
4. Translations
5. Phase 3 of the project

<!--
In lecture 8 we put controls on pages and moved between them. We said: pages transient, navigation singleton, reasons next time. Today is next time.

The first part is about correct data, the rest about an application that is pleasant to use and easy to change.
-->

---

# Our example for today

<div class="grid grid-cols-3 gap-4">
<img src="./assets/img/list-light.webp" alt="List of recipes in the light theme" />
<img src="./assets/img/form-error.webp" alt="Form of a recipe with an error below the name" />
<img src="./assets/img/form-dark-czech.webp" alt="The same form in the dark theme and in Czech" />
</div>

Recipes in a **real database**, two themes, two languages, and a field of the form as an own control.

The domain and the database are from exercise 5. The complete application is in the folder of this lecture.

<!--
Real pictures from Windows again.

Last week the data were only in memory. Today there is a DbContext under the screens, and that is where the trouble begins.
-->

---
layout: section
---

# How Long an Object Lives

---
class: large-code
---

# Three lifetimes

You know them from lecture 4:

<<< ./assets/samples/Tests/LifetimeTests.cs#register {all|1|2|3}

<div class="callout">
<v-switch at="1">
<template #0>You register a class and say <b>how long its object lives</b>.</template>
<template #1><b>Singleton</b>: one object, from the start to the end of the application.</template>
<template #2><b>Scoped</b>: one object in one scope.</template>
<template #3><b>Transient</b>: a new object every time somebody asks.</template>
</v-switch>
</div>

<!--
A short reminder. The container creates objects, and it also decides whether to create a new one or to give the one it already has.

[click] Everybody shares it.

[click] The middle one is the hardest, because you have to know what a scope is. That is the next slide.

[click] Nobody shares it.
-->

---
class: large-code
---

# What is a scope

```csharp {all|1|3-4|5-6}
using (var scope = provider.CreateScope())
{
    var recipes = scope.ServiceProvider.GetRequiredService<RecipeService>();
    var ingredients = scope.ServiceProvider.GetRequiredService<IngredientService>();
    // both services have the same DbContext
}
```

A **box for objects that belong to one piece of work**. When the box is closed, everything in it is disposed.

<div v-click="4" class="callout">

Somebody has to open and close the box. **Who does it?**

</div>

<!--
Scope is nothing magical, it is an object with its own list of created services.

[click] Open it.

[click] Both services need a DbContext. It is scoped, so both of them get the same one, and their changes are saved together.

[click] Close it. The DbContext is disposed, the connection returns to the pool.

[click] The keyword scoped alone does nothing. It depends on who creates scopes.
-->

---

# Who creates a scope?

| | Scope | How long the `DbContext` lives |
|---|---|---|
| **Web server** | one for each request | milliseconds |
| **Test** | the one you create | one test |
| **MAUI** | **one for the window** | <span v-click>**as long as the application runs**</span> |

<div v-click class="callout warning">

A `DbContext` should live only for **one operation** (lecture 5). In MAUI you have to take care of it.

</div>

<!--
Most tutorials about Entity Framework are written for the web, where AddScoped just works.

[click] An application has one window, and the window is open until the user closes it. It may be all day.

[click] In lecture 5 we promised to come back to it. What happens when we do nothing?
-->

---

# One window, one DbContext

<img src="./assets/img/scope-window.svg" alt="Three screens use their services, and all services share one DbContext, because there is one scope for the whole window" class="max-h-90">

<!--
From the top: three screens, each of them has its service. The services are scoped, the scope is one, so all of them have the same DbContext.

You registered everything correctly. Nobody warns you.
-->

---

# A change that was refused

<<< ./assets/samples/App/Application/RecipeService.cs#update {all|3|7|10-12|15}

The user renames a recipe and removes all its ingredients. **What is in the database?**

<div v-click="5">

**The old name.** The method ended before `SaveChangesAsync`.

</div>

<!--
A service as in exercise 5. A recipe needs at least one ingredient, the domain watches it.

[click] Load the recipe.

[click] Rename it. The object in memory has a new name.

[click] The last ingredient can not be removed. We return an error and the user sees it.

[click] We never got here.

[click] So everything is fine. The user reads the error, goes back and does something else.
-->

---

# And then the user adds an ingredient

<<< ./assets/samples/Tests/ScopeTests.cs#shared {4-7|9|10|12|13}

<div v-click="1" v-if="$clicks < 4" class="callout">

What is the name of the recipe at the end: **Lemonade**, or **Orangeade**?

</div>

<div v-click="4" class="callout warning">

**Orangeade**, and two of its three ingredients are gone. The refused change was saved by an operation that has nothing to do with recipes.

</div>

<!--
This is a real test from the sample. One scope, as in a window.

[click] The refused update. Let them vote now.

[click] A completely different service creates pepper.

[click] The update really failed, the user has seen the error.

[click] And still the new name is in the database, and the ingredients that the user wanted to remove are deleted. CookBook had exactly this mistake until this December, and nobody noticed.
-->

---

# Why did it happen

| Step | What the `DbContext` remembers | Database |
|---|---|---|
| load the recipe | Lemonade | Lemonade |
| `UpdateName` | **Orangeade, changed** | Lemonade |
| the domain refuses | **Orangeade, changed** | Lemonade |
| add pepper | **Orangeade, changed**; Pepper, new | Lemonade |
| `SaveChangesAsync` | everything is saved | **Orangeade**, Pepper |

`SaveChangesAsync` saves **all** changes the context knows about, not only yours.

<!--
You know change tracking from lecture 5. The context compares what it has loaded with what it has now.

Returning an error does not return the object back. The context does not know that somebody has refused the change.

In the short life of a web request it does not matter, the context is thrown away together with the change.
-->

---

# What else a long life causes

- **Old data.** `GetByIdAsync` returns the object it already knows, even when another application has changed it.
- **Slower and slower.** It remembers everything it has ever loaded.
- **Two screens at once** end with an exception:

```text
InvalidOperationException: A second operation was started on this context instance
before a previous operation completed.
```

<div v-click class="callout warning">

A list that selects responses is always fresh. **The object loaded for a change is not:** the user edits data that somebody else has already changed.

</div>

<!--
All three have the same cause.

The exception is the better case, at least you know about it. It appears only sometimes, usually at the defence.

[click] We really test it with two running applications.
-->

---

# The solution: one operation, one scope

<img src="./assets/img/scope-operation.svg" alt="Every operation of a screen has its own scope with its own service and its own DbContext" class="max-h-90">

<!--
The same three screens. Each click that does something opens its own box and closes it.

Screens may live as long as they want. The DbContext lives only for a moment.
-->

---

# A runner of services

<<< ./assets/samples/App/Services/ServiceRunner.cs#runner {all|1|4|6|7|8}

<div class="callout">
<v-switch at="1">
<template #0>Ten lines, one for all services.</template>
<template #1><code>IServiceScopeFactory</code> creates scopes. The container gives it to you, you do not register it.</template>
<template #2>What to do with the service comes as a <b>function</b>.</template>
<template #3><b>Open the box.</b> <code>await using</code> closes it at the end, also after an exception.</template>
<template #4>A new service with a new <code>DbContext</code>.</template>
<template #5>Run the operation. <code>await</code> is important: without it the box is closed too early.</template>
</v-switch>
</div>

<!--
This class is also in CookBook, you may copy it to your project.

[click] The factory is a singleton, so our class can be a singleton too.

[click] A lambda from lecture 2.

[click] Dispose at the end of the method, you know it from lecture 2.

[click] From this scope, not from the window.

[click] When you return the task without await, the DbContext is disposed before the query finishes.
-->

---

# The view model hardly changes

<<< ./assets/samples/App/Recipes/RecipeFormViewModel.cs#save {all|4-7|9-10|11|12-13}

`recipes` is a `ServiceRunner<RecipeService>` from the constructor.

<!--
Only the type in the constructor and one line are different.

[click] First what the form can check itself. The view model may create a value object for the request. Translator gives a text in the language of the user, later today.

[click] Instead of service.UpdateAsync we say: run UpdateAsync on a new service. The view model still knows nothing about scopes and databases.

[click] The result travels as before.

[click] And the way back.
-->

---

# The same story again

<<< ./assets/samples/Tests/ScopeTests.cs#own {all|4-5|8|9|12}

**Lemonade.** The refused change disappeared together with its `DbContext`.

<!--
The same steps, only the services are called through the runner.

[click] Runners come from the container directly, no scope of a window is needed.

[click] Refused.

[click] Pepper gets a new context, which has never heard about the recipe.

[click] The old name. Write such a test in your project too, it takes five minutes.
-->

---

# What we register

<<< ./assets/samples/App/MauiProgram.cs#scoped {all|1|2-4}

<<< ./assets/samples/App/MauiProgram.cs#singleton {all|all|all|1-2|3|4}{at:1}

`typeof(ServiceRunner<>)` registers the class for **every** service at once.

<!--
The complete registration of the sample, except for pages and view models. Those are transient.

[click] The database is scoped by default.

[click] Everything that needs the database is scoped as well.

[click] One Shell and one navigation, as last week.

[click] The chosen user, in a moment.

[click] The runner. Empty angle brackets mean: for any type.
-->

---
class: large-code
---

# Where is the mistake?

```csharp
services.AddScoped<RecipeService>();          // needs a DbContext
services.AddSingleton<StatisticsService>();   // needs a RecipeService
```

<div v-click class="callout warning">

The singleton lives forever, so **its `RecipeService` and `DbContext` live forever too**. We are back at the beginning.

</div>

<div v-click>

**An object may only need things that live at least as long as it does.**

| Who | may need |
|---|---|
| singleton | singleton |
| scoped | scoped, singleton |
| transient | what its place allows |

</div>

<!--
Let them look for it. Both lines are fine on their own.

[click] It has a name, captive dependency: the longer living object holds the shorter living one.

[click] The rule. When a singleton needs the database, give it a runner.
-->

---

# Let the container check it

MAUI does not check anything. **Turn it on:**

<<< ./assets/samples/App/MauiProgram.cs#validate {all|1,4|2|3}

<div v-click="4">

```text
Cannot consume scoped service 'RecipeService' from singleton 'StatisticsService'.
```

It also finds a **forgotten registration** of a view model, at the start and not after a click.

</div>

<!--
ASP.NET Core does this by default during development. MAUI does not, we have tried it.

[click] Only in Debug, it makes the start a bit slower.

[click] We replace the container by the same one with other options.

[click] ValidateScopes finds our mistake from the last slide. ValidateOnBuild tries whether everything can be created.

[click] Remember the exception from lecture 8, which came only when somebody opened the detail. This is the cheapest help of the whole lecture.
-->

---

# Which lifetime to choose

| What | Lifetime | Why |
|---|---|---|
| page, view model | **transient** | a new form is empty |
| service, repository, `DbContext` | **scoped** | one operation |
| Shell, navigation, messenger | **singleton** | there is one |
| the chosen user | **singleton** | all screens need the same one |

**You are not sure?** Start with transient. A shared state has to have a reason.

<!--
You can copy this table to your project.

A page of the main menu is created only once anyway, Shell remembers it. That is why the list is loaded in OnAppearing. In lecture 7 it was loaded only after a message, that saves queries. Loading every time is simpler and never shows old data, take it when you are not sure.
-->

---
class: large-code
---

# Who is the chosen user

<<< ./assets/samples/App/Services/CurrentUser.cs#user {all|1|3-4|6-7}

- Registered as a **singleton**. The screen with users writes into it, others read it.
- Only the **id and what is shown**. Never the entity `User` from a `DbContext`.

<!--
Your project needs exactly this: choose a user, and then see their rentals.

[click] An ObservableObject, so a page can show the name in its title.

[click] The id goes to services as a parameter. Services do not know about this class, they are in another layer.

[click] The name is only for the screen.

When you stored the entity, you would hold an object from a context that no longer exists.
-->

---
class: dense
---

# The database at the start

<<< ./assets/samples/App/MauiProgram.cs#migrate {all|1|3|4|5|6}

At the start there is no window and no scope. **Create one.**

- The file of the database belongs to `FileSystem.AppDataDirectory`. The folder of the program may be read-only.
- Add the first data **only to an empty table**, `Any()`, otherwise they come again at every start.

<div class="callout warning">

`EnsureDeleted` is only for the sample. In your project it would **delete the data of the user** at every start.

</div>

<!--
The last place where you need a scope.

[click] Between Build and the return of the application.

[click] From the scope, not from app.Services. With the check from the previous slides it would be an exception.

[click] Only the sample does it, so that it starts with the same data. Do not copy this line, you would delete the data of the user.

[click] Migrations from lecture 5.

[click] Data for the first start. In your project it is the categories.

On the slide is no path, the sample uses a temporary file. In your project write Path.Combine with AppDataDirectory and the name of the file. A name alone would create the file wherever the program was started.
-->

---
layout: section
---

# Look

---

# The same thing again and again

```xml
<Button Text="Save"   CornerRadius="6" Padding="16,8" BackgroundColor="#1F6FB2" TextColor="White" />
<Button Text="Add"    CornerRadius="6" Padding="16,8" BackgroundColor="#1F6FB2" TextColor="White" />
<Button Text="Rent"   CornerRadius="6" Padding="16,6" BackgroundColor="#1F6FB2" TextColor="White" />
<Button Text="Return" CornerRadius="6" Padding="16,8" BackgroundColor="#1F6FB1" TextColor="White" />
```

**Find two mistakes.**

<div v-click class="callout">

`16,6` in the third one, `#1F6FB1` in the fourth one. In code you would write a method. **In XAML you write a style.**

</div>

<!--
Give them half a minute.

[click] Nobody sees such a difference in the code, but everybody feels it on the screen. And when the colour changes, you have to find all of them.
-->

---

# Style: values for more controls

<<< ./assets/samples/App/Resources/Styles/Styles.xaml#buttons xml {all|1-5|2|7-10|12-14}

<div class="callout">
<v-switch at="1">
<template #0>A style is a list of properties and their values.</template>
<template #1><b>Without a key</b>: for every button in the application.</template>
<template #2><code>Setter</code>: which property and which value.</template>
<template #3><b>With a key</b>: only for a button that asks for it.</template>
<template #4><code>BasedOn</code>: take the other style and change something.</template>
</v-switch>
</div>

<!--
Three styles of the sample.

[click] It is called an implicit style.

[click] The same names and values as in the attributes.

[click] An explicit one. The buttons still get the rounded corners from the style without a key. If you know WPF: there it does not work this way.

[click] Red instead of blue, the white text stays.
-->

---
class: large-code
---

# Using a style

```xml {all|1|2|3}
<Button Text="Back" />
<Button Text="Save" Style="{StaticResource PrimaryButton}" />
<Button Text="Save" Style="{StaticResource PrimaryButton}" CornerRadius="0" />
```

<div class="callout">
<v-switch at="1">
<template #0>What do the three buttons look like?</template>
<template #1>Rounded, in the colours of the system. The style without a key.</template>
<template #2>Rounded and blue.</template>
<template #3><b>Square</b> and blue.</template>
<template #4><b>The closer one wins:</b> value on the control → style with a key → style without a key → default.</template>
</v-switch>
</div>

<!--
Ask before each click.

[click] It needs nothing.

[click] StaticResource finds the style by its key.

[click] A value on the control always wins.

[click] When a style does not work, first look whether somebody has written the value on the control.
-->

---
class: large-code
---

# Why do pages have no padding?

```xml
<Style TargetType="ContentPage">
    <Setter Property="Padding" Value="20" />
</Style>
```

<div v-click class="callout warning">

Your page is not a `ContentPage`, it is a `RecipeListPage`. A style without a key works **only for exactly this type**.

</div>

<div v-click>

```xml
<Style TargetType="ContentPage" ApplyToDerivedTypes="True">
```

</div>

<!--
A mistake that everybody makes once.

[click] Labels and buttons are used directly, so there you do not meet it. Pages are always your own classes.

[click] The attribute adds derived types.
-->

---

# Where styles live

<<< ./assets/samples/App/App.xaml#resources xml {all|1|4|5}

- `StaticResource` looks **from the control up**: layout, page, and `App.xaml` at the end.
- A style for one page belongs to the page: `<ContentPage.Resources>`.

<div v-click="4" class="callout warning">

**A typo in the key passes the build.** `XamlParseException: StaticResource not found for key PrimaryButon`, when the page is opened.

</div>

<!--
Resources is a dictionary: a key and a value. A value may be a style, a colour, a converter from lecture 7.

[click] For the whole application. That is why App creates the Shell only after InitializeComponent, you know it from lecture 8.

[click] Colours in one file.

[click] Styles in another one. They use the colours, so they have to be second.

[click] That is why the sample has a test that creates every page. It takes one second and finds all typos.
-->

---

# A dark theme for free

<div class="grid grid-cols-2 gap-6">
<img src="./assets/img/settings-light.webp" alt="Settings in the light theme" />
<img src="./assets/img/settings-dark.webp" alt="Settings in the dark theme" />
</div>

The user chooses a theme in Windows, and MAUI draws controls in it. **Texts, entries and switches change on their own.**

It works until you **write a colour somewhere**.

<!--
Without a single line of ours, controls would be light or dark according to the system.

A great part of people use the dark one. Including the person who opens your project at the defence.
-->

---

# Where did the text go?

<<< ./assets/samples/App/Traps/ResourcesPage.xaml#hard xml

<div class="grid grid-cols-2 gap-6">
<img src="./assets/img/hard-light.webp" alt="Dark text on a light background" />
<img v-click src="./assets/img/hard-dark.webp" alt="The background stayed light and the text is not visible" />
</div>

<div v-after class="callout warning">

The background is yours and stays light. The text is from the system and **is white now**.

</div>

<!--
In the light theme everything is fine. What happens in the dark one?

[click] White on white. CookBook had this mistake in the description of an ingredient, we found it on a picture in December.

The rule: set both colours, or none.
-->

---

# Colours for both themes

<<< ./assets/samples/App/Resources/Styles/Colors.xaml#colors xml {all|1-2|3-4|7}

<<< ./assets/samples/App/Resources/Styles/Styles.xaml#page xml {all|all|all|all|2-3}{at:1}

- Name a colour by its **purpose**, `CardDark`, not `Gray900`.
- `AppThemeBinding` has a value for each theme and **follows the change**.

<!--
All colours are in one file, and only styles use them.

[click] A pair for the background of a page.

[click] A pair for a card.

[click] One colour may be enough for both, try it.

[click] The style chooses. Pages then contain no colours at all, only names of styles.
-->

---

# Static or dynamic?

<<< ./assets/samples/App/Traps/ResourcesPage.xaml#resources xml

<<< ./assets/samples/App/Traps/ResourcesPage.xaml.cs#change

<div class="grid grid-cols-2 gap-6">
<img src="./assets/img/resource-before.webp" alt="Both labels are yellow" />
<img v-click src="./assets/img/resource-after.webp" alt="The label with StaticResource is yellow, the one with DynamicResource is green" />
</div>

<div v-after class="callout">

`StaticResource` takes the value **once**, when the page is created. `DynamicResource` **watches the key**.

</div>

<!--
Both labels take the same key. Then the code puts another colour under it. Vote: which label changes?

[click] Only the second one.
-->

---

# Which one to use

| | When the value changes | Use it for |
|---|---|---|
| `StaticResource` | nothing happens | **nearly everything**: styles, converters, colours |
| `AppThemeBinding` | follows the theme | colours of a light and a dark theme |
| `DynamicResource` | follows the key | when you replace the values yourself |

CookBook replaces **the whole dictionary** with colours: `ColorsLight` by `ColorsDark`. That is why it needs `DynamicResource`. For two themes `AppThemeBinding` is shorter.

<!--
Dynamic is not better, it costs memory and time, because it watches.

The way of CookBook pays off when you have more than two themes, for example one with high contrast.
-->

---
layout: section
---

# Own Controls

---

# Three controls again and again

```xml
<Label Text="Name" />
<Entry Text="{Binding Name}" />
<Label Text="{Binding NameError}" Style="{StaticResource ErrorText}"
       IsVisible="{Binding NameError, Converter={StaticResource IsNotEmpty}}" />

<Label Text="Inventory number" />
<Entry Text="{Binding Number}" />
<Label Text="{Binding NumberError}" Style="{StaticResource ErrorText}"
       IsVisible="{Binding NumberError, Converter={StaticResource IsNotEmpty}}" />
```

A style does not help, it has only **values**. Here **the same group of controls** repeats.

<!--
Every field of a form is a title, an entry and an error. Your project has two forms, and each of them several fields.

In C# you would write a class. In XAML it is a class too.
-->

---

# What we want

<div class="grid grid-cols-[1fr_360px] gap-4 items-start">
<div>

<<< ./assets/samples/App/Recipes/RecipeFormPage.xaml#field xml {all|2|3|4}

</div>
<img src="./assets/img/field.webp" alt="The title Name, an entry with a short text and a red error below it" />
</div>

A control of our own, with **three properties**:

| Property | Direction |
|---|---|
| `Title` | page → control |
| `Text` | **both ways**, the user writes |
| `Error` | page → control |

<!--
Start from how it should be used. The page reads like a list of fields.

[click] A text or a translation.

[click] A binding, as in Entry.

[click] When there is no error, nothing is shown.
-->

---

# The inside: a small page

<<< ./assets/samples/App/Controls/FormField.xaml#view xml {all|1,4|5-6|7-8|9-10}

<div class="callout">
<v-switch at="1">
<template #0>XAML and a class next to it, as a page.</template>
<template #1><code>ContentView</code> instead of <code>ContentPage</code>. It has a name, <code>Root</code>.</template>
<template #2><b>Inside, the context is the control itself.</b> Remember this line.</template>
<template #3>Bindings to properties of the control, not of a view model.</template>
<template #4>The error is hidden at first.</template>
</v-switch>
</div>

<!--
Both Visual Studio and Rider have a template for it.

[click] The name is needed on the next line.

[click] Two contexts meet here: outside it is the view model of the page, inside it is the control. We return to it in a few slides.

[click] The control does not know who uses it, and that is why it can be used anywhere.

[click] Who shows it? In three slides.
-->

---
class: large-code
---

# A property that can be bound

<<< ./assets/samples/App/Controls/FormField.xaml.cs#title {all|1-2|4|6-7}

<div class="callout">
<v-switch at="1">
<template #0>A <code>BindableProperty</code> and an ordinary property above it.</template>
<template #1><b>Registration</b>: name, type, who owns it, default value.</template>
<template #2>The ordinary property, for C# and for XAML.</template>
<template #3>The value is stored in the control, <b>not in a field</b>.</template>
</v-switch>
</div>

<!--
The shape is always the same, use a snippet of the editor.

[click] A static field, one for all controls. The name has to be the name of the property plus the word Property.

[click] Nothing special.

[click] GetValue and SetValue. The value may come from a binding, from a style, or from the default one, and MAUI has to know from where.
-->

---
class: large-code
---

# Is this not enough?

```csharp
public string Title { get; set; } = "";
```

```xml
<controls:FormField Title="Name" />
<controls:FormField Title="{Binding Name}" />
```

<div v-click class="callout warning">

The first line works. The second one is an **error of the build**:

`No accessible property, BindableProperty, or event found for "Title"`

</div>

**A binding, a style and `DynamicResource` need a `BindableProperty`.**

<!--
Which of the two lines works?

[click] A text can be assigned to any property. A binding is not a text, it needs a place that can announce a change.

The message is a bit confusing, because the property is there. Now you know what it means.
-->

---
class: large-code
---

# The user writes, nothing is saved

<<< ./assets/samples/App/Controls/FormField.xaml.cs#text {1-2|3}

<div v-if="$clicks < 1" class="callout">

Without the third line the entry shows the name. The user changes it and saves. **What is saved?**

</div>

<div v-click="1" class="callout warning">

**The old name.** The default direction is `OneWay`: from the view model to the control. No error and no warning.

</div>

<!--
Imagine that the third line is missing. The form opens, the name is there, everything looks correct.

[click] The way back is missing. Entry.Text has TwoWay set by its authors, and for our control we are the authors.

It can also be written into every binding as Mode=TwoWay, but somebody will forget it.
-->

---
class: large-code
---

# When a value changes, do something

<<< ./assets/samples/App/Controls/FormField.xaml.cs#error {all|3|11|7-8}

<div v-click="3" class="callout warning">

Do not put it into `set`. **A binding does not call it**, it writes the value directly.

</div>

<!--
The label with the error should be visible only when there is an error.

[click] MAUI calls this method after every change. It is static, so it gets the control as a parameter.

[click] An ordinary method.

[click] This is the most natural place, and it is wrong. From C# it would work, from XAML it would not.
-->

---
class: large-code
---

# Why is the field empty?

<<< ./assets/samples/App/Traps/BrokenField.cs#context {all|5}

```xml
<traps:BrokenField Text="{Binding Name}" />
```

<div v-click="2" class="callout warning">

`BindingContext = this` changes the context **of the whole control**, also for the binding from the page. It looks for `Name` in `BrokenField`, and not in the view model.

</div>

<!--
You find this constructor in many tutorials. What is wrong with it?

[click] This line. It looks innocent and the inside of the control works.

[click] The binding on the page belongs to the control too. Our FormField sets the context one level lower, for the layout inside, so the control itself keeps the one from the page.
-->

---

# Two contexts

| Where the binding is written | Where it looks |
|---|---|
| on the page: `Text="{Binding Name}"` | **view model** of the page |
| inside the control: `Text="{Binding Text}"` | **the control**, thanks to `x:Reference Root` |

The way of one letter:

`Entry` → `FormField.Text` → `RecipeFormViewModel.Name`

<div v-click class="callout">

**A control never knows the view model.** What it needs comes through its properties.

</div>

<!--
Follow the way in both directions: the view model has loaded a name, the control has got it, the entry shows it.

[click] When you write the name of a view model into a control, you have made a piece of one page, not a control.
-->

---

# And a test

<<< ./assets/samples/Tests/PageTests.cs#field {all|4-6|8|9|11|12}

<!--
Still without a window. The test uses the whole form with our control inside.

[click] The name from the database is in the control.

[click] The user writes one letter.

[click] And clicks on Save.

[click] The letter has reached the view model, so the direction back works.

[click] The error has reached the control. Both mistakes from the previous slides would be found here.
-->

---

# When is it worth it

| You have | Do |
|---|---|
| the same **values** on more places | a style |
| the same **group of controls** on more places | an own control |
| the same **row of a list** on more places | a `DataTemplate` in resources, or an own control |
| a page with 300 lines | split it into own controls |
| a calendar, a chart, a rating | look for a finished one first |

**Two uses are not a reason yet, three are.**

<!--
Do not start the project with controls. Write the first form plainly, and when you write the third field, take the control out.

For this project a field of a form and a filter are good candidates. CookBook has a control for paging, searching and sorting.
-->

---
layout: section
---

# Translations

---

# Texts in one place

| Key | `Texts.resx` | `Texts.cs.resx` |
|---|---|---|
| `Save` | Save | Uložit |
| `Settings` | Settings | Nastavení |
| `NameTooShort` | The name needs at least 3 characters. | Název musí mít alespoň 3 znaky. |

```xml
<Button Text="{x:Static texts:Texts.Save}" />
```

- The class `Texts` is **generated** from the file, a typo in a key is an error of the build.
- The language is chosen by the system. What is not translated is taken from `Texts.resx`.

<!--
It is a table: a key and a text, one file for each language. Visual Studio and Rider have an editor for it.

x:Static reads a static property. It is read once, when the page is created.

In the project one language is enough, translations are not required. But even with one language it helps to have the texts together.
-->

---

# Errors in the language of the user

The domain returns a **code** and a text for programmers:

```csharp
new Error("Recipes.MinimumNumberOfIngredientsRequired",
          "Recipe must contain at least 1 ingredient.")
```

The user interface finds a translation **by the code**:

<<< ./assets/samples/App/Recipes/RecipeFormViewModel.cs#translate {all|3|4}

<img src="./assets/img/refused.webp" alt="The form says that a recipe needs at least one ingredient" class="max-h-20" />

<!--
Why does an error have a code? In lecture 3 we said that it is for the computer. Here is the use.

[click] The code is a key into the table of texts. Translator only reads the table, and it can change the language while the application runs. It is in the part for self-study.

[click] When it is not there, the original text is better than nothing.

The domain knows nothing about languages, and that is correct.
-->

---
layout: section
---

# For the Project

---

# Check before phase 3

- Every operation has its **own scope**. Try it with a refused change and with two running applications.
- The container **checks the registrations** in Debug.
- The chosen user is a singleton with an **id**, not with an entity.
- No colours on pages, only **styles**. Two buttons with the same purpose look the same.
- The application can be read in the **light and in the dark** theme.
- An error is **next to the field** it belongs to, and it says what to do.

**5 points** for controls and look, **5 points** for validation and errors.

<!--
The first one is the most important, and it is not visible at first sight. Write a test for it.

A switch of themes, more languages and own controls are not required. A readable application is.
-->

---

# What to remember

- In MAUI one scope = **one window**. A `DbContext` needs a scope for **one operation**.
- `SaveChangesAsync` saves everything the context knows.
- A singleton must not hold anything that lives shorter.
- A style without a key is for all controls of the type, with a key for the chosen ones.
- Set **both colours or none**.
- An own control: `BindableProperty`, `TwoWay` for what the user changes, and never `BindingContext = this`.

**Next time:** parallel programming and asynchronous code in depth.

<!--
If you remember only one thing: the scope.

CookBook has the same ServiceRunner, look at it and at the sample of this lecture.
-->

---
layout: section
---

# For Self-Study

---
class: dense
---

# Check your understanding

1. How many `DbContext` objects are created when two scoped services are taken from one scope?
2. Why does `AddScoped<DbContext>` work in a web application and cause trouble in MAUI?
3. An update was refused. How can it be in the database anyway?
4. Why is there `await` in `ServiceRunner` before `operation(service)`?
5. A singleton needs data from the database. What do you give it into the constructor?
6. What do `ValidateScopes` and `ValidateOnBuild` find?
7. A button has a style with a key and `TextColor` written on it. Which colour is used?
8. A style for `ContentPage` does nothing. Why?
9. When do you learn about a typo in the key of a `StaticResource`?
10. You set a white background of an entry. What do you see in the dark theme?
11. What happens when `defaultBindingMode` is missing in an own control with an entry?
12. Why is the code in `set` of a bindable property not called?

---

# Run the sample

The folder [`Lectures/Lecture_09/assets/samples`](https://github.com/nesfit/ICS/tree/master/Lectures/Lecture_09/assets/samples) contains the application and its tests.

```sh
dotnet test Lecture09.slnx
dotnet run --project App --framework net11.0-windows10.0.19041.0
```

The application needs the MAUI workload. On macOS the framework is `net11.0-maccatalyst`. The tests run also on Linux without the workload.

1. Register `ServiceRunner<>` as before, but let `RunAsync` take the service from one shared scope. Which test fails?
2. Delete `AddTransient<SettingsViewModel>()` and start the application in Debug. When do you learn about it?
3. Delete `TwoWay` in `FormField`. Which test fails?
4. Add a third theme with high contrast. What do you have to change?
5. Make `FormField` able to hide the text, for a password.

---
class: large-code
---

# Switching by the user

<<< ./assets/samples/App/Settings/SettingsViewModel.cs#theme {all|1-2|4|5}

- `UserAppTheme` changes **all open pages**.
- Without it the application follows the system.

<!--
A switch in the settings of the sample. To be short, the view model talks to App directly. In a bigger application it would be behind an interface, as navigation is.

[click] An ordinary property, the Switch is bound to it.

[click] The generator calls this method after each change, you know it from lecture 7.

[click] That is all. AppThemeBinding everywhere takes the other value.

It is not required in the project. But try your application in both themes.
-->

---

# Changing the language while running

<<< ./assets/samples/App/Services/Translator.cs#translator {all|3|7|11|12}

```xml
<Button Text="{services:Translate Save}" />
```

<!--
x:Static is read once, so open pages would keep the old language. We need something a binding can watch.

[click] One for the whole application.

[click] An indexer: a key in, a text out. When the text is missing, we see the key, not an empty button.

[click] The new language.

[click] Null means: everything has changed. All bindings ask again.

The Translate extension only shortens the binding, its code is in the self-study part. CookBook has the same thing under the name DynamicTranslate.
-->

---
class: dense
---

# How CookBook does it

| Version | Scope for one operation |
|---|---|
| `2-clean-services` | `ServiceRunner<RecipeService>`, the same class as today |
| `3-clean` | `ScopedSender`: view models send commands through `ISender`, and each of them gets its own scope |
| web API | nothing, the server creates a scope for each request |

- Themes: `ColorsLight` and `ColorsDark` are replaced by `ThemeResourceManager`.
- Texts: one `.resx` for each page, `DynamicTranslate` in XAML.
- Own controls are in the folder `Controls`: `PagerControl`, `IngredientSearchControl`, `SortDirectionControl`.

An alternative to a scope is `IDbContextFactory`, which creates a `DbContext` directly. Then every service has to create and dispose it on its own.

---

# The extension Translate

<<< ./assets/samples/App/Services/Translator.cs#extension

`{services:Translate Save}` creates an object of this class, sets `Key` to `Save` and puts the result of `ProvideValue` into the property. `Binding` and `StaticResource` are classes of the same kind.

---
class: large-code
---

# Registration without writing

When there are tens of view models, a library can write the registrations for you: [ServiceScan.SourceGenerator](https://github.com/Dreamescaper/ServiceScan.SourceGenerator).

```csharp
public static partial class Installer
{
    [GenerateServiceRegistrations(
        AssignableTo = typeof(ViewModelBase),
        AsSelf = true,
        Lifetime = ServiceLifetime.Transient)]
    public static partial IServiceCollection AddViewModels(
        this IServiceCollection services);
}
```

The code is generated during the build, so you can open it and read it. For the project, writing them by hand is fine.

---

# An attached property of your own

`Grid.Row` from lecture 8 can be made by you as well:

```csharp
public static class Field
{
    public static readonly BindableProperty IsRequiredProperty =
        BindableProperty.CreateAttached("IsRequired", typeof(bool), typeof(Field), false);

    public static bool GetIsRequired(BindableObject control)
        => (bool)control.GetValue(IsRequiredProperty);
    public static void SetIsRequired(BindableObject control, bool value)
        => control.SetValue(IsRequiredProperty, value);
}
```

```xml
<Label Text="Name" local:Field.IsRequired="True" />
```

It adds a property to controls you did not write. The names `Get…` and `Set…` are required.

---

# Different values for different platforms

```xml
<Label FontSize="{OnPlatform WinUI=14, Android=18, Default=16}" />
<Grid Padding="{OnIdiom Phone=8, Desktop=24}" />
```

In C#, while running:

```csharp
if (DeviceInfo.Current.Platform == DevicePlatform.WinUI) { }
if (DeviceInfo.Current.Idiom == DeviceIdiom.Phone) { }
```

| Way | When |
|---|---|
| `OnPlatform`, `OnIdiom` | another value in XAML |
| `DeviceInfo` | another behaviour in C# |
| `#if WINDOWS` | code that does not even compile elsewhere |
| folder `Platforms/Windows` | whole classes for one platform |

---
class: dense
---

# References and further reading

- Microsoft, [Dependency injection in .NET MAUI](https://learn.microsoft.com/dotnet/maui/fundamentals/dependency-injection).
- Microsoft, [Service lifetimes](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection#service-lifetimes) and [guidelines](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection-guidelines).
- Microsoft, [Lifetime of a DbContext](https://learn.microsoft.com/ef/core/dbcontext-configuration/).
- Microsoft, [Styles](https://learn.microsoft.com/dotnet/maui/user-interface/styles/xaml) and [resource dictionaries](https://learn.microsoft.com/dotnet/maui/fundamentals/resource-dictionaries).
- Microsoft, [Light and dark themes](https://learn.microsoft.com/dotnet/maui/user-interface/system-theme-changes).
- Microsoft, [ContentView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/contentview) and [bindable properties](https://learn.microsoft.com/dotnet/maui/fundamentals/bindable-properties).
- Microsoft, [Localization](https://learn.microsoft.com/dotnet/maui/fundamentals/localization).

This lecture is based on the previous version by Roman Jašek.
