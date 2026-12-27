---
theme: ../_theme
title: Design patterns
footer: ICS – Lecture 12 – Design patterns
layout: cover
---

# Design Patterns

## Names for things you already use

Jan Pluskal, Martin Dybal

<!--
110 minutes. Break before the patterns of behavior.

When time runs out, skip Abstract Factory and Visitor. Do not skip Decorator, Strategy and the last part about patterns you should not use.
-->

---

# Lecture Outline

1. What a pattern is
2. Creating objects
3. Composing objects
4. Behavior of objects
5. When not to use a pattern

<!--
The last lecture. There is almost nothing new in it, and that is good news: you have already written most of these patterns, only you do not know all the names. A few of them you heard in lecture 4, today come the others.

For every pattern we ask the same: what is the problem, how does the code look, where have you seen it, and when not to use it.
-->

---
layout: section
---

# What a Pattern Is

---

# Where they come from

> Each pattern describes a **problem** which occurs over and over again in our environment, and then describes the **core of the solution** to that problem, in such a way that you can use this solution a million times over, without ever doing it the same way twice.
>
> Christopher Alexander, architect of **buildings**, 1977

<v-clicks>

- **1994:** four authors, 23 patterns: *Design Patterns: Elements of Reusable Object-Oriented Software*.
- They are called the **Gang of Four**, so the patterns are **GoF**.
- **2002:** Martin Fowler, patterns for applications with a database. Repository and Unit of Work come from there.

</v-clicks>

<!--
He wrote about houses, windows and streets. Programmers borrowed the idea.

[click] The examples in the book are in C++ and Smalltalk. Java was a year away, C# eight years.

[click] In articles and at job interviews you will meet the shortcut GoF.

[click] You have used his patterns since lecture 5.
-->

---

# What belongs to a pattern

| | For example |
|---|---|
| **Name** | Decorator |
| **Problem** | I want to add behavior and not change the class |
| **Solution** | a class with the same interface that contains the original |
| **Consequences** | more small classes, their order matters |

<v-click>

A pattern is **not a library and not a piece of code to copy**. Every time you write it a little differently.

</v-click>

<div v-click class="callout">

"Put a decorator around it" is one sentence. Without the name it is five minutes at a whiteboard.

</div>

<!--
Four parts. People remember the third one and forget the second and the fourth, and that is how patterns get to places where they do not belong.

[click] That is why we look at different examples, not at one correct template.

[click] The name is the main advantage. You understand each other in a team and in a code review.
-->

---
class: dense
---

# Patterns from the previous lectures

| Pattern | What it does | Lecture |
|---|---|---|
| **MVVM**, on the web **MVC** | separates the look of a screen from its behavior | 7 |
| **Repository** | looks like a collection, hides the database | 3, 5 |
| **Unit of Work** | saves all changes at once: `DbContext.SaveChanges` | 5 |
| **Identity Map** | one row is one object: change tracker in `DbContext` | 5 |
| **Data Mapper** | moves data between tables and objects: Entity Framework | 5 |
| **Dependency Injection** | an object receives what it needs | 4 |

They are patterns too, only **not from the GoF book**. Today we do not return to them.

<!--
The whole architecture of your project is made of patterns. This table is for repeating before the defence, we go on to the smaller ones.
-->

---

# Three groups

| | Question | Patterns today |
|---|---|---|
| **Creational** | who creates the object, and which one? | Factory Method, Abstract Factory, Builder, Singleton |
| **Structural** | how do we put objects together? | Adapter, Facade, Decorator, Proxy, Composite |
| **Behavioral** | who does what, and who knows whom? | Strategy, State, Command, Observer, Mediator, Chain of Responsibility, Template Method, Iterator, Visitor |

The other five are in the self-study part.

<!--
The book divides them like this. The second column is more useful than the names: when you have such a question, look into that group.
-->

---
layout: section
---

# Creating Objects

---

# What is wrong with `new`?

```csharp {all|3}
public string Run(Recipe recipe)
{
    var exporter = new MarkdownExporter();
    return exporter.Export(recipe);
}
```

<div class="callout">
<v-switch at="1">
<template #0>A method that exports a recipe. How do you add an export to plain text?</template>
<template #1>The method uses an exporter, and also <b>decides which one</b>. We have to change it for every new format.</template>
<template #2>The method uses an exporter, and also <b>decides which one</b>. We have to change it for every new format.</template>
</v-switch>
</div>

<div v-click="2">

There is nothing wrong with `new List<int>()` or `new Recipe(...)`. The problem appears when **somebody else should decide**.

</div>

<!--
Nothing is wrong with it, until somebody wants another format.

[click] Two responsibilities in one method: from lecture 4, S and also O from SOLID.

[click] Do not replace every new by a factory. Data and collections are created directly.
-->

---

# Factory Method

<<< ./assets/samples/Patterns/FactoryMethod.cs#parent {all|5-6|9}

<<< ./assets/samples/Patterns/FactoryMethod.cs#child {all|all|all|3}{at:1}

<div class="callout">
<v-switch at="1">
<template #0>The parent knows <b>what to do</b> with an exporter. It does not know which one it is.</template>
<template #1>It asks for it and uses it through the interface.</template>
<template #2>A method that creates an object, and a child has to write it.</template>
<template #3>The child <b>decides which class is created</b>. The parent does not change.</template>
</v-switch>
</div>

<!--
This is the version from the book: with inheritance.

[click] CreateExporter returns an interface.

[click] It is protected and abstract. Nobody outside calls it.

[click] A new format is a new child, one line of code.
-->

---
class: dense
---

# A factory without inheritance

What you will meet much more often is a **static method instead of a constructor**:

