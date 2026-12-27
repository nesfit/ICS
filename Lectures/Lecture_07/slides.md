---
theme: ../_theme
title: Model-View-ViewModel
footer: ICS – Lecture 7 – Model-View-ViewModel
layout: cover
---

# Model-View-ViewModel

## How to write a screen that can be tested

Jan Pluskal

<!--
100 minutes, there is no exercise today. Break after the part about announcing a change.

When time runs out, skip the converter and the slide with generated code. Do not skip the errors from a service and async: phase 3 of the project stands on them.
-->

---

# Lecture Outline

1. A screen without a pattern
2. Who does what: view, view model, model
3. Data binding
4. Announcing a change
5. Commands
6. Lists
7. Async in the user interface
8. A view model and a service
9. More screens together
10. Tests and phase 3 of the project

<!--
We have a domain, a database and services. What is missing is the user.

Today is about the code behind a screen. What the screen looks like, controls and layouts, comes in the next two lectures about MAUI.
-->

---
layout: section
---

# A Screen without a Pattern

---

# Our example for today

<img src="./assets/img/screens.svg" alt="A list of ingredients with an error, and a form for a new ingredient with an error" class="max-h-74">

A list and a form. **Your project has the same pair**: the list of items to rent and the form of an item.

<!--
Two screens of CookBook, made simpler. We work with them the whole lecture.

Notice what a screen does apart from showing data: it reacts to clicks, shows errors and refreshes after a change.
-->

---
class: large-code
---

# How to write a screen: XAML

<<< ./assets/samples/App/CodeBehind/IngredientFormPage.xaml#form xml {all|1,5|2|3|4}

<div class="callout">
<v-switch at="1">
<template #0>MAUI describes a screen in <b>XAML</b>: XML in which an <b>element creates an object</b>.</template>
<template #1>A <b>layout</b>: it puts its content below each other.</template>
<template #2><b>Entry</b> is a text field. An <b>attribute sets a property</b> of the object, <code>x:Name</code> gives it a name for C#.</template>
<template #3><b>Label</b> shows text. For now it is empty.</template>
<template #4><b>Button</b>. After a click it calls the method <code>OnSaveClicked</code>.</template>
</v-switch>
</div>

<!--
You need only this much XAML today. It is not a new language with logic, it only creates objects and sets their properties.

[click] VerticalStackLayout is an object with children.

[click] Entry is for one line of text. We can find it from C# by its name.

[click] Label only shows text, the user can not change it.

[click] Clicked is an event from lecture 2. The attribute subscribes a method to it.
-->

---
class: large-code
---

# And the code behind it

<<< ./assets/samples/App/CodeBehind/IngredientFormPage.xaml.cs#clicked {all|3-7|9|10}

**What is wrong with it?**

<!--
Every page has a C# file, the code-behind. It works. Let students look for problems, at least three can be found.

[click] A rule of the domain, written for the second time. And Text can be null before the user types anything.

[click] The service returns a Result and nobody looks at it. Lemon exists already, the form closes and the user thinks it is saved.

[click] The page navigates by itself. In a test there is nowhere to go.
-->

---

# What is wrong with it

- The rule about the name is **written twice**: in the domain and in the click.
- The `Result` is **thrown away**. An error of the service is never shown.
- **It can not be tested** without the page: the values are in the controls.
- To know what the screen does, you have to know its controls. A change of the look can break the logic.

<div v-click class="callout">

We want the logic of a screen in a class that **does not know any controls**. This is the whole idea of MVVM.

</div>

<!--
Compare it with what students found. The second point is a real error, the others make the next change harder.

[click] An ordinary class with properties and methods. You can write such a class, and you can test it since lecture 4.
-->

---
layout: section
---

# Who Does What

---

# View, view model, model

<div class="grid grid-cols-[1fr_330px] gap-6 items-center">
<img src="./assets/img/mvvm.svg" alt="The view knows the view model, the view model knows the model. Changes are announced in the opposite direction.">
<div>

**View** shows the values and passes on clicks

**View model** holds the state of the screen and decides what happens

**Model** is everything below: services and their data

</div>
</div>

<!--
Go from the top down. Black arrows say who knows whom. The view knows its view model, the view model knows the service. Never the other way.

The red arrow is a message, not a reference: something has changed. The view model does not know who listens. We build the red arrow today.
-->

---

# Where does it belong?

| | View | View model | Service, domain |
|---|---|---|---|
| The name can not be empty | <span v-click="1"></span> | | <span v-click="1">✔</span> |
| An error is red | <span v-click="2">✔</span> | | |
| Which error is shown right now | | <span v-click="3">✔</span> | |
| Save is disabled while saving | | <span v-click="4">✔</span> | |
| The cursor is in the first field | <span v-click="5">✔</span> | | |
| A used ingredient can not be deleted | | | <span v-click="6">✔</span> |

<!--
Vote on each row before you click.

