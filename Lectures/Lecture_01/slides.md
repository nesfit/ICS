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
2 h + 1 h of lecture, then the exercise. Start with the organisation of the course (lecture 0, about ten minutes); students install the SDK and the IDE in the meantime.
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

<!--
The first half is about tools and the platform, the second one about the language. Tell students not to write everything down: the slides and all the samples are on the web.
-->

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
We start with a program and not with theory. One click plays one command.

[click] One command creates a project from a template.

[click] It is an ordinary folder. Nothing is hidden in the IDE.

[click] This is the whole program: one line. Compare it with the first program in C.

[click] Run also compiles. That is why the first run takes a moment.

[click] The result of the build is a .dll. We come back to it in the part about the platform.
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
Do not explain the syntax yet. The point is how much a few lines can do. Ask how long the same program would be in C.

[click] A line for the system, the compiler ignores it.

[click] We use the work of somebody else. No download page and no installation.

[click] The question mark works like in C.

[click] Read it aloud from the top, it is almost an English sentence. Lambda expressions come in lecture 2.

[click] We only add the values. The library takes care of colours and widths.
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
Now we run it. One click plays one command.

[click] The arguments of the script are after --, so that dotnet does not take them as its own.

[click] We allow the file to be started, as with any script on Linux.

[click] And now it looks like any other command.

[click] The script has grown, so we make a project of it. Nothing has to be rewritten.

[click] The code and the file of the project.

[click] The line with the package has moved from the code to the project.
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

<!--
Where is Main? The compiler has written it for us. This is what older code and most tutorials look like.

[click] Similar to include in C, but nothing is copied into the file.

[click] A kind of surname, so that two classes with the same name can live together.

[click] In C a function can stand alone, here it always belongs to a type.

[click] Args contains only the arguments. The name of the program is not the first one, as it is in C.

[click] The only line that does something.
-->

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

You will also see `Assert.Throws<X>(() => code)`: this code has to end with the exception `X`.

Try them: `dotnet test` in the folder `Lectures/Lecture_01/assets/sln`.

<!--
Explain it now, you will see it on almost every slide.

[click] Read the code first and guess what happens.

[click] Then check your guess. The first value is what we expect, the second one is what we got.
-->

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
Ask who has already used it. During the installation choose two workloads: .NET desktop development and .NET Multi-platform App UI. The most valuable part is the debugger, we will use it today.
-->

---

# What you will find in every IDE

![The main windows of an IDE](./assets/img/ide.svg)

You will see it live in today's exercise.

<!--
Only show where things are: files, code, errors, output. Do not describe every window, the exercise will do it.
-->

---

# Which IDE to choose

| Tool | Platform | Good for |
|---|---|---|
| **Visual Studio 2026** | Windows | the whole project, including MAUI |
| **Rider** | Windows, Linux, macOS | the whole project, free licence for students |
| **VS Code** with C# Dev Kit | Windows, Linux, macOS | smaller changes, console, web |

A team does not have to use the same one. The project files are the same for all.

<!--
The team can mix them. Warn those with macOS or Linux: the Windows version of the MAUI application needs Windows. For the project we do not recommend VS Code alone.
-->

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

<!--
Two names to remember for today: ReSharper, because it teaches you better C#, and Azure DevOps, because the project will be there. LINQPad is for the moment when you want to try one line.
-->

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
Choose two points and give an example from your practice. "Ordinary code" means without unsafe and without calling native libraries.
-->

---

# One platform for all kinds of applications

![Applications, languages, libraries, runtime and operating systems](./assets/img/architecture.svg)

<!--
Read the picture from the bottom: the system, the runtime, the libraries, and the applications at the top. In this course we go straight up to a mobile and desktop application.
-->

---
layout: section
---

# .NET Platform

---

# From source code to a running program