```csharp
public static Result<Recipe> Create(RecipeName name, …)     // CookBook, lecture 3
{
    if (ingredients.Count == 0)
        return Result.Failure<Recipe>(…);  …
}
```

| A constructor | A static method |
|---|---|
| always returns a new object, or throws | can return an error, `null` or an existing object |
| has the name of the class | has a name: `TimeSpan.FromMinutes(5)` |
| can not be `async` | `await File.ReadAllTextAsync(…)` |

<div v-click class="callout">

People call **both** of them a factory method. When it matters, ask which one is meant.

</div>

<!--
You know this one from CookBook. A recipe without ingredients can not be created, and the caller learns why.

[click] In the book it is only the one with a child. In a conversation it is usually this one, and we called it so in lecture 4 as well.
-->

---

# Abstract Factory

One object creates **more things that belong together**:

<<< ./assets/samples/Tests/Creating.cs#abstract-factory {all|1|3,7|10}

<div class="callout">
<v-switch at="1">
<template #0>Which database does this method use?</template>
<template #1>We can not see it. It is decided by the one who gives us the factory: <code>SqliteFactory.Instance</code>.</template>
<template #2>A connection and a command <b>of the same database</b>. A command for PostgreSQL does not get here by mistake.</template>
<template #3>The rest works with the common parent classes.</template>
</v-switch>
</div>

<!--
This is a real class from .NET, a part of ADO.NET. Entity Framework uses its connections and commands too.

[click] For PostgreSQL the call would have NpgsqlFactory, and the address of the database would change with it. The code around stays.

[click] That is the difference from a factory method: a whole family, not one object.

[click] When you need only one kind of object, you do not need this pattern.
-->

---

# Builder

<<< ./assets/samples/Patterns/Builder.cs#builder {all|3-5|7-9|11}

<div class="callout">
<v-switch at="1">
<template #0>An object that is put together <b>step by step</b>.</template>
<template #1>It remembers the parts, and has reasonable default values.</template>
<template #2>Every method changes one thing and <b>returns the builder</b>, so the calls can be chained.</template>
<template #3>At the end it creates the finished object. It does not have to be possible to change it.</template>
</v-switch>
</div>

<!--
Imagine a constructor with twelve parameters and nine of them the same in every test.

[click] When a test does not care about the time, thirty minutes are there.

[click] This style is called a fluent interface.

[click] The recipe is a record, the builder is the only place where it is unfinished.
-->

---

# Where you have seen a builder

<<< ./assets/samples/Tests/Creating.cs#builder-use {all}

```csharp
var builder = MauiApp.CreateBuilder();       // lecture 8
builder.UseMauiApp<App>();
builder.Services.AddSingleton<AppShell>();
var app = builder.Build();
```

- `StringBuilder`, `modelBuilder.Entity<Recipe>()`, `WebApplication.CreateBuilder(args)`.
- **In tests:** the test says only what matters in it.

<div v-click class="callout">

For a few properties **C# has a simpler way**: named parameters, `required` and `init`.

</div>

<!--
In a test we can see that it is about two ingredients. The time is not important, so it is not there.

[click] new Recipe with name colon and minutes colon. Write a builder when the steps have their logic, or when the same preparation is repeated in many tests.
-->

---

# Singleton

<<< ./assets/samples/Patterns/Singleton.cs#classic {all|5|3}

<div class="callout">
<v-switch at="1">
<template #0>There is only <b>one object</b> in the whole program, and everybody can get to it.</template>
<template #1>Nobody else can create it.</template>
<template #2>.NET creates it once, before the first use, also when more threads ask at the same time.</template>
<template #3>.NET creates it once, before the first use, also when more threads ask at the same time.</template>
</v-switch>
</div>

<div v-click="3">

**Question:** test A sets `Language = "cs"`. Test B expects English. What happens?

</div>

<!--
The most famous pattern, and today the one with the worst reputation.

[click] A private constructor.

[click] A static property with a value. You do not need any lock from lecture 10, the runtime takes care of it.

[click] It depends on the order. Alone each of them passes, together sometimes not. We saw exactly this in lecture 4 with shared data.
-->

---

# Singleton today

| | `Settings.Instance` | `services.AddSingleton<Settings>()` |
|---|---|---|
| How many | one in a process | one in a **container** |
| Who knows it | **every class**, you can not see it from outside | a class that asks in its constructor |
| In a test | shared by all tests | every test has its own |
| Replacement | not possible | `Substitute.For<ISettings>()` |

<div v-click class="callout">

**One object is fine. A global variable is not.** Leave the number of objects to the container.

</div>

<!--
Compare the second row. A hidden dependency is worse than a long constructor.

[click] So the class is an ordinary one, and it does not know how many of it there are. The rule from lecture 9 applies: a singleton must not hold anything that lives shorter.
-->

---
layout: section
---

# Composing Objects

---

# Adapter

<img src="./assets/img/adapter.svg" alt="The application needs the interface IScale with grams. ScaleAdapter implements it and calls AmericanScale, which returns ounces." class="max-h-90">

<!--
The application thinks in grams. The scale from a library measures in ounces and we can not change it.

You know adapters from travelling: the plug does not fit the socket, and you do not rebuild the hotel.
-->

---

# Adapter in code

<<< ./assets/samples/Patterns/Adapter.cs#library {all}

<<< ./assets/samples/Patterns/Adapter.cs#adapter {all|1-4|6|8}{at:1}

<div class="callout">
<v-switch at="1">
<template #0>Above a foreign class, below our code.</template>
<template #1>The interface is <b>ours</b>: it says what the application needs, not what the library can do.</template>
<template #2>The adapter receives the foreign object.</template>
<template #3>And translates. All the knowledge about ounces is on one line.</template>
</v-switch>
</div>

