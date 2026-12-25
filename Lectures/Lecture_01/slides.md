---
theme: ../_theme
title: Introduction to C#, Visual Studio and .NET
footer: ICS – Lecture 1 – Introduction to C#, Visual Studio and .NET
layout: cover
---

# Introduction to C#, Visual Studio and .NET

## The first program, the tools, the platform and C# 101

Jan Pluskal

<!--
2 h + 1 h of lecture, then the exercise. Start with the organisation of the course; students install the SDK and the IDE in the meantime.
Break after "C# 101", a longer one before the exercise. Checkpoint: reference types start at 18:27.
-->

---

# Lecture Outline

1. The first program
2. Visual Studio and other tools
3. Why .NET, and how the platform works
4. C# 101: data types, variables, parameters
5. Operators, statements, namespaces

Classes, interfaces, delegates and generics come in lecture 2.

At the end of the slides there is a part **for self-study** with questions to check your understanding.

---
layout: section
---

# The First Program

---
clicks: 5
---

# From nothing to a running program

<script setup>
import session from './assets/terminal/hello.cast?raw'
</script>

<Terminal :cast="session" />

The IDE does the same with two buttons.

<!--
One click plays one command. The last one shows the result of the build: a .dll. We come back to it in the part about the platform.
-->

---

# C# as a script

A useful tool can be **one file without a project**:

<<< ./assets/terminal/biggest.cs {all|1|2|5|7-10|12-15}

<div class="callout">
<v-switch at="1">
<template #0>It finds the five biggest files in a folder and draws a chart.</template>
<template #1>On Linux and macOS the file can be started like any other command.</template>
<template #2>A library from NuGet. It is downloaded on the first run.</template>
<template #3>An argument from the command line, or the current folder.</template>
<template #4>All files in all folders, from the biggest one, the first five. This is LINQ, the topic of lecture 6.</template>
<template #5>The library draws the chart.</template>
</v-switch>
</div>

<!--
Do not explain the syntax yet. The point is how much a few lines can do. LINQ and lambda expressions come later.
-->

---
clicks: 6
---

# From a script to a project

<script setup>
import session from './assets/terminal/script.cast?raw'
</script>

<Terminal :cast="session" />

When the script grows, `dotnet project convert` makes a project of it.

<!--
One click plays one command. The arguments of the script are after --, so that dotnet does not take them as its own.
-->

---
class: large-code
---

# Hello World

The template contains one line. The compiler adds the rest, which looks like this:

<<< ./assets/sln/Tests/HelloWorld.cs#classic {all|1|3|5|7|9}

<div class="callout">
<v-switch at="1">
<template #0>You will meet both forms, in the project mostly the long one.</template>
<template #1><code>Console</code> is in the namespace <code>System</code>.</template>
<template #2>Everything in this file belongs to the namespace <code>Tests</code>.</template>
<template #3>All code belongs to a type.</template>
<template #4>The entry point of the program. <code>args</code> are arguments from the command line.</template>
<template #5>A call of a static method, ended by a semicolon.</template>
</v-switch>
</div>

---

# How to read the code on the slides

Most samples are **automated tests**, so what you see compiles and runs.

<<< ./assets/sln/Tests/ValuesAndReferences.cs#value {all|1-3|5-6}

<div class="callout">
<v-switch at="1">
<template #0>A sample is usually a part of one method.</template>
<template #1>The first part does something.</template>
<template #2><code>Assert.Equal(expected, actual)</code> states the result. If it is not true, the test fails.</template>
</v-switch>
</div>

Try them: `dotnet test` in the folder `Lectures/Lecture_01/assets/sln`.

---
layout: section
---

# Introduction to Visual Studio

---

# What is Visual Studio?

An *integrated development environment* (IDE): one program for most of the work on software.

- editor with code completion
- compiler and build of the whole solution
- **debugger**
- running tests
- version control
- designers and many extensions

