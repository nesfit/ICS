---
theme: ../_theme
title: MAUI – screens and navigation
footer: ICS – Lecture 8 – MAUI, screens and navigation
layout: cover
---

# MAUI

## Screens and navigation between them

Jan Pluskal

<!--
100 minutes, exercise 6 follows. Break after layouts.

When time runs out, skip the slide about type conversion and the table of controls, students can read them. Do not skip the list in a stack and passing of parameters: phase 3 stands on them.
-->

---

# Lecture Outline

1. What MAUI is
2. How an application starts
3. XAML is a tree of objects
4. Layouts
5. Controls
6. Lists
7. Navigation and its parameters
8. Phase 3 of the project

<!--
In lecture 7 we wrote view models and tested them without a window. Today they get a window.

Styles, own controls, translations and the lifetime of services come in lecture 9.
-->

---

# Our example for today

<div class="grid grid-cols-3 gap-4">
<img src="./assets/img/app-list.webp" alt="List of ingredients with buttons Delete and Add" />
<img src="./assets/img/app-detail.webp" alt="Detail of an ingredient with buttons Edit and Back" />
<img src="./assets/img/app-form.webp" alt="Form with the name, category and description of an ingredient" />
</div>

List → detail → form. **Your project needs the same trio** for the equipment and for the rentals.

The complete application is in the folder of this lecture. You can run it and break it.

<!--
Real screenshots from Windows. It looks plain on purpose: today we care about what is where and how to get there. The look is for next week.

Everything on the slides is taken from this application.
-->

---
layout: section
---

# What MAUI Is

---

# .NET MAUI

**Multi-platform App UI**: one project in C# and XAML, applications for

- **Windows** 10 and 11
- **macOS**
- **Android**
- **iOS**

Not for Linux, and not for a web browser.

<div v-click class="callout">

In the project it is enough when the application **runs on Windows**. Other platforms are up to you.

</div>

<!--
The predecessor was Xamarin.Forms, only for phones. You will find it in older answers on the internet, and most of their XAML still works.

[click] We do not test the others. When somebody in the team has a Mac, it is a good reason to try the second platform.
-->

---

# Who draws the button?

<img src="./assets/img/handlers.svg" alt="A Button of MAUI goes through a handler, which creates the button of the given platform" class="max-h-80">

MAUI does not draw the button itself. A **handler** creates the native one.

<!--
From the top: you write Button. A handler is a class of MAUI that knows how to create it on one platform.

Two consequences. The application looks at home everywhere, and it looks different everywhere. A property that you set may do something a bit different on each platform, so try it where it will run.
-->

---

# What do you need

| Your computer | What you can do |
|---|---|
| **Windows** | everything: Visual Studio or Rider, and the MAUI workload |
| **macOS** | the version for Mac and iPhone, you also need Xcode |
| **Linux** | write and test view models, build the shared code. **No window.** |

```sh
dotnet workload install maui
```

<div class="callout">

A **workload** is an optional part of the .NET SDK. Without it the project does not even build.

</div>

<!--
Try it this week, not in May. The installation has several gigabytes.

When nobody in the team has Windows, tell us now, not in May. View models, services and tests can be written anywhere.
-->

---
layout: section
---

# How an Application Starts

---

# What is in the project

```text
App.csproj              which platforms, name and icon of the application
MauiProgram.cs          the start: registration of services
App.xaml, App.xaml.cs   the application: common resources, creates the window
AppShell.xaml           main parts of the application and addresses of pages
Platforms/              a few files for each platform
Resources/              images, fonts, icon
```

- Create it by `dotnet new maui`, or in Visual Studio.
- You will change `Platforms` rarely. It is the code that calls `MauiProgram`.
- Your pages and view models have their own folders, for example by features: `Ingredients/`, `Recipes/`.

<!--
Go through it from the top. We look at the three files in the middle one by one.

In CookBook it is the project CookBook.Presentation.MauiApplication. Pages and view models live there in separate folders, both ways are fine.
-->

---
class: large-code
---

# MauiProgram: the first C# that runs

<<< ./assets/samples/App/MauiProgram.cs#program {all|5|6|8|10}

<div class="callout">
<v-switch at="1">
<template #0>A <b>builder</b>, services, and then the application.</template>
<template #1>The builder collects the settings.</template>
<template #2><b>Which class is the application.</b> We look at it in a moment.</template>
<template #3>Registration in the <b>DI container</b>, <code>AddScoped</code> from lecture 4. More on the next slide.</template>
<template #4>From now on the container can not be changed.</template>
</v-switch>
</div>

<!--
Each platform starts in its own way, and each of them calls this method.

[click] A builder is an object that puts another one together step by step. You will see the same shape in a web application.

[click] MAUI creates App through the container.

[click] A method of ours, so that tests can use the same registration.

[click] When something is missing, you usually do not learn it here, but when you open the page. We try it.
-->

