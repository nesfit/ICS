---
theme: ../_theme
title: Introduction to C# and .NET
footer: ICS – Lecture 1 – Introduction to C# and .NET
layout: cover
---

# Introduction to C# and .NET

## The platform, the tools and the basic syntax

Jan Pluskal

<!--
Students already know C and usually another object-oriented language. Go quickly through what is the same and stop at what is different: value and reference types, null, strings, switch expressions.
-->

---

# Lecture Outline

1. The .NET platform: what runs your program
2. Tools: IDE, `dotnet` and projects
3. Types: values, references, `null`, numbers, text, collections
4. Methods, statements and namespaces
5. The first version of CookBook

Classes, inheritance, generics and delegates come in lecture 2.

---
class: dense
---

# How to read the code on the slides

The samples are **automated tests**, so everything you see compiles and runs.

<<< ./assets/sln/Tests/ValuesAndReferences.cs#value {all|1-3|5-6}

<div class="callout">
<v-switch at="1">
<template #0>A sample is one method.</template>
<template #1>The first part does something.</template>
<template #2><code>Assert.Equal(expected, actual)</code> states the result. If it is not true, the test fails.</template>
</v-switch>
</div>

You can run the samples yourself: `dotnet test` in the folder `Lectures/Lecture_01/assets/sln`.

---
layout: section
---

# The .NET Platform

---

# What is .NET?

- **Runtime (CLR)**: runs programs, manages memory, checks types
- **Libraries**: files, network, collections, JSON, databases, user interfaces
- **SDK**: compiler, `dotnet` command, project templates
- **Languages**: C#, F#, Visual Basic

It is free, open source and runs on Windows, Linux and macOS.

---

# From source code to a running program