<!--
One class translates between two worlds.

[click] This is the D from SOLID. Our application depends only on our interface, and only the adapter knows the library.

[click] It implements our interface and contains the other object.

[click] When the library changes, we change one class.
-->

---

# CookBook: an adapter for e-mails

```csharp {all|1|3-4|6-7|9}
public async Task SendEmailAsync(string to, string from, string subject, string body)
{
    using var client = new MailKit.Net.Smtp.SmtpClient();
    await client.ConnectAsync(hostname, port, false);

    var message = new MimeMessage();
    message.To.Add(new MailboxAddress(to, to));

    await client.SendAsync(message);
}
```

<CodeSource name="L12/email-sender"> (shortened)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0>The class <code>MimeKitEmailSender</code> from the version <code>3-clean</code>.</template>
<template #1>A method of <b>our</b> interface <code>IEmailSender</code>: four texts.</template>
<template #2>Inside is a library with its own classes.</template>
<template #3>Our texts are translated to an object of the library.</template>
<template #4>The rest of the application has never heard of MailKit.</template>
</v-switch>
</div>

<!--
All of the infrastructure layer is made of adapters. In lecture 3 you heard about a relative of Clean Architecture that has it in its name: ports and adapters.

[click] The interface is in the application layer.

[click] MailKit wants to connect and disconnect.

[click] And it has its own type for a message and for an address.

[click] For development there is another implementation, which only writes to a log.
-->

---

# Facade

One simple method over **more objects**:

<<< ./assets/samples/Tests/Composing.cs#facade {all|1-9|11}

<div class="callout">
<v-switch at="1">
<template #0>Both ways create the same JSON.</template>
<template #1>A stream, a writer, the right order of calls, an encoding.</template>
<template #2><b>A facade:</b> one method for the most common case. The parts are still available.</template>
</v-switch>
</div>

<!--
The upper part is not wrong. Sometimes you need it, for a file with gigabytes.

[click] You have to know three classes and what to call first.

[click] The same is File.ReadAllText, or a service in the application layer: the view model calls one method and does not know about the repository, the domain and saving. An adapter changes an interface, a facade makes it simpler.
-->

---

# Decorator: the problem

We read recipes from a slow source. We want to **remember** them, and sometimes **log** them.

```csharp
public class SlowRecipes : IRecipeSource
{
    public Recipe Find(string name) { … }
}
```

<v-clicks>

- Change the class? It would do three things, and it may be from a library.
- Inherit? `CachedRecipes`, `LoggedRecipes`, `CachedLoggedRecipes`, …
- For three additions it is **seven classes**, for four it is fifteen.

</v-clicks>

<!--
A typical task: something works, and now we want something more around it.

[click] The single responsibility principle.

[click] A child for each combination.

[click] Every combination of additions, two to the power of n without one. Inheritance is decided when you write the code, we want to combine when the program starts.
-->

---

# Decorator

<<< ./assets/samples/Patterns/Decorator.cs#cached {all|1|7|8}

<div class="callout">
<v-switch at="1">
<template #0>The class remembers recipes. Where does it take them?</template>
<template #1>It <b>is</b> an <code>IRecipeSource</code>, and also <b>contains</b> one. That is the whole trick.</template>
<template #2>It adds its own behavior: do I remember it?</template>
<template #3>And leaves the rest <b>to the object inside</b>. It does not know what it is.</template>
</v-switch>
</div>

<!--
Look at the first line.

[click] The same interface outside and inside. The caller can not recognize that there is something in between.

[click] Here is the addition.

[click] The one inside can be the slow source, or another decorator.
-->

---

# Decorators can be put together

<<< ./assets/samples/Patterns/Decorator.cs#logged {all}

<<< ./assets/samples/Tests/Composing.cs#decorator-use {all|1|3-4}

**Question:** how many lines are in the log?

<div v-click="3" class="callout">

**One.** The cache is outside, the second call does not get to the log. The other way round there would be **two**: the order matters.

</div>

<!--
The second decorator looks the same: write a line and pass it on.

[click] Read it from the outside: cached, logged, slow.

[click] We ask twice for the same recipe. Vote: none, one, two?

[click] Both orders are correct, each one answers another question: how many times did we read, or how many times did somebody ask.
-->

---

# How a call goes through

<img src="./assets/img/decorator.svg" alt="The call Find goes to CachedRecipes, inside it is LoggedRecipes and inside it SlowRecipes." class="max-h-90">

<!--
Like Russian dolls. The call goes inside until somebody can answer, and the result returns the same way.

In .NET you have used it with streams: GZipStream is a stream and contains a stream.
-->

---

# Decorators in .NET

<<< ./assets/samples/Tests/Composing.cs#stream {all|1}

- `GZipStream` **is** a `Stream` and **contains** a `Stream`. It adds compression.
- `CryptoStream` adds encryption, `BufferedStream` a buffer.
- LINQ: `recipes.Where(…).Select(…)` puts one `IEnumerable` around another.

<div v-click="2" class="callout warning">

An attribute such as `[Fact]` is **not** a decorator. In Python and TypeScript the word means something else.

</div>

<!--
The writer writes a text and does not know that it is being compressed.

[click] The memory stream could be a file or a network. Nothing else would change.

[click] When you search the internet for decorator, look at the language first.
-->

---

# Proxy

A **representative** with the same interface. It decides if and when the real object is used.

<<< ./assets/samples/Patterns/Proxy.cs#proxy {all|1,3|5|7}