---
class: large-code
---

# What to register

<<< ./assets/samples/App/MauiProgram.cs#services {all|1|2-3|5-6}

- **Pages and view models: `AddTransient`**, a new one for each opening.
- One for the whole application: `AddSingleton`.
- The application layer and the database: `AddApplicationServices()` and `AddInfraServices(...)` from phase&nbsp;2.

<!--
We need two rules today, the reasons and traps are in lecture 9.

[click] There is one window, so one Shell.

[click] Navigation and messenger from the last lecture.

[click] A page and its view model, always both. A form that is opened again must be empty, so transient.
-->

---
class: large-code
---

# A forgotten registration

```csharp
public IngredientDetailPage(IngredientDetailViewModel viewModel)
```

The line `AddTransient<IngredientDetailViewModel>()` is missing. **When do you find out?**

<div v-click class="callout warning">

**When somebody opens the detail.** The build passes and the application starts.

</div>

<div v-click>

```text
InvalidOperationException: Unable to resolve service for type
'IngredientDetailViewModel' while attempting to activate 'IngredientDetailPage'.
```

Read it from the end: **what was created**, and **what was missing**.

</div>

<!--
Vote: at build, at start, or when the page is opened?

[click] The container creates things only when they are needed.

[click] Every team meets this exception. A test that asks the container for every page finds it earlier, in our sample there is one.
-->

---

# From the program to the first page

<<< ./assets/samples/App/App.xaml.cs#app {all|5,7|11-12}

`App` creates a **window**, and the window contains the **Shell**. The Shell shows the first page.

<!--
Four steps: MauiProgram, App, Window, Shell.

[click] App gets the container, and first it loads App.xaml with the resources of the whole application.

[click] Only now it asks for the Shell, because the Shell may use those resources. With the Shell in the constructor it would be created too early, and it would not find them. On Windows an application may have more windows. We have one.
-->

---

# Changes without a restart

| What you change | What happens |
|---|---|
| XAML | the running application changes immediately (**XAML Hot Reload**) |
| content of a C# method | **.NET Hot Reload**, applied at the next call |
| constructor, registration of services | the page has to be created again, or restart |

- Run the application **with the debugger** (F5) and put the window next to the editor.
- Tune spacing and sizes this way. Restarting for every pixel takes an evening.

<!--
This saves the most time in phase 3, and many teams learn about it after the defence.

A change of C# in a method shows up after you click again. A constructor has already run, so go back and open the page once more.
-->

---
layout: section
---

# XAML Is a Tree of Objects

---

# The same page twice

<<< ./assets/samples/App/Layouts/StacksPage.xaml#stacks xml {all|2|3-6|1}

<<< ./assets/samples/App/Layouts/SamePage.cs#code {all|6|1-3,7|5}{at:1}

**Everything in XAML can be written in C#.** It creates the same objects.

<!--
Above XAML, below C#. A test in the sample compares both trees.

[click] An element is new, an attribute is an assignment into a property. The colour is a text here, the compiler makes a Color from it.

[click] Nesting in XAML is Add in C#.

[click] The layout itself. In XAML you see at once what is in what, that is why we write screens in it.
-->

---
class: large-code
---

# How text becomes a value

```xml {all|1|2|3|4-8}
<Label Text="Milk" FontSize="24" TextColor="Red" />
<Label Margin="10,5" />
<Label Text="{Binding Name}" />
<CollectionView>
    <CollectionView.EmptyView>
        <Label Text="Nothing here" />
    </CollectionView.EmptyView>
</CollectionView>
```

<div class="callout">
<v-switch at="1">
<template #0>An attribute is always a text, a property is not. Four ways from one to the other:</template>
<template #1><b>Conversion</b>: MAUI makes a number from <code>24</code> and a <code>Color</code> from <code>Red</code>.</template>
<template #2>More numbers: <b>horizontal, vertical</b>. Four numbers are left, top, right, bottom.</template>
<template #3><b>Curly brackets</b>: an instruction, here a binding from lecture 7.</template>
<template #4><b>Property as an element</b>: when the value is a whole object and does not fit into a text.</template>
</v-switch>
</div>

<!--
Four ways to give a value to a property.

[click] A typo in the colour is an error of the build, so you learn it soon.

[click] Pay attention to the order, it is not the same as in CSS.

[click] There are more of them, StaticResource comes next week.

[click] The name of the type, a dot, the name of the property. It looks like a child, but it is a property.
-->

---
class: large-code
---

# Grid.Row is not a property of Label

```xml
<Label Grid.Row="1" Text="Milk" />
```

`Label` knows nothing about rows. It only carries a note **for the `Grid` it is in**:

```csharp
Grid.SetRow(label, 1);
```

- It is called an **attached property**.
- Outside of a `Grid` it does nothing. **No error either.**

<!--
The property belongs to Grid, but the value is stored with the label.