[click] A rule belongs to the domain. The view model may help the user earlier, but the domain decides.

[click] Colours are the look, so the view.

[click] The text of the error is the state of the screen.

[click] The view model knows whether saving is running. The view only draws the button grey.

[click] The focus is purely a thing of controls. Such code may be in the code-behind.

[click] The service has to ask the database, we wrote it in exercise 5.
-->

---

# MVVM in Clean Architecture

- The view and the view model are both in the **presentation** project.
- The view model calls **services from the application layer**, nothing below them.
- It gets **responses** and sends **requests**. No entity, no `DbContext`, no repository. It may create a **value object** for a request.
- The rules stay in the domain, so they hold for every screen, and also for a Web API.

<div v-click class="callout warning">

**MVVM is not an architecture of the application.** It only divides the top layer. You still need the other three.

</div>

<!--
"Model" in older articles means the whole business layer. For us it is the application layer and what it returns.

[click] A common mistake in projects: a view model that works with the database directly. Then the application has two layers instead of four.
-->

---

# Why is it worth it

| | Code-behind | MVVM |
|---|---|---|
| test of a click | start the application and click | call a method |
| new look | you may break the logic | the view model does not change |
| two people on one screen | conflicts in one file | one writes XAML, the other C# |
| amount of code | less | **more** |

For a window with one button MVVM is too much. For seven screens of the project it pays off.

<!--
Say the price as well: more files, and errors in binding are harder to find. We will see how to find them.

The same idea is in WPF, WinUI, Android or Vue. The names differ, the split is the same.
-->

---
layout: section
---

# Data Binding

---
class: large-code
---

# The first view model

<<< ./assets/samples/App/Plain/IngredientFormViewModel.cs#plain {all|3|5}

An ordinary class. It knows no page, no field, no button.

**How does the value get to the screen?**

<!--
Nothing from MAUI is here. This class could be tested right now.

[click] The state of the screen: what is written in the field.

[click] An action of the screen: empty the form.
-->

---

# Binding: a value of a control = a property

<<< ./assets/samples/App/Plain/IngredientFormPage.xaml#page xml {all|4|7|8|5}

<div class="callout">
<v-switch at="1">
<template #0>What is in <b>curly brackets</b> is not text, but an instruction for MAUI.</template>
<template #1>The page has its own class, as before.</template>
<template #2>The text of the field is <b>bound</b> to the property <code>Name</code>.</template>
<template #3>The label is bound to the same property.</template>
<template #4><code>x:DataType</code>: which class the bindings of this page belong to. The compiler can check them.</template>
</v-switch>
</div>

<!--
The addresses at the top are namespaces, like using in C#. The last one of them is ours. You copy them, you do not learn them.

[click] x:Class connects the XAML with a C# class.

[click] We no longer copy values by hand between the field and the class. Binding does it.

[click] Two controls can show one value.

[click] We come back to this line in a moment, it saves a lot of time.
-->

---
class: large-code
---

# Whose property is it? BindingContext

<<< ./assets/samples/App/Plain/IngredientFormPage.xaml.cs#context {all|3|6}

- Bindings of the page and of everything in it look at `BindingContext`.
- The view model comes through the constructor, as every other dependency (lecture&nbsp;4).

<div v-click="3" class="callout">

**This is all the code-behind usually contains.**

</div>

<!--
Text="{Binding Name}" says Name, but not whose. This is the answer.

[click] The page asks for its view model. The container creates both.

[click] One line connects the two sides. The controls inside the page take the context from their parent.

[click] When there is more code here, ask whether it works only with controls. If not, it belongs to the view model.
-->

---

# Directions of a binding

| Mode | Direction | Example |
|---|---|---|
| `OneWay` | view model → control | text of a `Label` |
| `TwoWay` | both directions | text of an `Entry` |
| `OneTime` | once, when the page is connected | a title that never changes |
| `OneWayToSource` | control → view model | rare |

- Every property of a control has its **default mode**, and it is usually the right one.
- When you need another: `{Binding Name, Mode=OneWay}`.

<!--
What the user can edit is TwoWay by default, what is only shown is OneWay.

You will write the mode by hand mainly for your own controls. Now a question about it.
-->

---
class: large-code
---

# What is on the screen?

```xml
<Entry Text="{Binding Name}" />
<Label Text="{Binding Name}" />
```

<<< ./assets/samples/App/Plain/IngredientFormViewModel.cs#plain {all|5}

The user can see **Lemon** in both controls. Then the code calls `Clear()`.

<div v-click="2" class="callout warning">

**Lemon, in both of them.** `Name` is empty, but nobody told the screen.

</div>

<!--
Vote: is the screen empty, or is there still Lemon?

[click] The property really changes, a test of the class would pass.

[click] The binding read the value when the page was created. An assignment into a property makes no noise, so MAUI has no way to find out. We need the red arrow.
-->

---

# A typo in a binding

```xml
<Label Text="{Binding Nam}" />
```