<div class="callout">
<v-switch at="1">
<template #0>A list has a hundred recipes with pictures. We can see five of them.</template>
<template #1>The proxy does not receive a picture. It has a place for it, still empty.</template>
<template #2>The title is known without loading.</template>
<template #3>Only when somebody wants the content, the picture <b>is loaded, once</b>.</template>
</v-switch>
</div>

<!--
Compare it with the decorator from a while ago.

[click] There is a question mark: the picture does not exist yet.

[click] No reading from the disk for this.

[click] The operator from lecture 1: when it is null, create it and store it.
-->

---

# Decorator, or proxy?

```csharp {all|1|5|6}
public class ScopedSender(IServiceScopeFactory scopeFactory) : ISender
{
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken token)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        return await GetMediator(scope).Send(request, token);
    }
}
```

<CodeSource name="L12/scoped-sender"> (shortened)</CodeSource>

<v-switch at="1">
<template #0>CookBook, version <code>3-clean</code>. It implements <code>ISender</code> and calls another <code>ISender</code>. Which one is it?</template>
<template #1>It does <b>not receive</b> the object it represents, only a factory.</template>
<template #2>For every call it creates a new scope, the topic of lecture 9.</template>
<template #3><b>A proxy:</b> it decides when the real object is created and how long it lives.</template>
</v-switch>

<div v-click="4" class="callout">

**Decorator** adds behavior, you give it the object. **Proxy** controls access to the object. The code looks almost the same.

</div>

<!--
Vote before the first click.

[click] A decorator would have ISender in the constructor.

[click] The view model does not know that something like this exists.

[click] So proxy is the better name.

[click] Do not argue about it for an hour. The intention is different, not the shape. Another proxy you know is NSubstitute: it creates a class with your interface while the test runs.
-->

---

# Composite: a recipe from recipes

<img src="./assets/img/composite.svg" alt="Svíčková consists of the step Fry the meat, the group Sauce with two steps and the group Dumplings with one step." class="max-h-90">

<!--
Svíčková is not a list of steps. It has a sauce and dumplings, and each of them is a small recipe with its own steps.

How long does it take? We want to ask in the same way a step, the sauce, and the whole meal.
-->

---

# Composite

<<< ./assets/samples/Patterns/Composite.cs#composite {all|1-4|6|8|10}

<div class="callout">
<v-switch at="1">
<template #0>A tree. Everything in it has <b>the same interface</b>.</template>
<template #1>What can we ask everybody?</template>
<template #2>A <b>leaf</b>: work that is not divided any more.</template>
<template #3>A <b>group</b> is a step, and contains steps. They can be groups again.</template>
<template #4>It asks its children and adds the answers up. It does not care who they are.</template>
</v-switch>
</div>

<!--
Two classes are enough for a tree of any depth.

[click] For how many minutes.

[click] One line, a record.

[click] The same trick as in a decorator, only there are more objects inside.

[click] Recursion without a condition. In .NET it is the tree of controls in MAUI: a layout is a control and contains controls. And folders with files.
-->

---

# Four patterns with the same shape

All of them implement an interface and contain another object:

| | Object inside | Why |
|---|---|---|
| **Adapter** | one, with **another** interface | to change the interface |
| **Decorator** | one, with the same interface | to **add** behavior |
| **Proxy** | one, with the same interface | to **control** access |
| **Composite** | **more**, with the same interface | to treat a group as one |

<div v-click class="callout">

You can not recognize a pattern by its diagram. Ask **why** it is there.

</div>

<!--
A table for the defence, and for conversations.

[click] That is why we started every pattern with its problem.
-->

---
layout: section
---

# Behavior of Objects

---

# Strategy

<<< ./assets/samples/Patterns/Strategy.cs#interface {all|1-4|6-14}

<div class="callout">
<v-switch at="1">
<template #0>You have seen this in exercise 2.</template>
<template #1>One task, and more ways to do it.</template>
<template #2>Each way is <b>a class</b>. Who uses it does not know which one it has.</template>
</v-switch>
</div>

<!--
Probably the most useful pattern of all.

[click] The interface says what is done, not how.

[click] A new format is a new class, nothing else changes. Open for extension, closed for modification.
-->

---

# Choosing a strategy

<<< ./assets/samples/Tests/Behaving.cs#strategy-use {all|1-5|7}

<<< ./assets/samples/Tests/Behaving.cs#strategy-lambda {all|all|all|1|3-4}{at:1}

<div class="callout">
<v-switch at="1">
<template #0>No <code>switch</code> and no <code>if</code>.</template>
<template #1>A table: the extension and the strategy for it.</template>
<template #2>The user chooses a file, and with it the exporter, <b>while the program runs</b>.</template>
<template #3>When the interface has one method, <b>a function is enough</b>.</template>
<template #4>LINQ: you give it the strategy how to compare. You have used it since lecture 2.</template>
</v-switch>
</div>

<!--
And who chooses?

[click] A dictionary instead of a long switch.

[click] In the application the table is usually prepared by the DI container.

[click] Func is an interface with one method and without a name.

[click] In 1994 it had to be a class, C++ and Java had no lambda. Many patterns became shorter since then.
-->

---

# Template Method

The parent has the **order of steps**, a child fills in **one of them**:

```csharp {all|4|7}
public async Task OnAppearingAsync()
{
    if (_forceDataRefresh)
        await LoadDataAsync();
}

protected virtual Task LoadDataAsync() => Task.CompletedTask;
```

<CodeSource name="L02/view-model-base"> (shortened)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0>The base class of all screens in CookBook.</template>
<template #1>The parent decides <b>when</b>. It calls a method and does not know what it does.</template>
<template #2>A child decides <b>what</b> to load.</template>
</v-switch>
</div>