[Free download](https://visualstudio.microsoft.com/vs/): the **Community** edition is enough for the course. [Installation guide](https://learn.microsoft.com/visualstudio/install/install-visual-studio)

<!--
The choice of workloads during the installation: .NET desktop development and .NET Multi-platform App UI.
-->

---

# What you will find in every IDE

![The main windows of an IDE](./assets/img/ide.svg)

You will see it live in today's exercise.

---

# Which IDE to choose

| Tool | Platform | Good for |
|---|---|---|
| **Visual Studio 2026** | Windows | the whole project, including MAUI |
| **Rider** | Windows, Linux, macOS | the whole project, free licence for students |
| **VS Code** with C# Dev Kit | Windows, Linux, macOS | smaller changes, console, web |

A team does not have to use the same one. The project files are the same for all.

---

# Recommended extensions, services and tools

| Tool | What for |
|---|---|
| **[ReSharper](https://www.jetbrains.com/resharper/)** | inspections with quick fixes, refactoring; built in Rider |
| **[LINQPad](https://www.linqpad.net/)** | trying out an expression, a query or a short program |
| [ILSpy](https://github.com/icsharpcode/ILSpy), [dotPeek](https://www.jetbrains.com/decompiler/) | C# code from a compiled assembly |
| [EF Core Power Tools](https://marketplace.visualstudio.com/items?itemName=ErikEJ.EFCorePowerTools) | a diagram of the database model (lecture 5) |
| **[Azure DevOps](https://azure.microsoft.com/products/devops/)** | repository, tasks and CI for your project |

LINQPad puts an end to those hundreds of console projects called `ConsoleApp42`.

---

# Commit messages people can read

**[Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/)**: the first word says what kind of change it is.

```text
feat(recipes): add filtering by type
fix: do not save a recipe without a name
feat!: remove the old format of recipes
```

- `feat` a new feature, `fix` a corrected bug, `!` a change that breaks something for others
- also `docs`, `test`, `refactor`, `build`, `ci`, `chore`

You will use them in the project. What is built on them is in the part for self-study.

---
layout: section
---

# Why Choose .NET?

---

# Why choose .NET?

- **Productivity**: a modern language, large libraries, errors found by the compiler
- **Almost every platform**: Windows, Linux, macOS, Android, iOS, the browser
- **Performance**: compiled to native code for the processor it runs on
- **Security**: the runtime prevents buffer overflows in ordinary code
- **Large ecosystem**: hundreds of thousands of packages on [NuGet](https://www.nuget.org/)
- **Open source**: [runtime and libraries](https://github.com/dotnet/runtime), [compiler](https://github.com/dotnet/roslyn), [MAUI](https://github.com/dotnet/maui), [EF Core](https://github.com/dotnet/efcore)

<!--
"Ordinary code" means without unsafe and without calling native libraries.
-->

---

# One platform for all kinds of applications

![Applications, languages, libraries, runtime and operating systems](./assets/img/architecture.svg)

---
layout: section
---

# .NET Platform

---

# From source code to a running program

![Compilation of C# to IL and native code](./assets/img/compilation.svg)

Languages can be combined: a C# program can use a library written in F#.

---

# Common Language Runtime

The virtual machine of .NET, similar to the Java Virtual Machine.

- **Compiles** IL to native code just in time (JIT)
- **Manages memory**: you do not call `free`
- **Checks** types and access to arrays: a bug ends with an exception and not with corrupted memory
- **Handles exceptions** in the same way in all languages

An application can also be compiled to native code in advance (*Native AOT*). It starts faster, but some features are limited.

---

# Garbage collector

It keeps objects that can be reached from **roots**: running methods and static fields. Everything else is removed.

![Three generations of the garbage collector](./assets/img/generations.svg)

It takes care of **memory**, not of files and connections. Those you close with `using`.

---

# Standard libraries

| Namespace | What you find there |
|---|---|
| `System` | basic types, console, date and time |
| `System.Collections.Generic` | `List<T>`, `Dictionary<TKey, TValue>` and others |
| `System.Linq` | queries over collections (lecture 6) |
| `System.IO`, `System.Net.Http` | files, network |
| `System.Text.Json` | JSON |
| `System.Threading.Tasks` | asynchronous code (lecture 10) |

Everything else comes from **NuGet**: in the project EF Core for the database, xUnit for tests.

---

# The .NET family

| Name | Period | Today |
|---|---|---|
| **.NET Framework** 1.0–4.8 | since 2002, Windows only | maintained, not developed |
| **.NET Core** 1.0–3.1 | 2016–2019, all platforms | replaced by .NET |
| **.NET** 5 and newer | since 2020, a version every November | **use this one** |

- In this course we use **.NET 11** and **C# 15**.
- When you search for advice, check which version it is for.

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
<template #0>All <code>.cs</code> files in the folder are included automatically.</template>
<template #1>The version of .NET.</template>
<template #2>Warnings about <code>null</code> and the usual <code>using</code> directives. Keep both enabled.</template>
</v-switch>
</div>

---
layout: section
---

# C# 101

---

# Focus on the basics

<div class="grid grid-cols-[1fr_260px] gap-8">
<div>

- Identifiers, keywords, literals, comments
- Data types: value types and reference types
- Variables and parameters
- Operators and expressions
- Statements
- Namespaces

Much of it you know from C. We stop where C# is **different**.

</div>
<div>

![Keep calm and focus on the basics](./assets/img/keep-calm.png)

</div>
</div>

---

# C# is

- **multi-paradigm**: imperative, declarative, functional, generic
- **object-oriented**, based on classes
- **statically and strongly typed**: the compiler knows the type of everything
- **influenced by C++ and Java**
- **alive**: a new version every year

---
class: dense
---

# Identifiers and keywords

| What | Convention | Example |
|---|---|---|
| Class, method, property, constant | PascalCase | `RecipeBook`, `FindByName` |
| Variable, parameter | camelCase | `recipeName` |
| Private field | `_` and camelCase | `_recipes` |
| Interface | `I` and PascalCase | `IRecipeRepository` |

- Upper and lower case are different.
- A **keyword** (`class`, `int`, `return`) can not be a name. With `@` it can: `@class`.
- A **contextual keyword** (`var`, `async`, `record`) has a special meaning only in some places.

[All keywords](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/)

---
class: large-code
---

# Literals

<<< ./assets/sln/Tests/Numbers.cs#suffixes {all|1-5|7-9}

<div class="callout">
<v-switch at="1">
<template #0>Data written in the code.</template>
<template #1>A suffix says the type. Without it: <code>int</code> or <code>double</code>.</template>
<template #2>The underscore only helps the reader. <code>0b</code> is binary, <code>0x</code> hexadecimal.</template>
</v-switch>
</div>

And of course `var hitchhikerConstant = 42;`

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
<template #0>There is also <code>/* */</code>. <b>Do not use block comments!!!</b></template>
<template #1>A comment explains <b>why</b>. What the code does should be clear from the code.</template>
<template #2>Documentation is displayed by the IDE where the method is used.</template>
</v-switch>
</div>

<!--
Break after this slide.
-->

---
layout: section
---

# Datatypes

---

# Two kinds of types

![Assignment of a value type and of a reference type](./assets/img/value-reference.svg)

**The most important picture today.** Most surprises of beginners come from here.

---
class: large-code
---

# How many items has `shopping`?

<<< ./assets/sln/Tests/ValuesAndReferences.cs#predict {all}

<v-click>

<div class="callout">

**2.** `List<string>` is a reference type. `var copy = shopping;` copies the reference, so there is only one list with two names.

</div>

</v-click>

<!--
Let students vote before the click, about a minute.
-->

---

# Value types

- **Simple types**
  - whole numbers: `int`, `long`, `byte`…
  - floating point: `float`, `double`, and high-precision `decimal`
  - `char` and `bool`
- **Enum types**: `enum MeasurementUnit { … }`
- **Struct types**: `struct`, for example `DateTime`, `TimeSpan`, `Guid` (more in lecture 2)
- **Nullable value types**: `int?`, a value or `null`

A variable **contains the data**. An operation on one variable does not affect another one.

---

# Whole numbers

| Type | Size | Range |
|---|---|---|
| `byte` / `sbyte` | 8 bits | 0 to 255 / −128 to 127 |
| `short` / `ushort` | 16 bits | ±32 thousand / 65 thousand |
| **`int`** / `uint` | 32 bits | ±2.1 billion / 4.2 billion |
| **`long`** / `ulong` | 64 bits | ±9.2 × 10¹⁸ / 1.8 × 10¹⁹ |

Unlike in C, the sizes are the same on every platform.

Use `int`. When it is not enough, `long`. The others are for files, network and saving memory.

---
class: large-code
---

# Casting

<<< ./assets/sln/Tests/Numbers.cs#conversions {all|2-3|5-6|8-9}

<div class="callout">
<v-switch at="1">
<template #0>Which conversions need a cast?</template>
<template #1><b>Implicit</b>: the target has the range of the source. Whole numbers also convert to floating point.</template>
<template #2><b>Explicit</b>: to a smaller type, and from floating point to whole numbers.</template>
<template #3>Here the cast cuts off without a warning. It does not round.</template>
</v-switch>
</div>

Between `decimal` and `double` you always need a cast.

<!--
int to float is implicit, but a large int may lose digits. A cast from decimal to int throws OverflowException when the value does not fit.
-->

---
clicks: 4
---

# Habits from C

<script setup>
import session from './assets/terminal/compile-errors.cast?raw'
</script>

<Terminal :cast="session" />

<!--
One click plays one command. Ask about the errors before the second one, it highlights the wrong lines. The third one highlights what was changed. Three errors: a number is not a condition, short + short is int, a local variable without a value.
-->

---
class: large-code
---

# Small types have no arithmetic

<<< ./assets/sln/Tests/Numbers.cs#small {all|3|4}

`byte`, `sbyte`, `short` and `ushort` are converted to `int` before every operation.

Division works like in C, **the types decide**:

<<< ./assets/sln/Tests/Numbers.cs#division {all|1|2}{at:3}

---
class: large-code
---

# Numerical overflow

<<< ./assets/sln/Tests/Numbers.cs#overflow {all|3-4|6}

<div class="callout">
<v-switch at="1">
<template #0>What comes after the largest <code>int</code>?</template>
<template #1>The smallest one. By default an overflow is <b>silent</b>.</template>
<template #2>With <code>checked</code> it throws an exception. It can be enabled for the whole project.</template>
</v-switch>
</div>

---

# Decimal numbers

| Type | Size | Precision | Use for |
|---|---|---|---|
| `float` | 32 bits | about 7 digits | graphics, large arrays |
| **`double`** | 64 bits | about 15 digits | measurements, calculations |
| **`decimal`** | 128 bits | 28 digits | money, amounts |

- `float` and `double` are stored in **binary** form. Only sums of powers of two are exact: 0.5 or 0.75, but not 0.1.
- `decimal` is stored in decimal form. The range is smaller, about ±7.9 × 10²⁸.

---
class: large-code
---

# Precision loss

<<< ./assets/sln/Tests/Numbers.cs#precision {all|1|2|4}

Do not compare `double` with `==`. Use a tolerance.

`decimal` is not exact for everything either:

<<< ./assets/sln/Tests/Numbers.cs#decimal {all|1-2|4}{at:4}

---
class: large-code
---

# Character type

<<< ./assets/sln/Tests/Numbers.cs#char {all|2|3}

- One `char` is 16 bits, a unit of UTF-16. An emoji 🍋 takes two of them.
- A character is in single quotes, a string in double quotes.

---
class: large-code
---

# Boolean type

<<< ./assets/sln/Tests/Expressions.cs#umbrella {all|2}

- Only `true` and `false`. **Nothing can be cast to `bool`**: write `if (count > 0)`.
- `&&` and `||` evaluate the right side only if it is needed:

<<< ./assets/sln/Tests/Expressions.cs#short-circuit {all|2}{at:2}

---

# Enum

**Do not use magic values!** Give them a name:

<<< ../_snippets/L01/measurement-unit.cs {all}

<CodeSource name="L01/measurement-unit.cs" />

- Internally it is an `int`, here 0 to 4. You can choose the numbers: `Ten = 10`.
- `MeasurementUnit.Ml.ToString()` returns `"Ml"`.
- `(MeasurementUnit)42` compiles. Check values that come from outside.

---
class: large-code
---

# Nullable value types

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

# Reference types

- **Class types**: `object`, `string`, your own `class` and `record`
- **Array types**: `int[]`, `int[,]`
- **Interface types**: a contract that a class fulfils
- **Delegate types**: a variable that contains a method

A variable contains a **reference** to the data, or `null`.

`object` is the base of all types, even of `int`. Classes, interfaces and delegates are the topic of lecture 2.

---
class: large-code
---

# What is in `name`?

<<< ./assets/sln/Tests/Texts.cs#predict {all}

<v-click>

<div class="callout">

**`"soup"`.** A string never changes. `ToUpper` returns a **new** string and nobody has stored it.

</div>

</v-click>

---
class: large-code
---

# String

<<< ./assets/sln/Tests/Texts.cs#immutable {all|2-3|5-6}

- A sequence of characters, a **reference** type, always **immutable**
- `==` compares the **text**, not the references

---
class: large-code
---

# Joining strings

`"a" + 5` is `"a5"`. More readable is an expression in braces:

<<< ./assets/sln/Tests/Texts.cs#formatting {all|4|5|6-8}

<div class="callout">
<v-switch at="1">
<template #0>Three more ways to write a string.</template>
<template #1><b>Interpolated</b> string.</template>
<template #2><b>Verbatim</b> string: good for paths and regular expressions.</template>
<template #3><b>Raw</b> string: good for JSON and other code.</template>
</v-switch>
</div>

---
class: large-code
---

# Many strings in a loop

`text += item` in a loop copies the whole text again and again. Use `StringBuilder`:

<<< ./assets/sln/Tests/Texts.cs#builder {all|1|3-4|6}

For a few strings in one expression `+` or `$""` is fine.

---
class: large-code
---

# Array

A **fixed** number of items of the same type, stored one after another.

<<< ./assets/sln/Tests/Collections.cs#array {all|1-2|4-5|6-7|9}

New arrays contain default values. `int[][]` is an array of arrays.

---
class: large-code
---

# List

An array that can grow. In most cases this is what you want.

<<< ./assets/sln/Tests/Collections.cs#list {all|1-3|5|7-8}

`List<string>` is a *generic* type: a list of strings. More in lecture 2, other collections in lecture 6.

---
class: large-code
---

# Nullable reference types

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

<!--
End of the first two hours. The third hour starts with variables.
-->

---
layout: section
---

# Variables

---
class: large-code
---

# Variables

The type determines the size in memory, the range of values and the allowed operations.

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
<template #3>This is true for local variables of <b>all</b> types, value and reference.</template>
</v-switch>
</div>

---

# Stack and heap

- **Stack**: local variables and parameters of running methods. It is released when a method ends.
- **Heap**: objects. They are released by the garbage collector.

**It is not true that value types are always on the stack.** A number that is a field of an object is on the heap inside this object.

What you can rely on is the behaviour: a value is **copied**, an object is **shared**.

---
class: large-code
---

# Default values

Fields and array items are initialized for you, **local variables are not**.

<<< ./assets/sln/Tests/ValuesAndReferences.cs#field {all|1}

<<< ./assets/sln/Tests/ValuesAndReferences.cs#default {all|1-3|4|6-7}{at:2}

---
layout: section
---

# Parameters

---

# Passing parameters

| Keyword | The method | Before the call |
|---|---|---|
| none (**value**) | gets a copy | must have a value |
| `ref` | may read and change the variable | must have a value |
| `in` | may only read it | must have a value |
| `out` | must assign it | need not have a value |

You will write `ref` and `in` rarely, but you will often call methods with `out`.

<!--
`in` saves copying of large structs. The compiler may still create a hidden copy.
-->

---
class: large-code
---

# What is in `result`?

<<< ./assets/sln/Tests/Parameters.cs#predict {all}

<<< ./assets/sln/Tests/Parameters.cs#predict-call {all}

<v-click>

<div class="callout">

**`"test"`.** The method gets a copy of the **reference**. `Append` changes the shared object, `builder = null` only the copy.

</div>

</v-click>

---
class: large-code
---

# `ref` and `in`

`ref`: the method works directly with the variable of the caller.

<<< ./assets/sln/Tests/Parameters.cs#ref {all}

<<< ./assets/sln/Tests/Parameters.cs#ref-call {all|2-3}{at:1}

`in`: the same, but only for reading.

<<< ./assets/sln/Tests/Parameters.cs#in {all|3}{at:2}

---
class: large-code
---

# `out`

<<< ./assets/sln/Tests/Parameters.cs#out {all|1|4-5}

<<< ./assets/sln/Tests/Parameters.cs#out-call {all|1}{at:3}

You will meet it in methods called `Try…`, which return whether they succeeded:

<<< ./assets/sln/Tests/Parameters.cs#try-parse {all|1}{at:4}

---
class: large-code
---

# Any number of arguments

<<< ./assets/sln/Tests/Parameters.cs#params {all|1|4-5}

<<< ./assets/sln/Tests/Parameters.cs#params-call {all|1-2}{at:3}

`params` can only be the last parameter.

---
class: large-code
---

# Optional and named parameters

<<< ./assets/sln/Tests/Parameters.cs#optional {all|1}

<<< ./assets/sln/Tests/Parameters.cs#optional-call {all|1|2|3}{at:2}

- They reduce the number of overloads.
- A name also helps where the meaning of a value is not clear: `Save(recipe, overwrite: true)`.

---
layout: section
---

# Operators and Expressions

---

# Operators

| Kind | Operators |
|---|---|
| Arithmetic | `+  -  *  /  %  ++  --` |
| Comparison | `==  !=  <  >  <=  >=` |
| Logical | `&&  \|\|  !` |
| Conditional | `condition ? a : b` |
| Type | `is  as  (int)x  typeof  nameof` |

If you are not sure about priority, **use parentheses**. The reader will not be sure either.

---
class: large-code
---

# Assignment is an expression

<<< ./assets/sln/Tests/Expressions.cs#assignment {all|1-3|5|6-7}

Do not combine `++` with other operations. Two lines are easier to read.

---
layout: section
---

# Statements

---
class: large-code
---

# Selection: `if`

<<< ./assets/sln/Tests/Selection.cs#if {all|3-4|5-8}

For a choice between two values there is the conditional operator:

<<< ./assets/sln/Tests/Selection.cs#ternary {all|2}{at:3}

---

# Selection: `switch`

<<< ./assets/sln/Tests/Selection.cs#switch {all|3-8|9-10|11-12}

<div class="callout">
<v-switch at="1">
<template #0>The names of playing cards.</template>
<template #1>Every case ends with <code>return</code>, <code>break</code> or <code>throw</code>. It can not fall through as in C.</template>
<template #2>If you want to continue in another case, you have to say it.</template>
<template #3><code>default</code> is for all other values.</template>
</v-switch>
</div>

---
class: large-code
---

# Selection: `switch` expression

The same cards, but it **returns a value**:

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

# Loops: `foreach` and `for`

`foreach` when you need the items. In C it does not exist, here you will use it most:

<<< ./assets/sln/Tests/Loops.cs#foreach {all|3-4}

`for` when you also need the index:

<<< ./assets/sln/Tests/Loops.cs#for {all|3-4}{at:2}

You can not add or remove items of a list while going through it with `foreach`.

---
class: large-code
---

# Loops: `while` and `do while`

`while` may not run at all, `do while` runs at least once. Both are the same as in C:

<<< ./assets/sln/Tests/Loops.cs#while {all|2-3}

<<< ./assets/sln/Tests/Loops.cs#do-while {all|2-5}{at:2}

---
class: large-code
---

# Jumps: `break` and `continue`

<<< ./assets/sln/Tests/Loops.cs#jumps {all|5-6|8-9|11,14}

- `return` ends the whole method.
- `goto` exists too and leads to [spaghetti code](https://en.wikipedia.org/wiki/Spaghetti_code). Do not use it.

---
class: large-code
---

# Jumps: `throw`

An exception reports that the method can not do its work:

<<< ./assets/sln/Tests/Loops.cs#throw {all|3-4|6}

<<< ./assets/sln/Tests/Loops.cs#throw-test {all|2|3}{at:3}

How to catch exceptions is in lecture 2.

---
class: large-code
---

# Other: `using` closes what you have opened

<<< ./assets/sln/Tests/Resources.cs#using {all|1-4|6}

- It works for types with `IDisposable`: files, connections, database contexts.
- The object is closed **even if an exception is thrown**.

`lock` protects data used by several threads. There is a sample for self-study, more in lecture 10.

---
layout: section
---

# Namespaces

---
class: large-code
---

# Namespaces group types

The full name is long:

<<< ./assets/sln/Tests/Namespaces.cs#full-name {all}

With the directive `using` you can write only the short one:

<<< ./assets/sln/Tests/Namespaces.cs#using {all}

<<< ./assets/sln/Tests/Namespaces.cs#short-name {all}

`using` for a namespace has nothing in common with `using` that closes a file, only the word is the same.

---
class: large-code
---

# Your own namespace

```csharp {all|1|3|5}
using CookBook.Domain;

namespace CookBook.ConsoleApp;

internal class Menu(RecipeBook recipeBook)
```

<CodeSource name="L01/menu-start"> (only the beginning)</CodeSource>

<div class="callout">
<v-switch at="1">
<template #0>One file usually contains one type and the namespace follows the folders.</template>
<template #1>Types from this namespace can be used by a short name.</template>
<template #2>Valid for the whole file. In older code you will see <code>namespace X { … }</code>.</template>
<template #3>The full name is <code>CookBook.ConsoleApp.Menu</code>. <code>RecipeBook</code> comes from the domain.</template>
</v-switch>
</div>

- The same namespace can be in many files.
- `ImplicitUsings` in the project add `System`, `System.Linq` and others for you.

---

# What to remember

- C# is compiled to **IL**, the **CLR** compiles it to native code and manages memory.
- A value is **copied**, an object is **shared**.
- `string` never changes.
- `?` says that a value may be missing. Take the warnings seriously.
- Prefer `foreach`, the `switch` expression and `$""`.

**Next: the exercise.** We write a command line application for CookBook, find a bug in it with the debugger and start a project in Azure DevOps.

---
layout: section
---

# For Self-Study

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

# Common mistakes

- **Copying a reference and expecting a new object:** `var copy = list;`
- **Losing the result:** `name.Trim();` does not change `name`.
- **Integer division:** `1 / 2` is `0`.
- **`double` for money:** use `decimal`.
- **Silencing warnings about `null`** with `!` instead of a check.
- **Numbers without a name:** use an `enum` or a constant.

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
class: dense
---

# Versions of your application

**[Semantic Versioning](https://semver.org)** says what an update may break:

| Part of `2.4.1` | Increases when | Commit |
|---|---|---|
| **major** `2` | something incompatible changes | `feat!` |
| **minor** `4` | a feature is added | `feat` |
| **patch** `1` | an error is fixed | `fix` |

- **[semantic-release](https://semantic-release.gitbook.io/semantic-release/)** computes the version from the commits and publishes the package. It removes the connection between human emotions and version numbers.
- **Branches:** GitFlow has long-lived branches `develop` and `release`. For your project it is enough to have one main branch and a short branch for every change.

---
class: large-code
---

# Bitwise operations

<<< ./assets/sln/Tests/Numbers.cs#bitwise {all}

There is also `~` for negation and `>>` for a shift to the right.

---
class: large-code
---

# `lock`: one thread at a time

<<< ./assets/sln/Tests/Resources.cs#lock {all|1|6-9}

<<< ./assets/sln/Tests/Resources.cs#lock-test {all|1-3}{at:3}

`_count++` is a read, an addition and a write. Without the lock some increments get lost.

---
class: dense
---

# More about namespaces

- Types from an outer namespace are visible in the inner one: code in `CookBook.Domain.Recipes` can see types from `CookBook.Domain`.
- `global using CookBook.Domain;` is valid for the whole project.
- An **alias** solves a conflict of names or shortens a long type:

```csharp
using IngredientList = System.Collections.Generic.List<CookBook.Domain.RecipeIngredient>;
```

- Nested namespaces in braces are the same as a name with dots: `namespace Outer.Inner`.

---

# The history of C#

| Version | Year | What it brought |
|---|---|---|
| 1.0 | 2002 | classes, interfaces, delegates, events |
| 2.0 | 2005 | generics, `int?`, iterators |
| 3.0 | 2007 | **LINQ**, lambda expressions, `var` |
| 4.0 | 2010 | `dynamic`, optional and named arguments |
| 5.0 | 2012 | **`async` and `await`** |
| 6–7 | 2015–2017 | `?.`, `$""`, tuples, pattern matching |

At first it looked a lot like Java. Generics and LINQ gave it a direction of its own.

---

# The history of C# since 2019

| Version | Year | What it brought |
|---|---|---|
| 8 | 2019 | **nullable reference types**, `switch` expression |
| 9–10 | 2020–2021 | records, `init`, programs without `Main`, `namespace X;` |
| 11–12 | 2022–2023 | raw strings, `required`, `[1, 2, 3]`, primary constructors |
| 13–14 | 2024–2025 | `Lock`, `params` collections, `field`, extension members |
| 15 | 2026 | union types |

Older code works in newer versions, so on the internet you find all styles. [Full history](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-version-history)

---

# References

- Microsoft, [A tour of the C# language](https://learn.microsoft.com/dotnet/csharp/tour-of-csharp/).
- Microsoft, [C# language reference](https://learn.microsoft.com/dotnet/csharp/language-reference/).
- Microsoft, [Visual Studio documentation](https://learn.microsoft.com/visualstudio/).
- Joseph Albahari, [*C# in a Nutshell*](https://www.albahari.com/nutshell/).
- Jon Skeet, [*C# in Depth*](https://csharpindepth.com/).

**Credits:** Michal Orlíček, for the preparation of the original slides.