<div v-click="1" class="callout warning">

**No exception.** The label is just empty.

</div>

<div v-click="2">

With `x:DataType` the compiler at least warns you:

```text
warning MAUIG2045: Binding: Property "Nam" not found on "IngredientFormViewModel".
```

</div>

<div v-click="3">

- Write `x:DataType` on every page and in every `DataTemplate`.
- Turn warnings into errors: `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` in the project file.

</div>

<!--
What happens when the program starts? Let them guess.

[click] Nothing, and this is the worst answer. You look for the error in the view model, in the service, in the database.

[click] The name of the type is shortened here. Without x:DataType there is no warning either.

[click] The project gets this for free. When a control is empty, look at the warnings of the build first.
-->

---
layout: section
---

# Announcing a Change

---
class: large-code
---

# The event the screen listens to

```csharp
public interface INotifyPropertyChanged
{
    event PropertyChangedEventHandler? PropertyChanged;
}
```

1. A binding finds out that the view model has this interface and **subscribes** to the event.
2. The view model changes a property and **raises** the event with its name.
3. The binding reads the property again and redraws the control.

This is the **red arrow** in the diagram. The view model does not know who listens.

<!--
We saw the interface in lecture 2 with events. Then we did not say who subscribes. It is the binding.

It is the Observer pattern. One event for the whole class, the name of the property is inside as a text.
-->

---

# By hand

<<< ./assets/samples/App/Manual/IngredientFormViewModel.cs#manual {all|1,3|10|11|12}

<div class="callout">
<v-switch at="1">
<template #0>Now <code>Name</code> tells about its change. How many lines is it for one property?</template>
<template #1>The class <b>promises</b> to announce changes.</template>
<template #2><b>The same value</b> is not a change.</template>
<template #3><b>Store it</b>: <code>field</code> is the hidden field of the property.</template>
<template #4><b>Announce it</b>: the name of the property that has changed.</template>
</v-switch>
</div>

<!--
Write it once by hand so that you know what it does. Then never again.

[click] The interface and its event.

[click] Without this line two properties that change each other would never stop.

[click] The keyword field is from C# 14. In older code you will see a private variable.

[click] The order matters. The binding reads the property right now, so the new value must be there already.
-->

---
class: large-code
---

# The same thing, generated

<<< ./assets/samples/App/Generated/IngredientFormViewModel.cs#generated {all|3-4|1}

The package [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) contains a **code generator**: it writes the rest during compilation.

<div v-click="3" class="callout warning">

Forgotten `partial`? The generator can not add anything, and the build fails.

</div>

<!--
The same behaviour as on the last slide. The toolkit is from Microsoft, and it works with any user interface.

[click] The attribute on a partial property. We write the declaration, the generator writes get and set.

[click] ObservableObject already has the event and a method for raising it.

[click] We know partial from lecture 2: two parts of one class. In older projects the attribute is on a private field, this form is newer.
-->

---
class: large-code
---

# What does the title show?

<<< ./assets/samples/App/Generated/IngredientFormViewModel.cs#computed-wrong {all|6}

`<Label Text="{Binding Title}" />`, and the user types **Lemon**.

<div v-click="2" class="callout warning">

**New ingredient:** and nothing more. The change of `Name` was announced, the change of `Title` was not.

</div>

<!--
Vote: "New ingredient: Lemon", or "New ingredient:"?

[click] Title has no value of its own. It is computed whenever somebody reads it.

[click] And nobody reads it again. The binding of the title waits for the name Title. This is the most common error in MVVM, you will meet it.
-->

---
class: large-code
---

# A change of one property changes another

<<< ./assets/samples/App/Generated/IngredientFormViewModel.cs#computed {all|4}

**A computed property** = find everything it is computed from, and add the attribute there.

<!--
The only difference is one line.

[click] When Name changes, announce Title too. The attribute is on the source, not on the computed property. If the title used two properties, both would need it.
-->

---
layout: section
---

# Commands

---

# A click without a method in the page

Binding connects **properties**. A click is not a property, so what do we bind a button to?

```csharp
public interface ICommand
{
    void Execute(object? parameter);          // do it
    bool CanExecute(object? parameter);       // can it be done now?
    event EventHandler? CanExecuteChanged;    // ask me again
}
```

A **command** is an action as an object: what to do, and whether it is possible.

<!--
An object can be stored in a property, and a property can be bound.

The button calls the first two methods and listens to the event. When CanExecute returns false, the button is grey by itself.
-->

---
class: large-code
---

# RelayCommand: a command from a method

```csharp {all|1|2}
[RelayCommand]
private void Clear() => Name = "";
```

The generator creates the property **`ClearCommand`**:

```xml {all}{at:3}
<Button Text="Clear" Command="{Binding ClearCommand}" />
```

<div v-click="3" class="callout">

`Clear` → `ClearCommand`, and `SaveAsync` → `SaveCommand`. **`Async` is left out**, the binding must use the generated name.