<!--
The opposite of what you are used to: the parent calls the child.

[click] The order of steps is written once.

[click] The factory method is the same thing, only the step creates an object.
-->

---

# Template Method, or Strategy?

| | Template Method | Strategy |
|---|---|---|
| Uses | inheritance | an object inside |
| Is decided | when you write the class | while the program runs |
| Replaceable parts | see everything `protected` | see only what they get |

<div v-click class="callout">

If you are not sure, take **Strategy**. The GoF book says: *Favor object composition over class inheritance*.

</div>

<!--
Two ways to replace a part of an algorithm.

[click] A class can have only one parent, but as many objects inside as it needs.
-->

---

# State

<img src="./assets/img/state.svg" alt="An order goes from Waiting to Cooking and to Served. Only from Waiting it can be cancelled." class="max-h-90">

<!--
An order in a restaurant. It can be cancelled only until they start to cook.

The first idea is an enum and conditions: if waiting, if cooking. In every method again, and one day you forget one of them.
-->

---

# State as classes

<<< ./assets/samples/Patterns/State.cs#classes {all|3-4|7-11|13}

<div class="callout">
<v-switch at="1">
<template #0>Every state is a class.</template>
<template #1>What can happen. Cancelling is usually not possible.</template>
<template #2>While waiting, both are possible. The state knows <b>what comes next</b>.</template>
<template #3>While cooking, it can not be cancelled. There is no condition for it.</template>
</v-switch>
</div>

<!--
The arrows from the picture are methods.

[click] The interface has a method with a body, for the states that do not want to deal with it.

[click] Two arrows go from waiting, so there are two methods.

[click] One arrow, one method.
-->

---

# An order and its state

<<< ./assets/samples/Patterns/State.cs#order {all|3|5-6}

<div class="callout">
<v-switch at="1">
<template #0>The class that the rest of the application uses.</template>
<template #1>It contains the state, and starts with waiting.</template>
<template #2>It <b>passes the call to its state</b> and stores the new one. No condition here.</template>
<template #3>It <b>passes the call to its state</b> and stores the new one. No condition here.</template>
</v-switch>
</div>

<div v-click="3">

| | Strategy | State |
|---|---|---|
| Who chooses the object inside | somebody from outside | **the state itself** |
| Do they know each other | no | yes, each one knows what comes next |

</div>

<!--
Nobody outside sees the classes with states.

[click] An interface, so any of the four classes can be there.

[click] When it is not possible, the state throws an exception and the order stays as it was.

[click] The code looks like a strategy. The difference is who makes the change.
-->

---

# State as a table

<<< ./assets/samples/Patterns/State.cs#switch {all|1|3-5|6}

<div class="callout">
<v-switch at="1">
<template #0>The same picture, <b>in modern C#</b>.</template>
<template #1>A state and an action go in, a new state comes out.</template>
<template #2>One arrow of the picture is one line.</template>
<template #3>What is not written is not possible.</template>
<template #4>What is not written is not possible.</template>
</v-switch>
</div>

<div v-click="4">

- **A table** when you only move between states. It can be stored in a database.
- **Classes** when every state also behaves in its own way and has its own data.

</div>

<!--
Pattern matching from lecture 2 with two values at once.

[click] An enum in the database is a number or a text. A class can not be stored so easily.

[click] You can check it with the picture line by line.

[click] The last line catches everything else.

[click] Before you write either of them, ask if you need to store the state at all. In your project it can be computed: a rental is closed when all items have the day of their return. What is computed can never be wrong.
-->

---

# Command

<<< ./assets/samples/Patterns/Command.cs#command {all|1-5|7|9-10}

<div class="callout">
<v-switch at="1">
<template #0>Instead of calling a method we create <b>an object that describes the work</b>.</template>
<template #1>It can be done, and it can be taken back.</template>
<template #2>It remembers everything it needs: where to add, and what.</template>
<template #3>Undo does the opposite.</template>
</v-switch>
</div>

<!--
Why an object, when we can call Add directly? Because you can not store a call, but you can store an object.

[click] Two methods.

[click] The parameters are in the constructor, so the work can be started later and somewhere else.

[click] Always in pairs, next to each other.
-->

---

# Ctrl+Z

<<< ./assets/samples/Patterns/Command.cs#history {all|3|7-8|11}

<<< ./assets/samples/Tests/Behaving.cs#undo {all}

<v-switch at="1">
<template #0>The history does not know what the commands do.</template>
<template #1>A stack: the last one goes first.</template>
<template #2>Do it and remember it.</template>
<template #3>Take the last one and undo it. A second stack would give you Ctrl+Y.</template>
</v-switch>

<!--
This is how every editor works.

[click] The collection from lecture 2.

[click] All changes have to go through here. When somebody changes the list directly, undo breaks.

[click] The salt is gone, the lemon stays.
-->

---

# Three commands you know

| | What it is | Can it be undone? |
|---|---|---|
| `IEdit` from the last slide | a command from the book | yes |
| `ICommand` in MAUI, `[RelayCommand]` | `Execute` and `CanExecute`, a button calls it | no |
| `DeleteRecipeCommand` in `3-clean` | only data, a **handler** does the work | no |

What they have in common: **a request is an object**. So it can be stored, put into a queue, logged and sent over a network.

<!--
The same word three times, and it is not a coincidence.

The first one contains the code. The third one contains only an id, and the code is in another class. That is why it can be saved to a database: version 3 does exactly this with events, it saves them and sends them later. It is called an outbox.
-->

---

# Observer