You meet it also with other names, for example Shell.TitleView. A typical mistake: the label is moved into a stack inside the grid, and Grid.Row stays on the label. It has to be on the stack.
-->

---

# The top of the file

Until .NET 10 you wrote (and you will see it in CookBook and in the sample):

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:local="clr-namespace:Lecture08.Ingredients"
             x:Class="Lecture08.Ingredients.IngredientListPage"
             x:DataType="local:IngredientListViewModel">
```

**Since .NET 11** the first two lines are not needed, they are always the same:

```xml
<ContentPage xmlns:local="clr-namespace:Lecture08.Ingredients"
             x:Class="Lecture08.Ingredients.IngredientListPage"
             x:DataType="local:IngredientListViewModel">
```

`xmlns:local` is like `using` in C#: it gives a name to your namespace.

<!--
Both ways work, do not be surprised when the template and the older code differ.

x:Class connects the XAML with the class in the .cs file. When you rename or move the class, change it here too, otherwise InitializeComponent is suddenly missing.
-->

---
layout: section
---

# Layouts

---

# A layout decides where its children are

| Layout | What it does | When |
|---|---|---|
| **`Grid`** | rows and columns | most of the pages |
| `VerticalStackLayout` | below each other | a few controls |
| `HorizontalStackLayout` | next to each other | a row of buttons |
| `FlexLayout` | next to each other, continues on the next line | tiles, tags |
| `ScrollView` | one child, larger than the screen | a long form |

**You do not set positions in pixels.** A window changes its size, and phones have different screens.

<!--
Five layouts are enough for the whole project, the first one for most of it.

Older code also uses StackLayout with Orientation, and AbsoluteLayout. You do not need them.
-->

---

# Rows and columns

<<< ./assets/samples/App/Layouts/GridPage.xaml#grid xml {all|1|2|3-4|5}

<div class="grid grid-cols-[1fr_330px] gap-4 items-start">
<div class="callout">
<v-switch at="1">
<template #0>A typical page: header, content, footer.</template>
<template #1>Three rows, two columns. Sizes are on the next slide.</template>
<template #2>Over both columns. The row is not written, so it is <b>0</b>.</template>
<template #3>The same row, columns 0 and 1. <b>Counted from zero.</b></template>
<template #4>The last row has the index 2.</template>
</v-switch>
</div>
<img src="./assets/img/layout-grid.webp" alt="Header over both columns, filter on the left, items on the right, footer at the bottom" />
</div>

<!--
This one grid is enough for the list of equipment in the project: search at the top, items in the middle, buttons at the bottom.

[click] Definitions are separated by commas.

[click] Missing Grid.Row means zero.

[click] Everyone makes a mistake in the zero at least once.

[click] When you insert a row, all numbers below have to be changed. It is a price of the grid.
-->

---
class: large-code
---

# Auto, star, number

| Size | Meaning |
|---|---|
| `Auto` | as much as the content needs |
| `*` | **everything that is left** |
| `2*` | two shares of what is left |
| `100` | exactly 100 units, regardless of the content |

A unit is not a pixel, it is multiplied by the scale of the display. So the size is the same on a laptop and on a phone.

<!--
Most of the pages need only Auto and a star. Write a number where you want a column of the same width on every page, for example a filter.
-->

---
class: large-code
---

# How wide are the columns?

<<< ./assets/samples/App/Layouts/ColumnsPage.xaml#columns xml {1}

The grid is 700 units wide.

<div v-click class="callout">

**100, 200 and 400.** 600 is left after the first column, and it is divided into three shares.

</div>

<img v-after src="./assets/img/layout-columns.webp" alt="Three columns with widths 100, 200 and 400" class="mt-4" />

<!--
Vote. The total is 700.

[click] First the fixed and Auto ones, and only what is left is divided among the stars.
-->

---

# What do you see?

<div class="grid grid-cols-[1fr_330px] gap-4 items-start">
<div>

<<< ./assets/samples/App/Layouts/OverlapPage.xaml#overlap xml

</div>
<img v-click src="./assets/img/layout-overlap.webp" alt="Texts Strawberry and Milk are drawn over each other" />
</div>

<div v-after class="callout warning">

**Both in one cell, over each other.** `Grid.Row="1"` is missing. MAUI does not report anything.

</div>

<!--
Vote: below each other, next to each other, or over each other?

[click] A cell can contain more children, the later one is on top. Sometimes it is useful, for example a text over a picture. When something has disappeared from your page, look for this first.
-->

---

# How big is the button?

<div class="grid grid-cols-[1fr_330px] gap-4 items-start">
<div>

<<< ./assets/samples/App/Layouts/ButtonPage.xaml#button xml

</div>
<img v-click src="./assets/img/layout-button.webp" alt="The button fills the whole page below the label" />
</div>

<div v-after class="callout">

**It fills the whole cell.** The default of `HorizontalOptions` and `VerticalOptions` is `Fill`.

</div>

<!--
Vote: as big as its text, over the whole width, or over the whole page?

[click] The cell has a star, so it has all the space, and the button takes it. In a row with Auto the button would be low, but still wide.
-->

---

# Position inside the space

<div class="grid grid-cols-[1fr_330px] gap-4 items-start">
<div>

<<< ./assets/samples/App/Layouts/AlignmentPage.xaml#alignment xml {all|2|3-5}

</div>
<img src="./assets/img/layout-alignment.webp" alt="Four buttons: over the whole width, on the left, in the middle, on the right" />
</div>

- **The layout gives a space**, `HorizontalOptions` and `VerticalOptions` say what the control does with it.
- A vertical stack gives the full width, but only as much height as needed. So `VerticalOptions` does nothing in it.

<!--
This is the answer to the previous slide: HorizontalOptions Start and the button is small again.

[click] Nothing is written, so Fill.

[click] The others take only as much as they need, and stand where you say.
-->

---

# Margin, Padding, Spacing

<div class="grid grid-cols-[1fr_305px] gap-4 items-start">
<div>

<<< ./assets/samples/App/Layouts/SpacingPage.xaml#spacing xml {all|1|2}

</div>
<img src="./assets/img/layout-spacing.webp" alt="A yellow frame with a space around it, inside a white area with two labels" />
</div>

- **`Margin`** is outside of the control, **`Padding`** is inside, around its content.
- **`Spacing`** is between children. In a grid `RowSpacing` and `ColumnSpacing`.

<!--
[click] The yellow frame: 40 around it is Margin, 20 between its edge and the white area is Padding.

[click] The gap between the blue labels is Spacing. Prefer it over a margin of each child: you set it in one place, and it is not after the last one.
-->

---

# Why can the list not be scrolled?

<div class="grid grid-cols-[1fr_330px] gap-4 items-start">
<div>

<<< ./assets/samples/App/Layouts/StackListPage.xaml#wrong xml

200 items. And where is the button?

</div>
<img src="./assets/img/layout-stack-list.webp" alt="The list goes over the bottom edge of the window, the button Add is not visible" />
</div>

<div v-click class="callout warning">

**A vertical stack has no end.** It gives the list as much height as it asks for. The list shows all items, so it has nothing to scroll, and pushes the button out of the window.

</div>

<!--
Every year this is in several projects. Let students think, the answer is in the slide about position.

[click] The list does not know where the window ends, only the stack does, and the stack does not tell it. Besides, all 200 rows are created at once, so it is also slow.
-->

---

# A list belongs into a star

<div class="grid grid-cols-[1fr_330px] gap-4 items-start">
<div>

<<< ./assets/samples/App/Layouts/GridListPage.xaml#right xml {all|1|3}

</div>
<img src="./assets/img/layout-grid-list.webp" alt="The list ends above the button Add, which is visible" />
</div>

- The list gets **what is left** and scrolls inside.
- The same mistake: a `CollectionView` in a `ScrollView`, or in a row with `Auto`.

<!--
[click] Auto for the title and the button, a star for the list.

[click] The list has a height now, so it knows that it has to scroll. Remember this page, it is the skeleton of both lists in the project.
-->

---

# Fewer nested layouts

<div class="grid grid-cols-2 gap-4">
<div>

**A stack in a stack**

```xml
<VerticalStackLayout>
  <HorizontalStackLayout>
    <Label Text="Name" />
    <Entry />
  </HorizontalStackLayout>
  <HorizontalStackLayout>
    <Label Text="Category" />
    <Picker />
  </HorizontalStackLayout>