</div>

<!--
Nobody writes a class for each command by hand.

[click] The attribute from the same toolkit.

[click] The method can be private, only the command is visible from outside.

[click] A typical question in projects: why does my button do nothing. Because of SaveAsyncCommand in the XAML.
-->

---
class: large-code
---

# When is Save possible?

<<< ./assets/samples/App/Final/IngredientFormViewModel.cs#name {all|5|2}

```csharp
[RelayCommand(CanExecute = nameof(CanSave))]
```

<div class="callout">
<v-switch at="1">
<template #0>The button should be grey until there is a name.</template>
<template #1>A <b>condition</b> for the command.</template>
<template #2>The button <b>does not ask all the time</b>. After a change of <code>Name</code> tell it to ask again.</template>
</v-switch>
</div>

<!--
A grey button is better than an error after the click.

[click] An ordinary method that returns bool. We give its name to the command.

[click] What happens without this attribute? The button asks once, gets no, and stays grey forever. The same trap as with the computed property.
-->

---

# Is it not a rule written twice?

`CanSave` checks an empty name, and the domain checks it too.

| | View model | Domain |
|---|---|---|
| Why | to help the user **earlier** | so that the data are **always** correct |
| When it is missing | a less comfortable form | wrong data |

- **The domain decides.** The view model may only guess ahead.
- Repeat only simple checks: filled in, a number, a date from – to.
- Everything else, let the service answer and show its error.

<!--
Compare it with the beginning, where the rule was in the click as well. The difference: there nobody looked at the answer of the service.

"The item is free in this period" does not belong to CanSave. It needs a database, and it can change before the click.
-->

---
class: large-code
---

# A command with a parameter

<<< ./assets/samples/App/Final/IngredientListViewModel.cs#delete {all|2|4-5|7-8}

The parameter comes from the button of the row: `CommandParameter="{Binding Id}"`.

<!--
In a list there is one command for all rows. Which one? The row sends its id.

[click] The type of the parameter is checked, there is no object as in ICommand.

[click] The service decides whether it can be deleted. Its error becomes the state of the screen. After a success the old error disappears.

[click] After a success load the list again. The simplest way, and it is always correct.
-->

---
layout: section
---

# Lists

---
class: large-code
---

# How many rows are on the screen?

```csharp {all|3-4}
public List<string> Names { get; } = ["Lemon"];

[RelayCommand]
private void Add() => Names.Add("Salt");
```

The page shows `Names` in a list, and the user clicks **Add**.

<div v-click="2" class="callout warning">

**One.** `Names` is still the same object, only its content has changed. `List` does not announce it.

</div>

<!--
Vote: one, or two?

[click] There are two items in the list for sure.

[click] And would [ObservableProperty] help? No. It announces an assignment to Names, and nothing has been assigned.
-->

---
class: large-code
---

# ObservableCollection

```csharp
public ObservableCollection<string> Names { get; } = ["Lemon"];
```

It has the same methods as `List`, and an event `CollectionChanged`: added, removed, replaced, moved.

| What changes | What announces it |
|---|---|
| a new value of the property | `[ObservableProperty]` |
| an item is added or removed | `ObservableCollection` |
| <span v-click="1">a property **inside** an item</span> | <span v-click="1">the item itself, by `[ObservableProperty]`</span> |

<!--
Only one type is different. The property has no set. We always change the content of one collection, so nobody can lose the subscription.

[click] The third row surprises people: you rename an item and the row does not change. Our items are records that never change, so we replace the whole row.
-->

---

# A list in XAML

<<< ./assets/samples/App/Final/IngredientListPage.xaml#list xml {all|1|3|4-5}

<div class="callout">
<v-switch at="1">
<template #0>What to show, and how <b>one row</b> looks.</template>
<template #1><b>Which items.</b> For long lists use <code>CollectionView</code>, it draws only visible rows (lecture 8).</template>
<template #2><b>A template for one item.</b> Inside, the binding context is the item, not the page, so it has its own <code>x:DataType</code>.</template>
<template #3>Properties <b>of the item</b>. The second one uses a converter, see the next slide.</template>
</v-switch>
</div>

<!--
The page does not know how many rows there will be. It gives a pattern, and MAUI repeats it for every item.

[click] The collection of the view model.

[click] A change of the context: here Name is the name of an ingredient. A button that calls a command of the page has to say so explicitly, we do it in the lecture about MAUI.

[click] What has no recipe is grey.
-->

---

# Converter: from a value to its look

The view model knows the **number of recipes**. That unused ingredients are grey is a matter of the look.

<<< ./assets/samples/App/Final/RecipeCountToColorConverter.cs#converter {all|3-4|6-7}

The converter gets a name in the resources of the page, and a binding uses it:

<<< ./assets/samples/App/Final/IngredientListPage.xaml#resources xml

```xml
TextColor="{Binding RecipeCount, Converter={StaticResource RecipeCountToColor}}"
```