```csharp {all|3|6|7}
public class KitchenTimer
{
    public event Action? Finished;
}

timer.Finished += window.Show;
timer.Finished -= window.Show;
```

<v-switch at="1">
<template #0>Tell others that something has happened, and do not know them.</template>
<template #1>In C# the whole pattern is <b>one word</b>. In the book it takes two interfaces and a list.</template>
<template #2>An observer subscribes.</template>
<template #3>And unsubscribes. <b>This line is forgotten most often.</b></template>
</v-switch>

<div v-click="4" class="callout warning">

The timer keeps a reference to the window. Until the timer ends, **the window stays in memory**, although nobody can see it.

</div>

<!--
From lectures 2 and 7: events and INotifyPropertyChanged.

[click] You do not write this pattern, you use it.

[click] The timer does not know what a window is.

[click] Every plus should have its minus.

[click] The most common leak of memory in .NET. The garbage collector can not help: there is a reference, so the object is used.
-->

---

# Mediator

<img src="./assets/img/mediator.svg" alt="On the left four objects are connected with each other. On the right all of them are connected only with a mediator in the middle." class="max-h-90">

<!--
Four screens, six connections. For ten screens forty-five.

On the right everybody knows only the one in the middle. A control tower at an airport works like this: pilots do not talk to each other, they talk to the tower.
-->

---

# Mediators in CookBook

| | Messenger | MediatR |
|---|---|---|
| Who asks | a view model | a view model or a Web API |
| Who answers | **all** open screens that want it | **one** handler of the command |
| The sender knows | only the message | only the command |
| It is | mediator **and** observer | mediator **and** command |

<v-clicks>

- **Advantage:** the sender and the receiver can change separately.
- **Price:** *Go to definition* ends at `Send`. You have to look for who receives it.

</v-clicks>

<div v-click class="callout">

Two classes that always work together do not need a mediator. **Call the method.**

</div>

<!--
Two libraries you know from lectures 6 and 7. Real code rarely has one pure pattern.

[click] The form for an ingredient does not know that there is a list of ingredients.

[click] When something does not work, you search for the name of the message.

[click] A mediator pays off when there are many senders and receivers. Otherwise you only hide a simple call.
-->

---

# Chain of Responsibility

<img src="./assets/img/chain.svg" alt="A command goes through logging and saving to its handler, the result returns through the same links in the opposite order." class="max-h-90">

<!--
A command goes through a row of links. Every one can do something before, something after, or end it. CookBook has only the blue link, for saving. Logging is here to show that there can be more of them.

In the book a link either answers, or passes the request on, like in an office: the clerk, the boss, the director. Today you will more often meet this version, where everybody adds something. It is also called a pipeline or middleware.
-->

---

# CookBook: saving at the end of a command

```csharp {all|4|6-7|9}
public async Task<TResponse> Handle(
    TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken token)
{
    var response = await next(token);

    if (response is Result { IsFailure: true })
        return response;

    await _dbContext.SaveChangesAsync(token);
    return response;
}
```

<CodeSource name="L12/unit-of-work"> (shortened)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0>One link of the chain, for <b>all commands</b> of the version <code>3-clean</code>.</template>
<template #1><b>The next one</b> in the chain. It can be the handler, or another link.</template>
<template #2>After a failure nothing is saved.</template>
<template #3>After a success everything at once. No handler can forget it.</template>
</v-switch>
</div>

<!--
UnitOfWorkBehavior. It is the reason why you do not find SaveChanges in the handlers.

[click] Next is a function. The link does not know who is behind it.

[click] The pattern Result from lecture 3 is useful here: we recognize a failure without an exception.

[click] Two patterns at once: unit of work in a chain of responsibility.
-->

---

# Your own chain

<<< ./assets/samples/Tests/Behaving.cs#pipeline-use {all|1-7|8|10}

<div class="callout">
<v-switch at="1">
<template #0>Links are functions with two parameters: the order and the next one.</template>
<template #1>It does something <b>before and after</b>.</template>
<template #2>It can also <b>not call</b> the next one, and answer itself.</template>
<template #3>We put them in a row. <b>The first one is outside.</b></template>
<template #4>We put them in a row. <b>The first one is outside.</b></template>
</v-switch>
</div>

<div v-click="4">

**Question:** what is in the log after `kitchen("")`?

</div>

<!--
A few lines of code. The method Build is in the samples, look at it at home.

[click] Logging and measuring of time look like this.

[click] An empty order does not get to the kitchen.

[click] The order in the row is the order in which they are called.

[click] Before and after. Logging is outside, so it sees also the refused order. If you swap them, the log stays empty. ASP.NET works in the same way: first errors, then login, then your code.
-->

---

# Iterator

Go through a structure and **do not know how it is made**. For the tree from Composite:

<<< ./assets/samples/Patterns/Composite.cs#walk {all|1|3-4|6-9}

<div class="callout">
<v-switch at="1">
<template #0>All the work in the recipe, in the right order.</template>
<template #1><code>IEnumerable</code> <b>is</b> this pattern. So <code>foreach</code> and LINQ work.</template>
<template #2><code>yield return</code> gives one item, and continues from here next time.</template>
<template #3>The group goes through its children, and they through theirs.</template>
<template #4>The group goes through its children, and they through theirs.</template>
</v-switch>
</div>

<div v-click="4">

`svickova.Walk().First()` goes only to the first step. The rest **is not visited at all**.

</div>

<!--
The caller sees a row of steps, not a tree.

[click] In 1994 it was a class with the methods First, Next and IsDone.

[click] The compiler makes a class with a state from it. The same trick as await in lecture 10.

[click] Recursion again.