![Compilation of C# to IL and native code](./assets/img/compilation.svg)

Languages can be combined: a C# program can use a library written in F#.

<!--
Two compilations. The first one is on your computer and its result is the same for all systems. The second one is on the computer of the user, for its processor. The .dll from the first demo is the yellow box.
-->

---

# Common Language Runtime

The virtual machine of .NET, similar to the Java Virtual Machine.

- **Compiles** IL to native code just in time (JIT)
- **Manages memory**: you do not call `free`
- **Checks** types and access to arrays: a bug ends with an exception and not with corrupted memory
- **Handles exceptions** in the same way in all languages

An application can also be compiled to native code in advance (*Native AOT*). It starts faster, but some features are limited.

<!--
The program does not run directly on the system, somebody watches over it. Compare it with C: writing outside of an array is an exception here, not a security hole.
-->

---

# Garbage collector

It keeps objects that can be reached from **roots**: running methods and static fields. Everything else is removed.

![Three generations of the garbage collector](./assets/img/generations.svg)

It takes care of **memory**, not of files and connections. Those you close yourself, see lecture 2.

<!--
Most objects live only for a short time. That is why the youngest generation is cleaned often and quickly, the oldest one rarely. You do not have to do anything, but an object in a static list stays there until you remove it.
-->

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

<!--
Not to be learned by heart. The message is: before you write something, look whether it already exists.
-->

---

# The .NET family

| Name | Period | Today |
|---|---|---|
| **.NET Framework** 1.0–4.8 | since 2002, Windows only | maintained, not developed |
| **.NET Core** 1.0–3.1 | 2016–2019, all platforms | replaced by .NET |
| **.NET** 5 and newer | since 2020, a version every November | **use this one** |

- In this course we use **.NET 11** and **C# 15**.
- When you search for advice, check which version it is for.

<!--
The names are confusing, so remember the last row. An answer on the internet about .NET Framework may be ten years old.
-->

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

<!--
Three words that we will use the whole semester. The solution contains projects, a project becomes an assembly.

[click] You will change it once a year.

[click] Leave them on. The first one finds errors with null, the second one saves lines at the beginning of files.
-->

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

<!--
Ask who knows C. We will go quickly through what is the same and slow down where it is different.
-->

---

# C# is

- **multi-paradigm**: imperative, declarative, functional, generic
- **object-oriented**, based on classes
- **statically and strongly typed**: the compiler knows the type of everything
- **influenced by C++ and Java**
- **alive**: a new version every year

<!--
The most important word for you is "statically typed": many errors are found before the program runs. The last point means that you should check the date of what you read.
-->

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

<!--
Conventions are not decoration. A reader knows from the first letter whether it is a method, a parameter or a field. The IDE warns you when you break them. The assignment of the project adds one more: names are in English.
-->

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

<!--
We go through them quickly, there are only a few differences from C.

[click] The one to remember is m for decimal, we will use it for money. Without it the compiler complains.

[click] All three are ordinary numbers. The compiler throws the underscore away.
-->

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
Which comments are useful?

[click] The code says that the timer starts in ten minutes. Only the comment says why.

[click] Hover over the method in the IDE and you see this text. Break after this slide.
-->

---
layout: section
---

# Datatypes

---

# Two kinds of types

![Assignment of a value type and of a reference type](./assets/img/value-reference.svg)

**The most important picture today.** Most surprises of beginners come from here.

<!--
Take your time here. On the left there are two boxes with two numbers. On the right there are two arrows to one object. Come back to this picture whenever something surprises you.
-->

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

[click] Return to the picture: we have copied the arrow, not the list. Ask how to get a real copy. One way is [.. shopping].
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

<!--
The left side of the picture. Point out that a struct is here and not with classes. In C++ the difference between them is small, here it is essential.
-->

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

<!--
Nobody remembers the numbers. Remember that int ends at two billion: enough for recipes, not for the number of people or for bytes on a disk.
-->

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
The rule: when nothing can be lost, it is automatic.

[click] Every int fits into a long. An int also becomes a double. Only with float a large int may lose digits.

[click] Something can be lost, so you have to say that you know about it.

[click] Three, not four. And 300 does not fit into a byte, so 44 is left. No error. A cast from decimal to int would throw OverflowException.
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
A program written by somebody who knows C. There are three errors in it. One click plays one command.

[click] Ask about the errors before the next click.

[click] A number is not a condition, short plus short is int, a local variable has no value. The wrong lines are highlighted.

[click] The same three lines after the correction.

[click] It runs. The compiler has found all three before the first run.
-->

---
class: large-code
---

# Small types have no arithmetic

<<< ./assets/sln/Tests/Numbers.cs#small {all|3|4}

`byte`, `sbyte`, `short` and `ushort` are converted to `int` before every operation.

Division works like in C, **the types decide**:

<<< ./assets/sln/Tests/Numbers.cs#division {all|1|2}{at:3}

<!--
The second error from the previous slide.

[click] The variables are short, but the sum is int. It does not depend on the values.

[click] You confirm that the result fits.

[click] Two integers give an integer. The most common mistake when counting averages.

[click] One of them is a double, so the result is a double too.
-->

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

<!--
Ask what comes after the largest int.

[click] The smallest one. A bank account could become negative and nobody would notice.

[click] When it matters, ask for a check. The program ends with an exception and you know where.
-->

---

# Decimal numbers

| Type | Size | Precision | Use for |
|---|---|---|---|
| `float` | 32 bits | about 7 digits | graphics, large arrays |
| **`double`** | 64 bits | about 15 digits | measurements, calculations |
| **`decimal`** | 128 bits | 28 digits | money, amounts |

- `float` and `double` are stored in **binary** form. Only sums of powers of two are exact: 0.5 or 0.75, but not 0.1.
- `decimal` is stored in decimal form. The range is smaller, about ±7.9 × 10²⁸.

<!--
One sentence is enough: decimal for money, double for everything measured. Ask who can write one third in decimal numbers exactly. A computer has the same problem with 0.1.
-->

---
class: large-code
---

# Precision loss

<<< ./assets/sln/Tests/Numbers.cs#precision {all|1|2|4}

Do not compare `double` with `==`. Use a tolerance.

`decimal` is not exact for everything either:

<<< ./assets/sln/Tests/Numbers.cs#decimal {all|1-2|4}{at:4}

<!--
Ask whether 0.1 plus 0.2 is 0.3.

[click] In double it is not. The same as in C, Python or JavaScript.

[click] In decimal it is. That is why shops count with it.

[click] When you need to compare doubles, say how big a difference you accept.

[click] Decimal is not a miracle, one sixth does not end.

[click] So the result is not exactly one. Round amounts of money, and decide where.
-->

---
class: large-code
---

# Character type

<<< ./assets/sln/Tests/Numbers.cs#char {all|2|3}

- One `char` is 16 bits, a unit of UTF-16. An emoji 🍋 takes two of them.
- A character is in single quotes, a string in double quotes.

<!--
A character is a number with a different face, as in C.

[click] To a number: no cast.

[click] Back to a character: with a cast. Mention that one emoji has the length of two.
-->

---
class: large-code
---

# Boolean type

<<< ./assets/sln/Tests/Expressions.cs#umbrella {all|2}

- Only `true` and `false`. **Nothing can be cast to `bool`**: write `if (count > 0)`.
- `&&` and `||` evaluate the right side only if it is needed:

<<< ./assets/sln/Tests/Expressions.cs#short-circuit {all|2}{at:2}

<!--
When do we take an umbrella?

[click] Read it aloud: it is not windy, and it is rainy or sunny. In C this would work with numbers too, here only with bool.

[click] The order matters. If the name is null, the right side does not run and there is no exception.
-->

---

# Enum

**Do not use magic values!** Give them a name:

<<< ../_snippets/L01/measurement-unit.cs {all}

<CodeSource name="L01/measurement-unit.cs" />

- Internally it is an `int`, here 0 to 4. You can choose the numbers: `Ten = 10`.
- `MeasurementUnit.Ml.ToString()` returns `"Ml"`.
- `(MeasurementUnit)42` compiles. Check values that come from outside.

<!--
What does unit 3 mean? Nobody knows. Teaspoon is clear, and the IDE offers the other values. Show the last point: a number from a file or a web may not be in the list.
-->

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

<!--
Ask how to write that a recipe has no rating yet. In C it would be minus one, and somebody would count it in the average.

[click] The question mark adds one more value: nothing.

[click] The two question marks are read "or else".

[click] Value is only for the case when you are sure. Otherwise you get an exception.
-->

---

# Reference types

- **Class types**: `object`, `string`, your own `class` and `record`
- **Array types**: `int[]`, `int[,]`
- **Interface types**: a contract that a class fulfils
- **Delegate types**: a variable that contains a method

A variable contains a **reference** to the data, or `null`.

`object` is the base of all types, even of `int`. Classes, interfaces and delegates are the topic of lecture 2.

<!--
The right side of the picture. We mostly write classes, that is lecture 2. Today we need strings, arrays and lists.
-->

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

<!--
Let students vote.

[click] Still soup. Every method of a string returns a new one. When you do not store it, it is lost.
-->

---
class: large-code
---

# String

<<< ./assets/sln/Tests/Texts.cs#immutable {all|2-3|5-6}

- A sequence of characters, a **reference** type, always **immutable**
- `==` compares the **text**, not the references

<!--
The same example, this time as a rule.

[click] The line is not an error, it only has no effect. That is why it is so hard to find.

[click] This is the correct form. The variable points to a new string, the old one waits for the garbage collector.
-->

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

<!--
Plus works, but with three values it is hard to read.

[click] This is the one you will use every day.

[click] For paths on Windows, where every backslash would have to be written twice.

[click] Three quotes. You can paste JSON as it is, and the indentation is removed.
-->

---
class: large-code
---

# Many strings in a loop

`text += item` in a loop copies the whole text again and again. Use `StringBuilder`:

<<< ./assets/sln/Tests/Texts.cs#builder {all|1|3-4|6}

For a few strings in one expression `+` or `$""` is fine.

<!--
Because a string never changes, every += creates a new one. With ten thousand items it is slow.

[click] An object that can grow.

[click] We only add to the end, nothing is copied again and again.

[click] At the end one string is made of it. Do not use it for three words, it would only be harder to read.
-->

---
class: large-code
---

# Array

A **fixed** number of items of the same type, stored one after another.

<<< ./assets/sln/Tests/Collections.cs#array {all|1-2|4-5|6-7|9}

New arrays contain default values. `int[][]` is an array of arrays.

<!--
Like in C, but an array knows its length.

[click] Values in square brackets, or only the size. A comma means more dimensions.

[click] Length is a part of the array, you do not pass it separately.

[click] Counting from the end with a hat, and a range with two dots. The end of a range is not included.

[click] In C this would read somebody else's memory. Here it is an exception.
-->

---
class: large-code
---

# List

An array that can grow. In most cases this is what you want.

<<< ./assets/sln/Tests/Collections.cs#list {all|1-3|5|7-8}

`List<string>` is a *generic* type: a list of strings. More in lecture 2.

<!--
When you do not know how many items there will be, and usually you do not.

[click] Remove looks for the value, not for the index.

[click] The order is kept.

[click] Two dots put all items of one collection into another one. We have seen it as a way to make a copy.
-->

---

# Which collection to choose

| | Good for | Find an item |
|---|---|---|
| `List<T>` | items in an order, **the usual choice** | goes through all of them |
| `Dictionary<TKey, TValue>` | a value found by its key | at once |
| `HashSet<T>` | every item only once | at once |

<<< ./assets/sln/Tests/Collections.cs#dictionary {all|1|2|3}

<<< ./assets/sln/Tests/Collections.cs#set {all|1|2}{at:4}

They all work with `foreach` and have `Count`. Queries over them are in lecture 6.

<!--
When you hesitate, take a List. The others are for searching. Ask what is faster when you look for one recipe in a million.

[click] The key is in the square brackets, here a text instead of a number.

[click] The same way of writing adds a new price and changes the old one.

[click] Asking for a missing key by brackets throws an exception. TryGetValue only answers no.

[click] Every item is there only once.

[click] Adding the second lemon is not an error, Add only says that nothing has changed.
-->

---
class: large-code
---

# Nullable reference types

Access to a member of `null` ends with `NullReferenceException`. The compiler helps to prevent it:

<<< ./assets/sln/Tests/Nulls.cs#nullable-reference {all|1|3|5-8}

- `string` means **never null**, `string?` means **may be null**.
- These are only warnings. **Do not ignore them** and do not silence them with `!`.

<!--
The most common exception of all. C# tries to find it before the program runs.

[click] The question mark is a promise to the reader: null may come here.

[click] Without a check you get a warning. The compiler remembers where the value came from.

[click] After the check the warning is gone. The compiler understands the if.
-->

---

# Operators for `null`

<<< ./assets/sln/Tests/Nulls.cs#operators {all|3|4|5}

| Operator | Meaning |
|---|---|
| `a?.B` | `null` if `a` is `null`, otherwise `a.B` |
| `a ?? b` | `a`, or `b` if `a` is `null` |
| `a ??= b` | assigns `b` if `a` is `null` |

<!--
Three short forms instead of an if.

[click] If there is nobody to ask, the answer is null.

[click] Or else. We know it from the rating.

[click] Fill it in only when it is empty. End of the first two hours, the third hour starts with variables.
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

<!--
Four ways to declare something.

[click] Both variables have a fixed type. Try to put a number into name and the compiler refuses.

[click] The same as in CookBook: a rule with a name instead of the number ten somewhere in the code.

[click] In C there would be a random value, here it does not compile.
-->

---

# Stack and heap

- **Stack**: local variables and parameters of running methods. It is released when a method ends.
- **Heap**: objects. They are released by the garbage collector.

**It is not true that value types are always on the stack.** A number that is a field of an object is on the heap inside this object.

What you can rely on is the behaviour: a value is **copied**, an object is **shared**.

<!--
Ask what they have heard about the stack. The usual sentence "value types are on the stack" is wrong. For daily work you need only the last line: copied, or shared.
-->

---
class: large-code
---

# Default values

Fields and array items are initialized for you, **local variables are not**.

<<< ./assets/sln/Tests/ValuesAndReferences.cs#field {all|1}

<<< ./assets/sln/Tests/ValuesAndReferences.cs#default {all|1-3|4|6-7}{at:2}

<!--
Who gives a value to a variable when you do not?

[click] A field of an object gets zero.

[click] Zero, false, the zero character.

[click] For a string it is null, not an empty text.

[click] A new array is full of zeros. An array of strings is full of nulls.
-->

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
Without a keyword everything is copied, and for an object it is the reference that is copied. We will look at three of them. `in` saves copying of large structs, the compiler may still create a hidden copy.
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

<!--
Let students vote. It connects two things: a reference and a copy.

[click] Test. Both variables point to one object, so Append is visible. Null was written only into the copy of the reference.
-->

---
class: large-code
---

# `ref` and `in`

`ref`: the method works directly with the variable of the caller.

<<< ./assets/sln/Tests/Parameters.cs#ref {all}

<<< ./assets/sln/Tests/Parameters.cs#ref-call {all|2-3}{at:1}

`in`: the same, but only for reading.

<<< ./assets/sln/Tests/Parameters.cs#in {all|3}{at:2}

<!--
Now without a copy.

[click] The word ref is on both sides, so the reader of the call can see that the variable may change.

[click] Only for reading. You will meet it with large structs, you do not have to write it.
-->

---
class: large-code
---

# `out`

<<< ./assets/sln/Tests/Parameters.cs#out {all|1|4-5}

<<< ./assets/sln/Tests/Parameters.cs#out-call {all|1}{at:3}

You will meet it in methods called `Try…`, which return whether they succeeded:

<<< ./assets/sln/Tests/Parameters.cs#try-parse {all|1}{at:4}

<!--
A method can return only one value. This is the older way to return more of them, in lecture 2 we will see tuples.

[click] Out: the method promises to fill it in.

[click] If one of these lines were missing, the method would not compile.

[click] The variables are declared directly in the call.

[click] This is why we show it. It returns whether it succeeded, and the number is in out. You will use it in the exercise.
-->

---
class: large-code
---

# Any number of arguments

<<< ./assets/sln/Tests/Parameters.cs#params {all|1|4-5}

<<< ./assets/sln/Tests/Parameters.cs#params-call {all|1-2}{at:3}

`params` can only be the last parameter.

<!--
How does Console.WriteLine accept so many values?

[click] Params: the caller writes values, the method gets an array.

[click] Inside it is an ordinary array.

[click] Three numbers, or none. With none the array is empty, it is not null.
-->

---
class: large-code
---

# Optional and named parameters

<<< ./assets/sln/Tests/Parameters.cs#optional {all|1}

<<< ./assets/sln/Tests/Parameters.cs#optional-call {all|1|2|3}{at:2}

- They reduce the number of overloads.
- A name also helps where the meaning of a value is not clear: `Save(recipe, overwrite: true)`.

<!--
One method instead of three.

[click] The values after the equals sign are used when the caller does not say anything.

[click] Only what is required.

[click] The second one by its position.

[click] We want to skip the minutes, so we have to name the last one. It is also readable: true alone would say nothing.
-->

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

<!--
You know most of them. New are is, as, typeof and nameof. Is and as come in lecture 2.
-->

---
class: large-code
---

# Assignment is an expression

<<< ./assets/sln/Tests/Expressions.cs#assignment {all|1-3|5|6-7}

Do not combine `++` with other operations. Two lines are easier to read.

<!--
An assignment also has a value.

[click] Three goes to b and then to a.

[click] Division goes from the left, so it is one. From the right it would be four.

[click] It depends on which side the pluses are. If you had to think about it, so will the reader.
-->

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

<!--
The same as in C, only the condition must be bool.

[click] We return immediately, so nothing else is needed here.

[click] Only one of the branches runs.

[click] One value or the other, on one line. Do not put one into another.
-->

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

<!--
Choosing by one value.

[click] In C you forget a break and the program goes on. Here it would not compile.

[click] A joker counts as a queen. This is the only place where goto is acceptable.

[click] Everything else. The name of the card is the number itself.
-->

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

<!--
Compare the number of lines. This is what you will see in modern code. One difference from the last slide: it refuses numbers above 13.

[click] No case and no return, only a value.

[click] Two values with one result, without goto.

[click] It does not have to be equal. Here all larger numbers are refused.

[click] The rest. Leave it out and the compiler warns you.
-->

---
class: large-code
---

# Loops: `foreach` and `for`

`foreach` when you need the items. In C it does not exist, here you will use it most:

<<< ./assets/sln/Tests/Loops.cs#foreach {all|3-4}

`for` when you also need the index:

<<< ./assets/sln/Tests/Loops.cs#for {all|3-4}{at:2}

You can not add or remove items of a list while going through it with `foreach`.

<!--
Ask yourself: do I need the item, or its number?

[click] Only the item. There is no index, so there is no mistake with it.

[click] Here we print the number too. We add one, because people count from one. We will see it in the exercise.
-->

---
class: large-code
---

# Loops: `while` and `do while`

`while` may not run at all, `do while` runs at least once. Both are the same as in C:

<<< ./assets/sln/Tests/Loops.cs#while {all|2-3}

<<< ./assets/sln/Tests/Loops.cs#do-while {all|2-5}{at:2}

<!--
When we do not know in advance how many times.

[click] First the question, then the work.

[click] First the work, then the question. The condition is false from the beginning, and still it ran once.
-->

---
class: large-code
---

# Jumps: `break` and `continue`

<<< ./assets/sln/Tests/Loops.cs#jumps {all|5-6|8-9|11,14}

- `return` ends the whole method.
- `goto` exists too and leads to [spaghetti code](https://en.wikipedia.org/wiki/Spaghetti_code). Do not use it.

<!--
Which numbers stay in the list?

[click] Even numbers are skipped, the loop goes on.

[click] Five is the end of the whole loop. Six does not get its turn.

[click] Only one and three reach this line.
-->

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

In lecture 2 you will meet another `using`, which closes files. Only the word is the same.

<!--
The libraries have thousands of types. Without namespaces every name could exist only once. The IDE adds the line with using for you, Alt+Enter or Ctrl+dot.
-->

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

<!--
The beginning of a file from CookBook.

[click] We want to use the domain. The project also needs a reference to it.

[click] A semicolon and no braces, so the whole file is not indented.

[click] Menu is internal, nobody outside of the application needs it. The parameters after the name are explained in lecture 2.
-->

---

# What to remember

- C# is compiled to **IL**, the **CLR** compiles it to native code and manages memory.
- A value is **copied**, an object is **shared**.
- `string` never changes.
- `?` says that a value may be missing. Take the warnings seriously.
- Prefer `foreach`, the `switch` expression and `$""`.

**Next: the exercise.** We write a command line application for CookBook, find a bug in it with the debugger and start a project in Azure DevOps.

<!--
Ask for one thing that surprised them. If it is the second or the third point, return to the picture. After the break we write a real application.
-->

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
7. When would you choose a `Dictionary` instead of a `List`?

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

**[Semantic Versioning](https://semver.org)** says what an update may break. **[Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/)** from the exercise tell which number to increase:

| Part of `2.4.1` | Increases when | Commit |
|---|---|---|
| **major** `2` | something incompatible changes | `feat!` |
| **minor** `4` | a feature is added | `feat` |
| **patch** `1` | an error is fixed | `fix` |

- **[semantic-release](https://semantic-release.gitbook.io/semantic-release/)** computes the version from the commits and publishes the package. It removes the connection between human emotions and version numbers.
- **Branches:** GitFlow has two long-lived branches, `main` and `develop`, and short ones for features, releases and fixes. For your project it is enough to have one main branch and a short branch for every change.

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