<!--
A colour in the view model would mean that the view model knows controls. So we put a small class between them.

[click] From the view model to the control: a number goes in, a colour comes out.

[click] The opposite direction is needed only for TwoWay. Nobody edits a colour here.

StaticResource means: find an object with this key. More about resources in lecture 9, together with black text on a dark background.

When is a computed property enough? When the result is not about the look, for example "is there any error".
-->

---
layout: section
---

# Async in the User Interface

---

# Why does a window freeze?

<img src="./assets/img/ui-thread.svg" alt="Without await nothing else runs on the thread until the result comes. With await the thread redraws and reacts to clicks in the meantime.">

A window has **one thread** for everything: clicks, drawing, animations. It takes them from a queue, **one after another**.

<!--
Everybody knows "the application is not responding". This is what it means.

The upper line: the click asked the database and waits. The window can not even redraw itself. The lower line: await returns the thread to the queue. When the result is ready, the rest of the method is put in the queue too.

What a thread is, and how to compute something long, comes in lecture 10. Today we only need not to block this one.
-->

---
class: large-code
---

# Loading data

<<< ./assets/samples/App/Final/IngredientListViewModel.cs#load {all|4|6|8-10}

<div class="callout">
<v-switch at="1">
<template #0>What does the user see while the data are loading?</template>
<template #1>The command is <b>async Task</b>, the generator takes care of the rest.</template>
<template #2>Here the thread is <b>free</b>. The user still sees the old list.</template>
<template #3>After <code>await</code> we are <b>back on the UI thread</b>, so we can change what is on the screen.</template>
</v-switch>
</div>

<!--
The most common method in the whole project: load and show.

[click] No special code for the async version.

[click] Load first, clear the list after that. The other way round the list would blink, and two loads could mix.

[click] A change of a collection from another thread ends with an exception on some platforms. After await you do not have to think about it. The last line, _isStale, is for later, when we have more screens.
-->

---

# The user clicks twice

<<< ./assets/samples/App/Final/IngredientListPage.xaml#loading xml {all|2|1}

- While an async command runs, it **can not be executed again**. The button is grey.
- `IsRunning` says whether it is running. The view model needs no variable `isLoading`.

<div v-click="3" class="callout">

Without a command, two quick clicks on **Save** call the service twice.

</div>

<!--
What does the first slide of code do after a double click? It calls the service twice. The second call returns an error that nobody reads, and the page tries to go back twice.

[click] The command turns the button off by itself. No line of ours.

[click] A command is an object with properties, so we can bind to them.

[click] We get protection from a double click for free. Only for async commands that return Task.
-->

---
class: large-code
---

# Where does the exception go?

```csharp {all|1,4|9-10}
private async void SaveVoid()
{
    await Task.Delay(100);
    throw new InvalidOperationException("Not saved.");
}

private void OnClicked()
{
    try { SaveVoid(); }
    catch (InvalidOperationException) { ShowError(); }
}
```

<div v-click="3" class="callout warning">

**Past the `catch`, and the application ends.** `SaveVoid` returned at its first `await`, so there was nobody left to catch it.

</div>

<!--
Vote: does the user see the error?

[click] Notice void instead of Task.

[click] There is try and catch around the call.

[click] Nobody can wait for async void, so nobody gets its exception. Write async Task. The only exception are event handlers, their shape is given, for example OnAppearing.
-->

---

# Two kinds of failure

| | Expected | Unexpected |
|---|---|---|
| Example | the name exists, the item is lent | the disk is full, the file of the database is locked |
| How it comes | `Result` | an exception |
| What to do | show `Error.Message` | catch it in the command, show a general message, write it to a log |

<div v-click class="callout warning">

An exception that leaves a command **ends the application**, also with `[RelayCommand]`.

</div>

<!--
We know the left column from lecture 3. The right one is new: in a service we let exceptions pass, but above a view model there is nobody else.

[click] The assignment says the application must not crash. Do not catch everything everywhere, one place for all commands is enough.
-->

---
class: large-code
---

# One place for exceptions

<<< ./assets/samples/App/Safe/ViewModelBase.cs#run {all|6|8-12}

<div v-click="3">

It is in the **base class**. Every command puts its work inside:
`RunSafelyAsync(async () => { … })`

</div>

<!--
You need this in the project once, and then every screen has it.

[click] The operation comes as a function. Nothing is wrong, so we clear the old message.

[click] Anything unexpected ends here. The log has everything for a programmer, the user gets a sentence they understand. Never show them the text of the exception.

[click] The body of the command is a lambda, look at the class Safe/IngredientListViewModel in the sample. An expected failure still comes as a Result, this is only for the rest.
-->

---
layout: section
---

# A View Model and a Service

---
class: large-code
---

# Saving, this time properly

<<< ./assets/samples/App/Final/IngredientFormViewModel.cs#save {all|1|4|5-9|11|12}

<!--
Compare it with the method from the beginning. It has almost the same length.