![Compilation of C# to IL and native code](./assets/img/compilation.svg)

---

# What the runtime does for you

- **Compiles IL** to native code for the current processor (just in time).
- **Manages memory**: you do not call `free`.
- **Checks access** to arrays and types, so a bug ends with an exception and not with corrupted memory.
- **Handles exceptions** in the same way in all languages.

An application can also be compiled to native code in advance (*Native AOT*). It starts faster, but some features are limited.

---

# Garbage collector

It finds objects that can still be reached from variables. Everything else is removed.

![Three generations of the garbage collector](./assets/img/generations.svg)

It frees **memory**, not files or connections. Those you close with `using`.

---

# Libraries

| Where from | Examples |
|---|---|
| **Base Class Library** | `System`, `System.Collections.Generic`, `System.Linq`, `System.IO`, `System.Text.Json` |
| **Frameworks of .NET** | .NET MAUI, ASP.<span>NET</span> Core, Entity Framework Core |
| **[NuGet](https://www.nuget.org/)** | xUnit, CommunityToolkit.Mvvm and thousands of others |

In the project you use the library for the user interface (MAUI), the database (EF Core) and the tests (xUnit).

---

# Versions of .NET

| Name | Period | Today |
|---|---|---|
| **.NET Framework** 1.0–4.8 | since 2002, Windows only | maintained, not developed |
| **.NET Core** 1.0–3.1 | 2016–2019, all platforms | replaced by .NET |
| **.NET** 5 and newer | since 2020, a version every November | **use this one** |

- Even versions are **LTS** with three years of support, odd versions **STS** with two.
- In this course we use **.NET 11** and **C# 15**.

When you search for advice, check which version it is for.

---

# Why .NET?

- **One language** for desktop, mobile, web, cloud and games
- **Productive**: strong tools, rich libraries, errors found by the compiler
- **Fast**: a web server in .NET is among the fastest
- **Safe**: the runtime prevents buffer overflows and access to freed memory
- **Open**: the [runtime](https://github.com/dotnet/runtime), [compiler](https://github.com/dotnet/roslyn) and libraries are developed on GitHub

---
layout: section
---

# Tools

---

# Development environments

| Tool | Platform | Good for |
|---|---|---|
| **Visual Studio** | Windows | the whole project, including MAUI |
| **Rider** | Windows, Linux, macOS | the whole project, free licence for students |
| **VS Code** with C# Dev Kit | Windows, Linux, macOS | smaller changes, console, web |

Visual Studio Community is enough for the course.

Visual Studio and debugging are the topic of today's exercise.

---
class: large-code
---

# The `dotnet` command

```sh
dotnet new console -o Hello    # creates a project
dotnet run --project Hello     # builds and runs it
dotnet build                   # only builds
dotnet test                    # runs the tests
dotnet add package xunit       # adds a library from NuGet
```

It does the same as the buttons in the IDE. The CI server in your project will use it too.

---

# Solution, project, assembly

- **Solution** (`.slnx`): a list of projects that belong together
- **Project** (`.csproj`): files compiled together, with their dependencies
- **Assembly** (`.dll`, `.exe`): the result of compiling one project

```xml {all|3|4-5}
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

<div class="callout">
<v-switch at="1">
<template #0>A whole project file. All <code>.cs</code> files in the folder are included automatically.</template>
<template #1>The version of .NET.</template>
<template #2>Warnings about <code>null</code> and the usual <code>using</code> directives. Keep both enabled.</template>
</v-switch>
</div>

---

# Useful tools

| Tool | What for |
|---|---|
| [ReSharper](https://www.jetbrains.com/resharper/) | inspections and refactoring in Visual Studio, built in Rider |
| [LINQPad](https://www.linqpad.net/) | trying out a piece of code or a query |
| [SharpLab](https://sharplab.io/) | what the compiler makes of your code, in the browser |
| [ILSpy](https://github.com/icsharpcode/ILSpy), [dotPeek](https://www.jetbrains.com/decompiler/) | C# code from a compiled assembly |
| [EF Core Power Tools](https://marketplace.visualstudio.com/items?itemName=ErikEJ.EFCorePowerTools) | diagram of the database model (lecture 5) |
| [Azure DevOps](https://azure.microsoft.com/products/devops/) | repository, tasks and CI for your project |

---

# Commits and versions

**[Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/)** say what kind of change it is:

```text
feat(recipes): add filtering by type
fix: do not save a recipe without a name
```

**[Semantic Versioning](https://semver.org)** says what an update may break:

| Part of `2.4.1` | Increases when |
|---|---|
| **major** `2` | something incompatible changes |
| **minor** `4` | a feature is added (`feat`) |
| **patch** `1` | an error is fixed (`fix`) |

---
layout: section
---

# The First Program

---
class: large-code
---

# Hello World

The whole program in `Program.cs`:

```csharp
Console.WriteLine("Hello World!");
```

The same with everything written out:

<<< ./assets/sln/Tests/HelloWorld.cs#classic {all|1|3|5}

<div class="callout">
<v-switch at="1">
<template #0>You will meet both forms. The compiler creates the class and <code>Main</code> for you.</template>
<template #1>All code belongs to a type.</template>
<template #2><code>Main</code> is the entry point, <code>args</code> are the arguments from the command line.</template>
<template #3>A call of a static method of the class <code>Console</code>.</template>
</v-switch>
</div>

---
class: large-code
---

# A program in one file

Since .NET 10 a small program does not need a project:

```csharp
#:package Humanizer@2.14.1

using Humanizer;

Console.WriteLine(TimeSpan.FromMinutes(90).Humanize());
```

```sh
dotnet run hello.cs
```

Good for scripts and for trying things out.

---

# What kind of language is C#?

- **Statically typed**: the compiler knows the type of every variable.
- **Object-oriented**: code and data live in classes.
- **With functional features**: lambda expressions, pattern matching, records.
- **Managed**: memory is managed by the runtime.

The syntax comes from C, C++ and Java. Much of it you already know.

---
class: dense
---

# Names

| What | Convention | Example |
|---|---|---|
| Class, method, property, constant | PascalCase | `RecipeBook`, `FindByName` |
| Variable, parameter | camelCase | `recipeName` |
| Private field | `_` and camelCase | `_recipes` |
| Interface | `I` and PascalCase | `IRecipeRepository` |

- Names are case-sensitive.
- A **keyword** (`class`, `int`, `return`) can not be a name. With `@` it can: `@class`.
- A **contextual keyword** (`var`, `async`, `record`, `field`) has a special meaning only in some places.

[All keywords](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/)

---
class: large-code
---

# Comments

```csharp {all|1-2|4-6}
// The oven has to be hot, so the timer starts later.
StartTimer(delay: TimeSpan.FromMinutes(10));

/// <summary>Finds recipes whose name contains the text.</summary>
/// <param name="text">Upper and lower case are the same.</param>
public IReadOnlyList<Recipe> FindByName(string text)
```

<div class="callout">
<v-switch at="1">
<template #0>There is also <code>/* */</code>, but it is rarely used.</template>
<template #1>A comment explains <b>why</b>. What the code does should be clear from the code.</template>
<template #2>Documentation is displayed by the IDE where the method is used.</template>
</v-switch>
</div>

---
layout: section
---

# Types

---

# Two kinds of types

![Assignment of a value type and of a reference type](./assets/img/value-reference.svg)

**The most important picture today.** Most surprises of beginners come from here.

---
class: large-code
---

# Assignment copies the variable

A value type contains the data:

<<< ./assets/sln/Tests/ValuesAndReferences.cs#value {all|2-3}

A reference type contains the address of the data:

<<< ./assets/sln/Tests/ValuesAndReferences.cs#reference {all|2-3}{at:2}

---

# Which type is which?

| Value types | Reference types |
|---|---|
| numbers: `int`, `double`, `decimal`… | `string` |
| `bool`, `char` | arrays: `int[]` |
| `enum` | `class`, `record` |
| `struct`: `DateTime`, `Guid`, `TimeSpan` | `interface`, `delegate` |

- A variable of a reference type can contain `null`.
- All types, including `int`, are derived from `object`.
- `int` is only a short name for `System.Int32`.

---

# Stack and heap

- **Stack**: local variables and parameters of running methods. It is released when a method ends.
- **Heap**: objects. They are released by the garbage collector.

**It is not true that value types are always on the stack.** A number that is a field of an object is on the heap inside this object.

What you can rely on is the behaviour: a value is **copied**, an object is **shared**.

---
class: large-code
---

# Variables

```csharp {all|1-2|3|5}
int minutes = 5;
var name = "Lemonade";          // string, decided by the compiler
const int MaxIngredients = 10;  // known at compile time, never changes

int amount;                     // must be assigned before it is read
```

<div class="callout">
<v-switch at="1">
<template #0>A variable has a type, and the type never changes.</template>
<template #1><code>var</code> does not mean "any type". It only saves typing.</template>
<template #2>Use a constant instead of a number whose meaning is not clear.</template>
<template #3>Reading a local variable without a value is a compile-time error.</template>
</v-switch>
</div>

---
class: large-code
---

# Default values

Fields and array elements are initialized for you, **local variables are not**.

<<< ./assets/sln/Tests/ValuesAndReferences.cs#default {all|1-3|4|6-7}

---

# Integers

| Type | Size | Range |
|---|---|---|
| `byte` / `sbyte` | 8 bits | 0 to 255 / −128 to 127 |
| `short` / `ushort` | 16 bits | ±32 thousand / 65 thousand |
| **`int`** / `uint` | 32 bits | ±2.1 billion / 4.2 billion |
| **`long`** / `ulong` | 64 bits | ±9.2 × 10¹⁸ / 1.8 × 10¹⁹ |

Use `int`. When it is not enough, `long`. Others are for files, network and saving memory.

Arithmetic on small types gives `int`: `short + short` is an `int`.

---

# Decimal numbers

| Type | Size | Precision | Use for |
|---|---|---|---|
| `float` | 32 bits | about 7 digits | graphics, large arrays |
| **`double`** | 64 bits | about 15 digits | measurements, calculations |
| **`decimal`** | 128 bits | 28 digits | money, amounts |

<<< ./assets/sln/Tests/Numbers.cs#precision {all|1|2|4}

---
class: large-code
---

# Writing numbers

<<< ./assets/sln/Tests/Numbers.cs#suffixes {all|1-5|7-9}

---
class: large-code
---

# Conversions

<<< ./assets/sln/Tests/Numbers.cs#conversions {all|2-3|5-6|8-9}

<div class="callout">
<v-switch at="1">
<template #0>If you may lose something, you have to say so with a cast.</template>
<template #1><b>Implicit</b>: every <code>int</code> fits into <code>long</code> and <code>double</code>.</template>
<template #2><b>Explicit</b>: you take responsibility for the loss.</template>
<template #3>A cast does not round and does not report an error.</template>
</v-switch>
</div>

---
class: large-code
---

# Division and overflow

<<< ./assets/sln/Tests/Numbers.cs#division {all|1|2}

<<< ./assets/sln/Tests/Numbers.cs#overflow {all|3-4|6}{at:3}

By default an overflow is **silent**. With `checked` it throws an exception.

---
class: large-code
---

# Logical values

<<< ./assets/sln/Tests/Expressions.cs#umbrella {all|2}

- A condition must be a `bool`. `if (count)` does not compile, write `if (count > 0)`.
- `&&` and `||` evaluate the right side only if it is needed:

<<< ./assets/sln/Tests/Expressions.cs#short-circuit {all|2}{at:2}

---

# Enum

A named set of values. Better than numbers or strings with a hidden meaning.

<<< ../_snippets/L01/measurement-unit.cs {all}

<CodeSource name="L01/measurement-unit.cs" />

- Internally it is an `int`, here 0 to 4.
- `MeasurementUnit.Ml.ToString()` returns `"Ml"`.
- `(MeasurementUnit)42` compiles. Check values that come from outside.

---
class: large-code
---

# `null` in value types

<<< ./assets/sln/Tests/Nulls.cs#nullable-value {all|1|3-4|6-7}

<div class="callout">
<v-switch at="1">
<template #0>The rating is not known yet. Zero would mean a bad rating.</template>
<template #1><code>int?</code> is a short form of <code>Nullable&lt;int&gt;</code>.</template>
<template #2>Test it, or give a value to use instead.</template>
<template #3><code>Value</code> throws an exception when there is none.</template>
</v-switch>
</div>

---
class: large-code
---

# `null` in reference types

Access to a member of `null` ends with `NullReferenceException`. The compiler helps to prevent it:

<<< ./assets/sln/Tests/Nulls.cs#nullable-reference {all|1|3|5-8}

- `string` means **never null**, `string?` means **may be null**.
- These are only warnings. **Do not ignore them** and do not silence them with `!`.

---

# Operators for `null`

<<< ./assets/sln/Tests/Nulls.cs#operators {all|3|4|5}

| Operator | Meaning |
|---|---|
| `a?.B` | `null` if `a` is `null`, otherwise `a.B` |
| `a ?? b` | `a`, or `b` if `a` is `null` |
| `a ??= b` | assigns `b` if `a` is `null` |

---
class: large-code
---

# Strings can not be changed

<<< ./assets/sln/Tests/Texts.cs#immutable {all|2-3|5-6}

- `string` is a reference type, but `==` compares the **text**.
- Every change creates a new string. When you join many of them in a loop, use `StringBuilder`:

<<< ./assets/sln/Tests/Texts.cs#builder {all|1-4}{at:3}

---
class: large-code
---

# Text with values

<<< ./assets/sln/Tests/Texts.cs#formatting {all|4|5|6-8}

<div class="callout">
<v-switch at="1">
<template #0>Three ways to write text without <code>+</code> and escaping.</template>
<template #1><b>Interpolated</b> string: an expression in braces.</template>
<template #2><b>Verbatim</b> string: good for paths and regular expressions.</template>
<template #3><b>Raw</b> string: good for JSON and other code.</template>
</v-switch>
</div>

---
class: large-code
---

# Array

A fixed number of elements of the same type.

<<< ./assets/sln/Tests/Collections.cs#array {all|1-2|4-5|6-7|9}

---
class: large-code
---

# List

An array that can grow. In most cases this is what you want.

<<< ./assets/sln/Tests/Collections.cs#list {all|1-3|5|7-8}

`List<string>` is a *generic* type: a list of strings. More in lecture 2, other collections in lecture 6.

---
layout: section
---

# Expressions and Methods

---

# Operators

| Kind | Operators |
|---|---|
| Arithmetic | `+  -  *  /  %  ++  --` |
| Comparison | `==  !=  <  >  <=  >=` |
| Logical | `&&  \|\|  !` |
| Bitwise | `&  \|  ^  ~  <<  >>` |
| Type | `is  as  (int)x  typeof  nameof` |

If you are not sure about priority, **use parentheses**. The reader will not be sure either.

---
class: large-code
---

# Assignment is an expression

<<< ./assets/sln/Tests/Expressions.cs#assignment {all|1-3|5|6-7}

Do not combine `++` with other operations. Two lines are easier to read.

---
class: large-code
---

# Parameters are copied

<<< ./assets/sln/Tests/Parameters.cs#value {all|3|4|5}

<<< ./assets/sln/Tests/Parameters.cs#value-call {all|4|6|7}{at:4}

For a reference type, the **reference** is copied. Both sides see the same object.

---
class: dense
---

# `ref`, `out`, `in`

| Keyword | Method | Before the call |
|---|---|---|
| none | gets a copy | must have a value |
| `ref` | may read and change the variable | must have a value |
| `out` | must assign the variable | need not have a value |
| `in` | may only read, nothing is copied | must have a value |

<<< ./assets/sln/Tests/Parameters.cs#ref {all}

<<< ./assets/sln/Tests/Parameters.cs#ref-call {all|2}{at:1}

You will write `ref` and `in` rarely, but you will often call methods with `out`.

---
class: large-code
---

# `out`: the pattern Try…

<<< ./assets/sln/Tests/Parameters.cs#out {all|1|4-5|6}

<<< ./assets/sln/Tests/Parameters.cs#out-call {all|1}{at:4}

The same way works `int.TryParse(text, out var number)`.

---
class: large-code
---

# Optional and named parameters

<<< ./assets/sln/Tests/Parameters.cs#optional {all|1}

<<< ./assets/sln/Tests/Parameters.cs#optional-call {all|1|2|3}{at:2}

A name also helps where the meaning of a value is not clear: `Save(recipe, overwrite: true)`.

---
class: large-code
---

# Any number of arguments

<<< ./assets/sln/Tests/Parameters.cs#params {all|1|4-5}

<<< ./assets/sln/Tests/Parameters.cs#params-call {all|1-2}{at:3}

`params` can only be the last parameter.

---
layout: section
---

# Statements

---
class: large-code
---

# `if`

<<< ./assets/sln/Tests/Selection.cs#if {all|3-4|5-8}

For a choice between two values there is the conditional operator:

<<< ./assets/sln/Tests/Selection.cs#ternary {all|2}{at:3}

---
class: dense
---

# `switch`

<<< ./assets/sln/Tests/Selection.cs#switch {all|5-6|7-9|12-13}

<div class="callout">
<v-switch at="1">
<template #0>Compares one value with several cases.</template>
<template #1>Every case ends with <code>return</code>, <code>break</code> or <code>throw</code>. It can not fall through as in C.</template>
<template #2>Only cases without code may be joined.</template>
<template #3><code>default</code> is for all other values.</template>
</v-switch>
</div>

---
class: large-code
---

# `switch` expression

The same choice, but it **returns a value**:

<<< ./assets/sln/Tests/Selection.cs#switch-expression {all|3|4|6|7}

<div class="callout">
<v-switch at="1">
<template #0>Shorter and safer. Prefer it when every case only returns something.</template>
<template #1>On the left is a <b>pattern</b>, on the right the result.</template>
<template #2>Patterns can be combined with <code>or</code>, <code>and</code>, <code>not</code>.</template>
<template #3>A pattern can also be a comparison. More patterns are in lecture 2.</template>
<template #4><code>_</code> is for everything else. Without it, the compiler warns about missing values.</template>
</v-switch>
</div>

---
class: large-code
---

# Loops over items

`foreach` when you need the items:

<<< ./assets/sln/Tests/Loops.cs#foreach {all|3-4}

`for` when you also need the index:

<<< ./assets/sln/Tests/Loops.cs#for {all|3-4}{at:2}

You can not add or remove items of a list while going through it with `foreach`.

---
class: large-code
---

# Loops with a condition

`while` may not run at all:

<<< ./assets/sln/Tests/Loops.cs#while {all|2-3}

`do while` runs at least once:

<<< ./assets/sln/Tests/Loops.cs#do-while {all|2-5}{at:2}

---
class: large-code
---

# `break` and `continue`

<<< ./assets/sln/Tests/Loops.cs#jumps {all|5-6|8-9|11,14}

- `return` ends the whole method, `throw` reports an error.
- `goto` exists too. Do not use it.

---
class: large-code
---

# `using`: close what you have opened

<<< ./assets/sln/Tests/Resources.cs#using {all|1-4|6}

- It works for types with `IDisposable`: files, connections, database contexts.
- The object is closed **even if an exception is thrown**.

---
class: large-code
---

# `lock`: one thread at a time

<<< ./assets/sln/Tests/Resources.cs#lock {all|1|6-9}

<<< ./assets/sln/Tests/Resources.cs#lock-test {all|1-3}{at:3}

`_count++` is a read, an addition and a write. Without the lock some increments get lost.

---
layout: section
---

# Namespaces

---
class: large-code
---

# Namespaces group types

```csharp {all|1|3|5}
using CookBook.Domain;

namespace CookBook.ConsoleApp;

internal class Menu(RecipeBook recipeBook)
```

<CodeSource name="L01/menu-start"> (only the beginning)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0>The beginning of <code>Menu.cs</code> in CookBook.</template>
<template #1>Types from this namespace can be used by a short name.</template>
<template #2>Everything in this file belongs to <code>CookBook.ConsoleApp</code>.</template>
<template #3>The full name is <code>CookBook.ConsoleApp.Menu</code>. <code>RecipeBook</code> comes from the domain.</template>
</v-switch>
</div>

Usually one file contains one type and the namespace follows the folders.

---
class: dense
---

# `using` in more detail

- **Implicit**: `System`, `System.Linq` and others are added by `ImplicitUsings` in the project.
- **Global**: `global using CookBook.Domain;` is valid for the whole project.
- **Alias** solves a conflict of names or shortens a long type:

```csharp
using IngredientList = System.Collections.Generic.List<CookBook.Domain.RecipeIngredient>;
```

- Types from an outer namespace are visible in the inner one: code in `CookBook.Domain.Recipes` can see types from `CookBook.Domain`.

`using` for a namespace has nothing in common with `using` that closes a file, only the word is the same.

---
layout: section
---

# CookBook, Version 1

---
class: large-code
---

# The sample application

`1-simple` in the repository [ICS_IW5_CookBook](https://github.com/nesfit/ICS_IW5_CookBook) uses only what lectures 1 and 2 teach:

<<< ../_snippets/L01/program.cs {all|1|3|4-6}

<CodeSource name="L01/program.cs" />

<div class="callout">
<v-switch at="1">
<template #0>The whole <code>Program.cs</code>, without <code>Main</code>.</template>
<template #1>The class <code>Menu</code> is in this namespace.</template>
<template #2>A call of a static method.</template>
<template #3>A new object, and a call of its method.</template>
</v-switch>
</div>

---
class: large-code
---

# Everything together

```csharp {all|1|3-4|6|7-8}
private static void PrintList(IReadOnlyList<Recipe> recipes)
{
    if (recipes.Count == 0)
        Console.WriteLine("No recipes found.");

    for (var i = 0; i < recipes.Count; i++)
        Console.WriteLine(
            $"{i + 1}. {recipes[i].Name} ({recipes[i].Type})");
}
```

<CodeSource name="L01/print-list"> (shortened)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0>You already understand every line.</template>
<template #1>A method without a result, with one parameter. It only reads the list.</template>
<template #2>A condition.</template>
<template #3>A loop with an index, because the items are numbered.</template>
<template #4>An interpolated string.</template>
</v-switch>
</div>

---

# Common mistakes

- **Copying a reference and expecting a new object:** `var copy = list;`
- **Losing the result:** `name.Trim();` does not change `name`.
- **Integer division:** `1 / 2` is `0`.
- **`double` for money:** use `decimal`.
- **Silencing warnings about `null`** with `!` instead of a check.
- **Numbers without a name:** use an `enum` or a constant.

---

# Check your understanding

1. What is the difference between IL and native code, and who creates them?
2. What does `var` do? Can a variable change its type?
3. A method gets a `List<string>` and calls `Add`. Does the caller see it?
4. What is the difference between `string` and `string?`?
5. Why does `name.ToUpper();` alone do nothing?
6. When would you use `for` and when `foreach`?
7. Why do we need `using` for files when there is a garbage collector?

---

# How C# has changed until 2017

| Version | Year | What it brought |
|---|---|---|
| 1.0 | 2002 | classes, interfaces, delegates, events |
| 2.0 | 2005 | generics, `int?`, iterators |
| 3.0 | 2007 | **LINQ**, lambda expressions, `var` |
| 5.0 | 2012 | **`async` and `await`** |
| 6–7 | 2015–2017 | `?.`, `$""`, tuples, pattern matching |

C# started as a language similar to Java. Generics and LINQ gave it a direction of its own.

---

# How C# has changed since 2019

| Version | Year | What it brought |
|---|---|---|
| 8.0 | 2019 | **nullable reference types**, `switch` expression |
| 9–10 | 2020–2021 | records, `init`, programs without `Main`, file-scoped namespaces |
| 11–12 | 2022–2023 | raw strings, `required`, `[1, 2, 3]`, primary constructors |
| 13–14 | 2024–2025 | `Lock`, `params` collections, `field`, extension members |

Older code works in newer versions, so on the internet you find all styles. [Full history](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-version-history)

---

# References and further reading

- Microsoft, [A tour of the C# language](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/).
- Microsoft, [C# language reference](https://learn.microsoft.com/dotnet/csharp/language-reference/).
- Joseph Albahari, [*C# in a Nutshell*](https://www.albahari.com/nutshell/).
- Jon Skeet, [*C# in Depth*](https://csharpindepth.com/).

Michal Orlíček helped to prepare the original slides.