</VerticalStackLayout>
```

</div>
<div>

**One grid**

```xml
<Grid ColumnDefinitions="Auto,*"
      RowDefinitions="Auto,Auto">
  <Label Text="Name" />
  <Entry Grid.Column="1" />
  <Label Grid.Row="1" Text="Category" />
  <Picker Grid.Row="1" Grid.Column="1" />
</Grid>
```

</div>
</div>

- On the left the fields **do not start at the same place**: no row knows about the other one.
- On the right the first column is as wide as the longest label, and the fields fill the rest.

<!--
What would the left one look like? Name is shorter than Category, so the fields are shifted.

Nesting is also slower, every level has to be measured. In a list with hundreds of rows it is visible.
-->

---

# The form from our example

<<< ./assets/samples/App/Ingredients/IngredientFormPage.xaml#form xml {all|1-2|3-4|7-9}

<div class="grid grid-cols-[1fr_330px] gap-4 items-start">
<div>

- Description, error and the button continue in the same way in rows 2–4.
- **One grid for the whole form**, no stacks.

</div>
<img src="./assets/img/app-form.webp" alt="The form on Windows" class="max-h-50" />
</div>

<!--
All together: one grid, two columns, five rows.

[click] Labels Auto, fields the rest. Space around by Padding, between by Spacing.

[click] Center moves the label to the middle of the field.

[click] The category is chosen, not written. We come to Picker right after the break.

Break after this slide.
-->

---
layout: section
---

# Controls

---
class: dense
---

# Which control for what

<div class="grid grid-cols-[1fr_370px] gap-4 items-start">

| You need | Control |
|---|---|
| a short text, a number | `Entry` |
| a longer text | `Editor` |
| to search | `SearchBar` |
| to choose one of a few values | `Picker` |
| a date from – to | two `DatePicker` |
| yes or no | `CheckBox`, `Switch` |
| to show that something runs | `ActivityIndicator` |

<img src="./assets/img/controls.webp" alt="All controls from the table on Windows" class="max-h-94" />
</div>

<!--
Do not read it, students return to it when they write the project. The picture shows how they look on Windows.

A number: Entry with Keyboard="Numeric" shows a numeric keyboard on a phone. On Windows the user can still type letters, so you have to check it.

DatePicker has a DateTime with a question mark. When your domain uses DateOnly, change it in the view model, a binding does not do it.
-->

---
class: large-code
---

# Picker: one of a few values

```xml {all|1|2}
<Picker ItemsSource="{Binding Categories}"
        SelectedItem="{Binding Category}" />