[click] Only when the name is filled in, and never twice at the same time.

[click] A request to the service. No rules, no database here.

[click] A failure: show it and stay on the page, so that the user does not lose what is written.

[click] Tell the others that there is something new. We come to it in a while.

[click] Go back. But not through a page, through an interface.
-->

---
class: large-code
---

# And its view

<<< ./assets/samples/App/Final/IngredientFormPage.xaml#form xml {all|2|3|4}

- No `Clicked`, no code in the page.
- `x:Name` is here only for a test, the view model does not use it.

<!--
What we started with, only values and events are replaced by bindings.

[click] TwoWay by default: typing changes Name, and Name wakes up the button.

[click] Empty while there is no error. The message is from the domain or the service, we did not write it again.

[click] The button knows by itself when it is grey.
-->

---

# An error the user understands

| Instead of | write |
|---|---|
| `Ingredients.IsUsed` | Lemon is used in recipes: 2. |
| Error while saving | Ingredient Lemon already exists. |
| Object reference not set to an instance… | The ingredient could not be loaded. Try it again. |

- **What happened**, and if possible **what to do about it**.
- Next to the form, or in a dialog. Not only in the console.
- The form keeps its values.

Phase 3 has **5 points** for validation and errors.

<!--
Error has a code and a message. The code is for programs and for translations, the message for people.

In CookBook errors are shown by a dialog through IAlertService. Both ways are fine, for a form a text next to it is nicer.
-->

---

# What not to do in a view model

- `new CookBookDbContext()`, or a repository in the constructor: skips the application layer.
- `Shell.Current.DisplayAlertAsync(...)`: the view model knows a page and can not be tested.
- A property of type `Color`, `Button`, `ImageSource`: the look belongs to the view.
- An **entity** in a property for binding: the form changes it past the domain, or can not change it at all.
- A service result that nobody looks at: `await service.CreateAsync(...)` without `var result =`.

<!--
All of these are from student projects. Go through them quickly, we look for these when we grade phase 3.

The last one is the most common and the least visible. The application works, it only sometimes does not save.
-->

---
layout: section
---

# More Screens Together

---

# The form has saved. Who tells the list?

<img src="./assets/img/messenger.svg" alt="The form sends a message to the messenger, which passes it to all view models that have subscribed" class="max-h-58">

- The form does not know the list. There may be more lists, or none.
- **Messenger**: one sends, everybody who subscribed receives.
- It is an event whose source and listener **do not know each other**.

<!--
The form could have a reference to the list. Then the detail, then the list of recipes, and soon everybody knows everybody.

Messenger is in the same toolkit. Older books call it an event aggregator.
-->

---
class: dense
---

# Sending and receiving

<<< ./assets/samples/App/Final/Messages.cs#message

```csharp
messenger.Send(new IngredientsChangedMessage());      // the form
```

<<< ./assets/samples/App/Final/IngredientListViewModel.cs#subscribe {all|6|9|11-15}

<!--
A message is an ordinary record. The name says what happened, not what somebody should do.

[click] The list subscribes to the messages for which it implements IRecipient. The messenger holds it only weakly, so it does not keep old pages in memory.

[click] It only remembers that its data are old. The page is not visible at the moment.

[click] When the user comes back, it loads. And when nothing has changed, it does not ask the database again.
-->

---
class: large-code
---

# When does the page appear?

<<< ./assets/samples/App/Final/IngredientListPage.xaml.cs#appearing {all|1|4}

- A constructor can not be `async`, so do not load data there.
- MAUI calls `OnAppearing` **every time** the page is shown, also after a return from the form.

In CookBook this is in a common parent of all pages.

<!--
Two lines of the code-behind that really belong there.

[click] The only place for async void: MAUI defines the method, it is an event handler. No logic here, only a call.

[click] The view model decides whether to load. So we can test it without a page.
-->

---
class: large-code
---

# Navigation behind an interface

<<< ./assets/samples/App/Final/Messages.cs#navigation

<<< ./assets/samples/App/Final/NavigationService.cs#shell {all|3|5}

- The view model says **where**, not how. In a test there is a substitute.
- The same for everything that needs a window: dialogs, choosing a file, clipboard.

<!--
Shell is the navigation in MAUI, and it exists only in a running application. CookBook has the same service, it only also passes parameters and keeps the list of addresses. We come to both in lecture 8.

[click] A page has an address, similar to a web.

[click] Two dots: one page back, as in a file system.
-->

---

# The whole way of one click

1. **View**: the user types *Lemon*. Binding writes it to `Name`.
2. **View model**: `Name` announces the change, `SaveCommand` becomes possible.
3. **View**: a click executes the command. The button is grey.
4. **View model**: calls the service and waits, the window lives.
5. **Service and domain**: check the rules and save.
6. **View model**: a failure → `ErrorMessage`. A success → a message and back.
7. **View**: the list appears, loads, and *Lemon* is there.