[click] Nothing is done in advance. You know it from lecture 6 as deferred execution.
-->

---

# Visitor: a new operation for the tree

We have two classes in the tree and want **more operations**: text, HTML, a shopping list.

<<< ./assets/samples/Patterns/Visitor.cs#elements {all|1-5|7|11}

<div class="callout">
<v-switch at="1">
<template #0>We do not want to add a method to all classes for each of them.</template>
<template #1>An operation is a class with <b>a method for every type</b>.</template>
<template #2>The tree has only one method: accept a visitor.</template>
<template #3>The class knows its type, so it chooses the right <code>Visit</code>.</template>
</v-switch>
</div>

<!--
The most complicated pattern of today. Look at it so that you recognize it.

[click] A visitor who comes to every item.

[click] It is the last change in the tree.

[click] It is called double dispatch: the method is chosen by the type of the item and by the type of the visitor.
-->

---

# Visitor in code

<<< ./assets/samples/Patterns/Visitor.cs#visitor {all|5,7|11}

<div class="callout">
<v-switch at="1">
<template #0>The operation "write as a text".</template>
<template #1>When a new type is added, <b>every visitor stops compiling</b>. That is an advantage.</template>
<template #2>The group sends the visitor to its children.</template>
</v-switch>
</div>

<!--
The visitor also remembers the result.

[click] The interface asks for a method for the new type.

[click] And they call Visit again, each one the right method.
-->

---

# The same with `switch`

<<< ./assets/samples/Patterns/Composite.cs#switch {all|3-4|5}

<div class="callout">
<v-switch at="1">
<template #0>The same operation in <b>modern C#</b>. The tree does not know about it.</template>
<template #1>One line for each type. No <code>Accept</code> in the tree.</template>
<template #2>But a forgotten type is found only <b>when the program runs</b>.</template>
<template #3>But a forgotten type is found only <b>when the program runs</b>.</template>
</v-switch>
</div>

<div v-click="3">

- **Visitor:** many operations, and the compiler has to watch that none of the types is missing.
- **`switch`:** a few operations, or classes you can not change.
- A fixed set of types? `union` from lecture 2: a `switch`, **and** the compiler watches it.

</div>

<!--
Pattern matching from lecture 2.

[click] The recursion is hidden in Select: the method calls itself for every child.

[click] The interface can be implemented by anybody, so the compiler can not know all the types.

[click] For a small tree take the switch and write a test. You will meet visitors in compilers: Roslyn has CSharpSyntaxVisitor, LINQ has ExpressionVisitor.
-->

---
layout: section
---

# When Not to Use a Pattern

---

# What the language does for you

| Pattern | 1994 | C# today |
|---|---|---|
| Observer | two interfaces, a list of observers | `event` |
| Iterator | a class with `First`, `Next`, `IsDone` | `yield return`, `foreach` |
| Strategy | an interface and a class for each way | a lambda, `Func` |
| Prototype | a method `Clone` in each class | a `record` and `with` |
| Visitor | `Accept` and `Visit` | `switch` with types |
| Singleton | a static property | `AddSingleton` in DI |

<div v-click class="callout">

The **problem** is still the same, and the name too. Only the solution is shorter.

</div>

<!--
A pattern often shows what is missing in a language. When enough people write the same thing, it becomes a part of it.

[click] So when you read an old article with ten classes, look first if C# has not solved it with one word.
-->

---

# Null Object

<<< ./assets/samples/Patterns/NullObject.cs#null-object {all|3|7}

<div class="callout">
<v-switch at="1">
<template #0>A logger is optional. Do we have to ask everywhere if there is one?</template>
<template #1>Instead of <code>null</code> we take an object that <b>does nothing</b>.</template>
<template #2>No condition here. The method can not forget to check it.</template>
<template #3>No condition here. The method can not forget to check it.</template>
</v-switch>
</div>

<div v-click="3">

| Use | When |
|---|---|
| a Null Object | "do nothing" is a **correct** answer: logging, notifications |
| `Recipe?` | the caller **has to know** that nothing was found |

</div>

<!--
It is not in the GoF book. The author of null, Tony Hoare, called it his billion-dollar mistake.

[click] NullLogger is a part of .NET.

[click] The code is the same with a logger and without it.

[click] An empty recipe instead of a missing one would only hide the mistake. The compiler watches Recipe with a question mark for you.
-->

---

# Too many patterns

```csharp
public interface IGreetingStrategy { string Greet(); }
public class HelloStrategy : IGreetingStrategy { public string Greet() => "Hello"; }
public interface IGreetingStrategyFactory { IGreetingStrategy Create(); }
public class HelloStrategyFactory : IGreetingStrategyFactory { … }

var text = new HelloStrategyFactory().Create().Greet();
```

<div v-click>

```csharp
var text = "Hello";
```

</div>

<v-clicks>

- Each pattern costs: another class, another jump when reading.
- **Write the simple code first.** Add a pattern when the second or third case comes.
- One implementation of an interface is fine when it is **a border of a layer**, or you need to replace it in a test.

</v-clicks>

<!--
Four types. What can this program do?

[click] The same as this one.

[click] Somebody has to read it, and it will be you in half a year.

[click] Changing simple code to a pattern is easy, you have tests. The opposite way is hard, because nobody dares to delete it.

[click] A repository has one implementation, and it is right. The reason is the direction of dependencies, not a pattern.
-->

---
clicks: 6
class: dense
---

# Which pattern is it?