```

<<< ./assets/samples/App/Ingredients/IngredientFormViewModel.cs#picker {all|1|3-4}{at:1}

- `ItemsSource` **what to offer**, `SelectedItem` **what is chosen**.
- For objects choose what to show: `ItemDisplayBinding="{Binding Name}"`.

<!--
The category in the filter and in the form of the project, or the choice of a user.

[click] All values of an enum. In the project categories come from the database, so it will be a collection from a service.

[click] TwoWay by default. When the view model sets it, the picker shows it.
-->

---

# Image

```xml
<Image Source="ingredient.png" Aspect="AspectFit" HeightRequest="120" />
```

- Put a file into `Resources/Images`. From **SVG** MAUI creates PNG in all sizes during the build, so write `.png` in XAML.
- Name: **lowercase letters, digits and underscore**. Android does not accept anything else.
- `Source` can also be an address on the internet. It is downloaded in the background.

| `Aspect` | |
|---|---|
| `AspectFit` | the whole picture, there may be empty space around it |
| `AspectFill` | fills the space, edges are cut off |
| `Fill` | is deformed |

<!--
In the project the equipment has a picture and the user does not have to fill it in. An address in the database is enough, CookBook does the same.

The extension surprises everybody: the file is ingredient.svg, and XAML says ingredient.png.
-->

---
layout: section
---

# Lists

---

# CollectionView

<<< ./assets/samples/App/Ingredients/IngredientListPage.xaml#list xml {all|1|2-4|5}

<div class="callout">
<v-switch at="1">
<template #0>The list from our example.</template>
<template #1>A collection from the view model, in the row with a <b>star</b>.</template>
<template #2><b>What to show when there is nothing.</b> Better than an empty window.</template>
<template #3>A template for one row, as in lecture 7. We look inside on the next slides.</template>
</v-switch>
</div>

<!--
Last week we used BindableLayout. CollectionView has the same template and can do more.

[click] ObservableCollection, so an added item appears by itself.

[click] An empty list looks like an error. Say that nothing has been found, or that it is still empty.

[click] Inside is one Grid with three columns.
-->

---

# Two ways to repeat a template

| | `BindableLayout` | `CollectionView` |
|---|---|---|
| What it is | an addition to any layout | a separate control |
| Creates | **all** items at once | only the **visible** ones |
| Scrolling | only in a `ScrollView` | by itself |
| Selection, empty list, groups | only the empty list | yes |
| Good for | up to tens of items: tags, tiles | everything longer |

<div v-click class="callout">

**10 000 items:** `BindableLayout` creates 10 000 rows with all controls. `CollectionView` creates a few tens, and **reuses them** while scrolling.

</div>

<!--
What happens with ten thousand rentals?

[click] It is called virtualisation. It works only when the list has a limited height, so we are back at the stack: there it creates all of them too.

CookBook uses BindableLayout with FlexLayout for tiles and pages with a few items. For the project start with CollectionView.
-->

---
class: large-code
---

# The button in a row does nothing

```xml
<DataTemplate x:DataType="app:IngredientListResponse">
    <Button Text="Delete" Command="{Binding DeleteCommand}" />