**No step knows the controls of the page**, except for the page itself.

<!--
The same journey as in lecture 3, now with the upper part in detail. Let a student tell it, and only correct.

Ask at step 6: where is the text of the error from?
-->

---
layout: section
---

# Tests and Phase 3

---
class: large-code
---

# A click in a test

<<< ./assets/samples/Tests/IngredientFormTests.cs#save-failure {all|4-6|8|10-11}

<div class="callout">
<v-switch at="1">
<template #0>No window, no clicking. It runs in milliseconds, also in CI on Linux.</template>
<template #1><b>Prepare:</b> Lemon is in the list, the user types Lemon again.</template>
<template #2><b>Click.</b> <code>ExecuteAsync</code> can be awaited, <code>Execute</code> can not.</template>
<template #3><b>What the user sees</b>, and that the form stayed open.</template>
</v-switch>
</div>

<!--
What we could not do at the beginning. This is exactly the error that the first version of the page had.

[click] Set the property as the binding would do.

[click] The command instead of a finger.

[click] The substitute for navigation from NSubstitute, we know it from lecture 4.
-->

---
class: large-code
---

# Two screens in one test

<<< ./assets/samples/Tests/IngredientListTests.cs#message {all|4-5|7-9|10|12}

<!--
Navigation, message, loading: three things together, and still without a window.

[click] The user opens the list, it is empty.

[click] Adds an ingredient in the form.

[click] Returns to the list.

[click] And the new ingredient is there. When somebody forgets to send the message, this test fails.
-->

---

# What to test in a view model

**Yes**

- An error of a service reaches the user.
- A command is possible exactly when it should be.
- After saving, the list is up to date.

**No**

- That `[ObservableProperty]` works. The toolkit has its own tests.
- Rules of the domain once more. They have tests in the domain.
- Colours and positions.

In the project these tests are **bonus points**. In CookBook see `CookBook.Presentation.MauiApp.IntegrationTests`.

<!--
A few tests of view models are enough. They pay off where something decides or where several things meet.

The tests in CookBook use a real SQLite database in memory instead of substitutes, everything from the view model down is real.
-->

---

# For phase 3

| Requirement of the assignment | From today |
|---|---|
| MVVM and data binding | `[ObservableProperty]`, `[RelayCommand]`, `x:DataType` |
| view models call only the application layer | services in the constructor |
| a broken rule → an understandable message | `Result` → `ErrorMessage` |
| does not crash and does not freeze | `async Task`, `await`, one place for exceptions |
| changes from another instance after refresh | `LoadCommand`, not a list kept in memory |

**View models and binding: 10 points.** Seven screens, five people: start with one screen from the database to the window, then divide the rest.

<!--
Phase 2 is due on 11 April, phase 3 on 16 May. You can write view models before the lectures about MAUI, they need no window.

One finished screen shows the whole team how the others should look. Dividing by layers does not work, everyone has to understand all of them at the defence.
-->

---

# What to remember

- The view shows, the view model decides, the service and the domain hold the rules.
- The view knows the view model. **Never the other way round.**
- A binding waits for an announcement: `[ObservableProperty]`, `ObservableCollection`.
- A computed property and a command have to be woken up too.
- `async Task`, never `async void`, except for event handlers.
- Every `Result` of a service has to reach the user.

> When you can test a screen without a window, it is written well.

**Next time:** MAUI, how the screen looks and how to go from one to another.

<!--
The quotation is a simple test for your own code: can I call this in a test?

There is no exercise today. The complete code with tests is in the folder of the lecture. Next Monday is Easter, we meet on 5 April.
-->

---
layout: section
---

# For Self-Study

---

# Check your understanding

1. What does a view know about its view model, and what does a view model know about its view?
2. A property has changed, the screen has not. Name three possible causes.
3. Why does `[ObservableProperty]` on a `List` not help when an item is added?
4. A button stays grey even when the form is filled in. What is missing?
5. What is the name of the command generated from `DeleteAsync`?
6. The name is checked both in `CanSave` and in the domain. Which check can you delete?
7. Why does a window freeze, and what does `await` change about it?
8. Why does `try` around a call of an `async void` method not help?
9. Why does the view model use `INavigationService` and not `Shell`?
10. When do you write a converter, and when a computed property?

---
class: large-code
---

# What has been generated

```csharp {all|6|8|9|10}
public partial string Name
{
    get => field;
    set
    {
        if (!EqualityComparer<string>.Default.Equals(field, value))
        {
            field = value;
            OnNameChanged(value);
            OnPropertyChanged("Name");
        }
    }
}
```

No magic. In the editor press **F12** on the property and you can read it.

<!--
Shortened: the real code has a few more calls of the same kind.

[click] The same check as ours.

[click] Store.

[click] An empty partial method. Write its body when you want to do something after a change, for example search again.

[click] Announce. The same four steps as by hand.
-->

---

# Announcing a change: check

A `Label` is bound to `Name`. Is it redrawn?