| Code | Pattern |
|---|---|
| `new BufferedStream(new FileStream(…))` | <span v-click="1">**Decorator**: a stream around a stream</span> |
| `File.ReadAllText(path)` | <span v-click="2">**Facade**: opens, reads, decodes, closes</span> |
| `recipes.OrderBy(r => r.Name)` | <span v-click="3">**Strategy**: by what to compare</span> |
| `Substitute.For<IRecipeRepository>()` | <span v-click="4">**Proxy**: a representative made while the test runs</span> |
| `<VerticalStackLayout>` with buttons inside | <span v-click="5">**Composite**: a control that contains controls</span> |
| `StronglyTypedIdJsonConverter` in `3-clean` | <span v-click="6">**Adapter**: between our type and the library for JSON</span> |

<!--
Vote about each line, then click.

[click] The same interface outside and inside.

[click] One call for the most common case.

[click] And LINQ itself is an iterator.

[click] The mock has the same interface as a repository and decides what happens.

[click] The layout measures its children, and they measure theirs.

[click] It is good that you argue. It could be a strategy as well: the serializer chooses a converter for a type.
-->

---

# How to use patterns

<v-clicks>

1. **Describe the problem** without the name of a pattern. "Every new format changes this method."
2. Try the **simplest** solution: a method, a parameter, a lambda.
3. Is it still not good? Look for a pattern **by the problem**.
4. Compare the **consequences**. Do you want to pay for them?
5. Use the name: in the name of a class, or in a commit message.

</v-clicks>

<div v-click class="callout">

A bad reason: "I have learned a new pattern." A good reason: "I have changed this place for the third time."

</div>

<!--
A recipe, how else.

[click] If you can not say the problem, there is nothing to solve.

[click] In half of the cases you end here.

[click] The three questions from the beginning: who creates, how we compose, who knows whom.

[click] Every pattern has a last row in its description.

[click] RecipeBuilder, ScaleAdapter, CachedRecipes. The reader knows what to expect.

[click] Then you know what changes, and that is the place for a pattern.
-->

---

# What to remember

- A pattern is a **name for a problem and its solution**.
- **Creating:** separate who uses an object from who decides which one.
- **Composing:** the same interface outside and inside: Decorator, Proxy, Composite.
- **Behavior:** put what changes into its own object or function: Strategy, State, Command.
- **Not knowing each other:** Observer, Mediator, Chain of Responsibility.
- C# has many of them **in the language**.
- **First the problem, then the pattern.**

<!--
This is the end of the lectures. At the beginning you wrote an application in one file. Now you have a domain, a database, tests, screens and a package for users, and you know the names of what you did.

Good luck with the last phase of the project and at the defence. We may ask you there which patterns you have used, so be ready to say why.
-->

---
layout: section
---

# For Self-Study

---
class: dense
---

# Check your understanding

1. What are the four parts of a pattern? Which one do people forget?
2. What is the difference between Factory Method in the book and `Recipe.Create`?
3. Why is `Settings.Instance` a problem in tests, and `AddSingleton` is not?
4. What is the difference between an adapter and a facade?
5. `new Logged(new Cached(source))` and `new Cached(new Logged(source))`: what is different?
6. Decorator and Proxy have the same shape. How do you recognize them?
7. When is Strategy better than Template Method?
8. What is the difference between Strategy and State?
9. Why does Ctrl+Z need an object, and not only a call of a method?
10. Why can an event cause a leak of memory?
11. Which pattern is `UnitOfWorkBehavior`, and what would you have to write without it?
12. When do you choose `Recipe?` and when a Null Object?

---
class: dense
---

# The other five from the book

| Pattern | Problem | Example |
|---|---|---|
| **Prototype** | create an object by copying another one | `recipe with { Name = "Soup" }` |
| **Bridge** | two things change separately, do not make a class for each combination | in MAUI a `Button` and its handler for every system |
| **Flyweight** | thousands of the same objects take too much memory | the same constant texts in a program are stored once |
| **Memento** | remember a state and return to it, without showing what is inside | a saved position in a game |
| **Interpreter** | a small language with its own rules | `Regex`, a filter in Gridify |

You will need them rarely. It is enough to recognize the name.

---
class: dense
---

# How a chain is made

<<< ./assets/samples/Patterns/Pipeline.cs#pipeline

- We go **from the end**: the last one is the kitchen, every link is put around the previous one.
- `next` is a new variable in each step. Without it a link would call itself, again and again.

---

# Run the samples

The folder [`Lectures/Lecture_12/assets/samples`](https://github.com/nesfit/ICS/tree/master/Lectures/Lecture_12/assets/samples) contains the samples from the slides with tests. The code of CookBook is linked under each slide.

```sh
dotnet test Lecture12.slnx
```

1. Add an HTML exporter. How many existing classes do you have to change?
2. Write a decorator that measures time, and put it around the slow source.
3. Add `Redo` to the class `History`.
4. Add a visitor that adds up the minutes. Compare it with `Group.Minutes`.
5. Find three patterns in your project. Would you use them again?

---

# References and further reading

- E. Gamma, R. Helm, R. Johnson, J. Vlissides, *Design Patterns: Elements of Reusable Object-Oriented Software*, 1994.
- E. Freeman, E. Robson, *Head First Design Patterns*, 2nd edition, 2020. **The best one to start with.**
- M. Fowler, *Patterns of Enterprise Application Architecture*, 2002, and its [catalog](https://martinfowler.com/eaaCatalog/).
- [Refactoring.Guru](https://refactoring.guru/design-patterns/csharp): all patterns with pictures and code in C#.
- Microsoft, [Observer pattern](https://learn.microsoft.com/dotnet/standard/events/observer-design-pattern) and [middleware](https://learn.microsoft.com/aspnet/core/fundamentals/middleware/).
- The first version of this lecture was prepared by Martin Dybal.