</DataTemplate>
```

`DeleteCommand` is in the view model, and it works in tests. **Why does nothing happen?**

<div v-click class="callout warning">

Inside of the template the context is **the item**, and `IngredientListResponse` has no `DeleteCommand`. The build only shows the warning `MAUIG2045`.

</div>

<!--
Give them a minute, we said it in lecture 7 in the slide about templates.

[click] Whose property is it? Of the ingredient, not of the page. The button looks normal and clicks into empty space. With warnings as errors you find it in a second.
-->

---

# A command of the page in a row

<<< ./assets/samples/App/Ingredients/IngredientListPage.xaml#delete xml {all|3|4|1}

<div class="callout">
<v-switch at="1">
<template #0>We have to say <b>whose</b> command it is.</template>
<template #1><b>Look among the parents</b> for the one whose context is this view model. It is the page.</template>
<template #2>What the type of the source is, so that the compiler can check the name.</template>
<template #3>The parameter <b>stays with the item</b>: the id of this row.</template>
</v-switch>
</div>

<!--
Long, but always the same. Copy it and change the names.

[click] RelativeSource searches from the button upwards. AncestorType is the type of the view model, not of the page.

[click] Without this line the compiler would check the name against the item again.

[click] The command is common, the id says which row. The method was in the last lecture: DeleteAsync with a Guid.

CookBook does it by x:Reference with the name of the page. The result is the same.
-->

---

# From a row to its detail

<<< ./assets/samples/App/Ingredients/IngredientListPage.xaml#tap xml {all|2-3|4-6}

- A **gesture** adds a click to a control that is not a button.
- `SelectionMode="Single"` with `SelectionChangedCommand` also works. But the row **stays selected** after the return, and the second click on it does nothing.

<!--
The other thing you want from every list.

[click] TapGestureRecognizer: a click on Windows, a touch on a phone. The parameter is the id again.

[click] The same source as in the previous slide.

The trap with the selection: the event comes only when the selection changes. Then you have to set SelectedItem back to null.
-->

---
layout: section
---

# Navigation

---

# Shell: the frame of the application

<<< ./assets/samples/App/AppShell.xaml#shell xml {all|6,11|7,9|8,10}

<div class="callout">
<v-switch at="1">
<template #0>What is always at hand: main parts of the application.</template>
<template #1><code>TabBar</code>: tabs. For a menu that slides out from the left use <code>FlyoutItem</code> instead.</template>
<template #2><code>Route</code>: <b>the address</b> of this part.</template>
<template #3><code>ContentTemplate</code>: the page is created <b>when it is opened</b>, not at start.</template>
</v-switch>
</div>

<!--
In the project two or three tabs: equipment, rentals, users.

[click] On Windows tabs are at the top, on a phone at the bottom.

[click] The address is important, we use it for navigation in a moment.

[click] DataTemplate again: a recipe for creating a page. Shell asks the container for it.
-->

---

# Every page has an address

<div class="grid grid-cols-[1fr_340px] gap-6 items-center">
<img src="./assets/img/routes.svg" alt="From the list go to the detail or to the form for a new ingredient, from the detail to the form for editing" />
<div>

- `//ingredients` is in the Shell.
- Detail and forms are not in the menu. The user gets there from the list.
- Pages lie **on each other**: the list is still below the detail.

</div>
</div>

<!--
From the top down. The green one is the main page, purple ones are opened above it.

It is similar to addresses on the web, or to folders. One form has two addresses: for a new ingredient and for editing.
-->

---
class: large-code
---

# Pages outside of the menu

<<< ./assets/samples/App/AppShell.xaml.cs#routes {all|5|6|7}

**Address → type of the page.** The container creates it, so also register the page and its view model.

<div v-click="4" class="callout warning">

Without `RegisterRoute` navigation ends with an exception: `unable to figure out route for: /detail`.

</div>

<!--
Main pages are in the XAML, the others are here. CookBook has them in a list in NavigationService.

[click] The address of the detail.

[click] The form for editing is below the detail.

[click] The same form for a new ingredient. It learns whether it edits or creates from the parameters.

[click] So for each new page you do four things: XAML, view model, two lines for the container, address.
-->

---

# Where can you go

You are on the **detail**: `//ingredients/detail`

| `GoToAsync(…)` | Where you get | |
|---|---|---|
| `"/edit"` | `//ingredients/detail/edit` | one page further |
| `".."` | `//ingredients` | one page back |
| `"//layouts"` | `//layouts` | another main part |

- `/` in front: **add** to the current address. `//`: **start from the beginning**.
- The user goes back also by the arrow in the title. It does the same as `..`.

<div v-click class="callout">

You are on `//ingredients/detail/edit`. Where does `"../.."` go? <span v-click>**To the list.** Two pages back, as with folders.</span>

</div>

<!--
Three ways are enough: further, back, elsewhere.

[click] A question from the command line.

[click] It is useful after deleting: from the form through the detail to the list, because the detail no longer has anything to show.
-->

---

# Which ingredient? Sending a parameter

<<< ./assets/samples/App/Ingredients/IngredientListViewModel.cs#detail {all|2|3}

Parameters are a dictionary: a **name** and a **value of any type**.

<div v-click="3" class="callout">

**Send only the id, not the whole object.** The detail loads the current data itself. The list does not have everything, and its data may be old.

</div>

<!--
We are still in a view model, navigation is behind the interface from lecture 7. Now it has one more method with parameters.