| | |
|---|---|
| `[ObservableProperty]`, a new value is assigned | <span v-click="1">**yes**</span> |
| `{ get; set; }`, a new value is assigned | <span v-click="2">**no**, nobody announced it</span> |
| `[ObservableProperty]`, the same value is assigned | <span v-click="3">**no**, and it is not needed</span> |
| `{ get; } = "Salt"`, it never changes | <span v-click="4">shown once, **that is enough**</span> |

<!--
A short repetition: say the answer first, then click.

[click] The usual case.

[click] The first trap of today.

[click] Equal value, no event.

[click] Not everything has to be observable. What does not change while the page is open can be an ordinary property.
-->

---

# Run the code of this lecture

The folder [`Lectures/Lecture_07/assets/samples`](https://github.com/nesfit/ICS/tree/master/Lectures/Lecture_07/assets/samples) contains every version of the form, the list and their tests:

```sh
dotnet test Lecture07.slnx
```

It needs neither Windows nor a window: the pages are really created, only not drawn. Try to break it:

1. Remove `[NotifyPropertyChangedFor]` from `TitleViewModel`. Which test fails?
2. Replace `ObservableCollection` by `List` in `IngredientListViewModel`.
3. Delete `messenger.Send` from the form.
4. Write a typo into a binding in `Final/IngredientFormPage.xaml` and look at the output of the build.

---

# SQLite and the UI thread

`await context.Recipes.ToListAsync()` does not block the window. **With SQLite it is not completely true.**

- SQLite is a file, not a server. Its driver has no real asynchronous reading, so the async methods [do the work immediately](https://learn.microsoft.com/dotnet/standard/data/sqlite/async), on the thread that called them.
- With an index, a filter and pages a query takes a few milliseconds, and nobody notices.
- Write `await` anyway: the code stays correct with another database.
- A really long query can be moved to another thread by `Task.Run`. More in lecture 10.

---

# One DbContext, two operations

A `DbContext` can do only one thing at a time:

> A second operation was started on this context instance before a previous operation completed.

**Do not start two loads at once**, and do not forget `await`. In MAUI all pages share one context, the solution is in lecture 9.

---
class: large-code
---

# ObservableRecipient

In CookBook view models inherit from `ObservableRecipient` through `ViewModelBase`. Simplified:

```csharp
public partial class IngredientListViewModel
    : ObservableRecipient, IRecipient<IngredientEditMessage>
{
    public void Receive(IngredientEditMessage message) => ...
}
```

- It is an `ObservableObject` with a messenger inside.
- After `IsActive = true` it subscribes to all messages for which it has `IRecipient<T>`, after `false` it unsubscribes.
- It does the same as `messenger.RegisterAll(this)`. For one type of message, `Register(this)` from our example is enough.

---
class: dense
---

# Messenger and MediatR

Both have `Send`, but each solves something else:

| | **Messenger** | **MediatR** |
|---|---|---|
| Where | between view models that are open | between the screen and the application layer |
| What it sends | "the ingredients have changed" | commands, queries and domain events |
| Who receives it | an object that already exists | a handler created by the DI container |
| In CookBook | versions 2 and 3 | only `3-clean` |

- MediatR **does not reach an open screen**: it would create a new view model for the message.
- Messenger does not replace a service: it returns no `Result`.
- In the project the messenger is enough. MediatR is **optional**, see lecture 6.


---

# Other names you will meet

| Name | What it is |
|---|---|
| **MVC** | a controller receives a request and chooses a view, typically on the web |
| **MVP** | a presenter calls methods of the view through an interface, without binding |
| **MVU** | the screen is a function of the state, for example React, Elm |
| **Fody.PropertyChanged** | an older way to generate notifications, it changes the finished assembly |
| **Prism**, **ReactiveUI** | other libraries for MVVM |

A command as an object is also a pattern on its own: **Command**. It can be stored, put in a queue, or undone. More about patterns in lecture 12.

---
class: dense
---

# References and further reading

- Microsoft, [MVVM Toolkit](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/), attributes, commands and messenger.
- Microsoft, [Data binding in MAUI](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/) and [Compiled bindings](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/compiled-bindings).
- Microsoft, [Enterprise Application Patterns Using .NET MAUI](https://learn.microsoft.com/dotnet/architecture/maui/), a free book about MVVM, navigation and tests.
- Microsoft, [Value converters](https://learn.microsoft.com/dotnet/maui/fundamentals/data-binding/converters), ready-made ones are in the [MAUI Community Toolkit](https://learn.microsoft.com/dotnet/communitytoolkit/maui/converters/).
- Microsoft, [Async limitations of SQLite](https://learn.microsoft.com/dotnet/standard/data/sqlite/async).
- Martin Fowler, [Presentation Model](https://martinfowler.com/eaaDev/PresentationModel.html), the idea MVVM comes from.

This lecture is based on the previous version by Michal Mrnuštík.