[click] The id comes from the row.

[click] The name is agreed between two screens. The compiler does not check it.

[click] With the whole object the detail would show what the list has loaded some time ago. Remember the requirement of the project: changes from another instance.
-->

---

# Receiving a parameter

<<< ./assets/samples/App/Ingredients/IngredientDetailViewModel.cs#query {all|2|6|8-9}

<div class="callout">
<v-switch at="1">
<template #0>The view model of the detail.</template>
<template #1>The interface <code>IQueryAttributable</code>. Shell looks for it on <b>the page and on its BindingContext</b>.</template>
<template #2>Shell calls this method with the dictionary from the other screen.</template>
<template #3>Is it there, and is it a <code>Guid</code>? Then remember it. <b>We do not load data here.</b></template>
</v-switch>
</div>

<!--
The other end of the journey.

[click] So the parameter comes directly to the view model, no code in the page.

[click] The same names as in the list.

[click] TryGetValue and is: the form for a new ingredient has no id, and it is not an error.

In older code you will see the attribute QueryProperty. It works too, but it is not recommended any more, because it uses reflection.
-->

---

# When does it come?

<<< ./assets/samples/App/Ingredients/IngredientDetailViewModel.cs#load {all|9|10-11}

1. constructor
2. `ApplyQueryAttributes` – here we learn the id
3. `OnAppearing` of the page, which calls `OnAppearingAsync` – **here we load**

<!--
The order is important. In the constructor there is no id yet, so nothing can be loaded there.

[click] The id is already here.

[click] An ingredient that somebody else has deleted is an ordinary situation. The user sees a message, not an empty page.
-->

---

# What does the detail show after saving?

List → detail → form → the user changes the name → **Save** → `".."`

<div v-click="1" class="callout">

**The new name**, because the detail loads its data in `OnAppearing`, and that runs also after a return.

</div>

<div v-click="2">

What happens on the way back:

1. `ApplyQueryAttributes` of the detail is called **again, with the same id**
2. `OnAppearing` is called again

So write `ApplyQueryAttributes` so that **it does not matter when it runs twice**: only remember the value.

</div>

<!--
Vote: the old name, or the new one?

[click] The page of the detail was not created again, it was lying under the form. When you load data only once, the old name stays. A list has to load again too, and it needs a button Refresh: another running application may have changed the data.

[click] Shell repeats the parameters. It is tested in the sample. Whoever loads or adds something in ApplyQueryAttributes does it twice.
-->

---

# The whole journey

<img src="./assets/img/path.svg" alt="The list opens the detail with an id, the detail opens the form with an id, the form saves, sends a message and goes back" class="max-h-90">

**The id goes down, a message goes back.**

<!--
From the top. The list sends the id to the detail, the detail to the form.

The form saves through a service, sends a message and returns. The detail always loads again. The list loads only when the message has come, so going back and forth between pages does not ask the database.
-->

---

# A test of the journey

<<< ./assets/samples/Tests/NavigationTests.cs#parameters {all|5|9|11|14}

A typo in `"Id"` on one side is not found by the compiler. **This test finds it.**

<!--
Still without a window, as in lecture 7.

[click] The substitute catches what the list has sent.

[click] The user clicks on a row.

[click] What was sent we give to the detail, as Shell would do.

[click] And the detail shows the right ingredient. CookBook has the same tests for all its screens.
-->

---
layout: section
---

# For the Project

---

# Screens of phase 3

| Main part | Addresses |
|---|---|
| **Users** | `//users`, `//users/create` |
| **Equipment** | `//equipment`, `/detail`, `/detail/edit`, `/create` |
| **Rentals** | `//rentals`, `/detail`, `/detail/edit`, `/create` |

- Seven screens, and **three patterns**: list, detail, form. When you have one of each, the others are similar.
- Draw this map first. It shows who sends what to whom.
- Who is the chosen user? A service registered as `Singleton`, not a parameter through all screens.

<!--
This is a suggestion, not a requirement. The wireframes from phase 1 will help you.

One form for creating and editing saves a screen, exactly as in our example.

The chosen user is needed by several screens, so it is a state of the application. More about lifetimes next week.
-->

---

# What we look for in phase 3

- The list **scrolls**, and buttons under it stay visible.
- The window can be made **smaller and larger**, and nothing disappears.
- An empty list says that it is empty.
- After saving, the list and the detail show the **new values**.
- The build has **no warnings** about bindings.
- Back leads where the user expects.

**5 points** for controls and look, **15 points** for functionality.

<!--
Go through it before submitting, it takes ten minutes. All of these are things from today.

You do not get points for beautiful graphics, but for an application that can be used.
-->

---

# What to remember

- XAML creates objects and sets their properties. Nothing more.
- `Grid`: `Auto` for the content, `*` for the rest. **A list belongs into a star.**
- A longer list = `CollectionView`.
- In a template the context is the **item**. A command of the page needs a `Source`.
- A page outside of the menu: register the address, the page and the view model.
- **Send the id**, receive it by `IQueryAttributable`, load in `OnAppearing`.

**Next time:** lifetime of services, styles, own controls and translations.

<!--
In exercise 6 we go through the same steps on CookBook.

Install the workload before the next lecture, so that you find problems in time.
-->

---
layout: section
---

# For Self-Study

---
class: dense
---

# Check your understanding

1. What does a handler do, and why does a button look different on Windows and on Android?
2. When do you learn that you forgot to register a view model?
3. What is the difference between `Grid.Row="1"` and `Text="Milk"`?
4. A grid is 500 wide, `ColumnDefinitions="Auto,*,*"`, and the text in the first column needs 100. How wide are the columns?
5. Two controls are over each other. What has the author forgotten?
6. Why does a `CollectionView` in a `VerticalStackLayout` not scroll? Name two more places where it happens.
7. When is `BindableLayout` enough?
8. How does a button in a row find a command of the page?
9. What is the difference between `/edit`, `//edit` and `..`?
10. Why do we send an id and not the whole object?
11. Why do we not load data in the constructor, nor in `ApplyQueryAttributes`?

---

# Run the sample

The folder [`Lectures/Lecture_08/assets/samples`](https://github.com/nesfit/ICS/tree/master/Lectures/Lecture_08/assets/samples) contains the application and its tests.

```sh
dotnet test Lecture08.slnx
dotnet run --project App --framework net11.0-windows10.0.19041.0
```

The application needs the MAUI workload. On macOS the framework is `net11.0-maccatalyst`. The tests run also on Linux without the workload.

The tab **Layouts** opens all layouts from the slides. Try it with Hot Reload:

1. Remove `Grid.Row="1"` from the list in `GridListPage.xaml`.
2. Change `*` to `Auto` in the same page and scroll.
3. Remove `Source` from the button Delete in the list of ingredients. What does the build say?
4. Rename `"Id"` in `IngredientListViewModel`. Which test fails?
5. Add a screen for changing only the category.

---
class: large-code
---

# Parameters for one use

A normal dictionary is delivered **again on the way back**. When you do not want it, use another type:

```csharp
await Shell.Current.GoToAsync("/detail",
    new ShellNavigationQueryParameters { ["Id"] = id });
```

A result can be sent back as well:

```csharp
await Shell.Current.GoToAsync("..",
    new Dictionary<string, object> { ["Saved"] = true });
```

In a text, for example `"/detail?Id=5"`, the value is always a `string`. Then `value is Guid` is false and the id is lost without an error.

---

# Shorter names in XAML

One line in C# puts your namespace among the ones known everywhere:

```csharp
[assembly: XmlnsDefinition("http://schemas.microsoft.com/dotnet/maui/global",
                           "Lecture08.Ingredients")]
```

Then the page does not need `xmlns:local`:

```xml
<ContentPage x:Class="Lecture08.Ingredients.IngredientListPage"
             x:DataType="IngredientListViewModel">
```

It is the same idea as `global using` in C#. CookBook does not use it, prefixes show where a type comes from.

---

# Other ways to move between pages

| | When |
|---|---|
| `Navigation.PushAsync(page)` | you create the page yourself, without an address. The gallery in the sample does it |
| `PresentationMode="Modal"` | a page over everything, the user has to finish it |
| `DisplayAlertAsync` | a question: Really delete? |
| `FlyoutPage`, `TabbedPage`, `NavigationPage` | the older way without Shell |

**Do not combine Shell with the older pages**, it is not supported. In the project use Shell.

---

# What else is there besides MAUI

| | Platforms | Note |
|---|---|---|
| **WPF** | Windows | since 2006, many company applications |
| **WinUI 3** | Windows | MAUI uses it on Windows |
| **Avalonia** | also Linux and web | draws everything itself, looks the same everywhere |
| **Uno Platform** | also Linux and web | XAML similar to WinUI |
| **Blazor** | web | HTML and C#, you will meet it in IW5 |

MVVM, bindings and most of XAML **are the same** in the first four. Names of controls differ.

---
class: dense
---

# References and further reading

- Microsoft, [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/).
- Microsoft, [Layouts](https://learn.microsoft.com/dotnet/maui/user-interface/layouts/) and [Controls](https://learn.microsoft.com/dotnet/maui/user-interface/controls/).
- Microsoft, [CollectionView](https://learn.microsoft.com/dotnet/maui/user-interface/controls/collectionview/).
- Microsoft, [Shell navigation](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/navigation).
- Microsoft, [Improve app performance](https://learn.microsoft.com/dotnet/maui/deployment/performance), also about layouts.
- Microsoft, [What's new in .NET MAUI for .NET 11](https://learn.microsoft.com/dotnet/maui/whats-new/dotnet-11).

This lecture is based on the previous version by Roman Jašek.
