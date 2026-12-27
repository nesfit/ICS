---
theme: ../_theme
title: Tests, SOLID and CI
footer: ICS – Lecture 4 – Tests, SOLID and CI
layout: cover
---

# Tests, SOLID and CI

## How to know that the code works, and how to write code that can be tested

Jan Pluskal

<!--
Two hours, no exercise this week. Break after the part about xUnit.

When time runs out, skip the part about clean code and the slide about MAUI in CI. Do not skip names of tests, isolation and SOLID, students need them in phase 1.
-->

---

# Lecture Outline
1. Why test, and what
2. Tests of the domain with xUnit
3. Fixtures and isolation: shared state, parallel runs, test data
4. SOLID, dependency injection and clean code
5. Tests of the application layer
6. CI: tests after every push
7. Phase 1 of the project

<!--
Phase 1 is due in two weeks and it consists of the domain and its tests. Points 1 to 4 are for phase 1, points 5 and 6 for phase 2. At the end we return to phase 1.
-->

---
layout: section
---

# Why Test?

---

# Who finds the mistake?

| Who | When | What it costs |
|---|---|---|
| **Compiler** | while you write | seconds |
| **Automated test** | after every change | minutes |
| **A colleague** in a review | the next day | an hour for two people |
| **The customer** | after the release | the most, also trust |

Customers are the best testers: they find everything, and for free. **You only may not have a project afterwards.**

<!--
Go down the table: the later we find a mistake, the more it costs. In lecture 3 we moved rules into types, so the compiler finds some of the mistakes. Tests are the second line.

The joke at the end is from the original lecture by Michal Tichý.
-->

---
class: dense
---

# Tests pay off later

<img src="./assets/img/effort.svg" alt="Without tests, the time needed for one change grows" class="max-h-72">

**Worth it:** long projects, rules that must not break, things hard to try by hand, more people in one code.

**Not worth it:** a script for one use, a prototype you throw away.

<!--
The curves are an illustration, not measured data. At the beginning tests cost more. Then the red curve starts to grow, because after every change you have to try everything by hand.

Ask where the crossing is in their project: five people, three phases, one code. It is sooner than they think.
-->

---

# Kinds of automated tests

<img src="./assets/img/pyramid.svg" alt="Pyramid of tests" class="max-h-68">

- **Unit test:** a small part of the code, usually one class, and nothing outside of it.
- **Integration test:** more parts together, for example a service with a database.

Most tests are at the bottom: they are fast, and they say exactly what is broken.

<!--
Unit tests of one class at the bottom, a few tests of the whole application at the top. The numbers are from version 2 of CookBook, measured on my computer.

The higher the test, the more it can find, but the harder it is to say why it has failed.
-->

---

# What to test in the project

| Layer | How | Phase |
|---|---|---|
| **Domain** | unit tests, no database | **1** |
| **Application, Infrastructure** | the service with a real SQLite database | **2** |
| **Presentation** | view models, optional | 3, bonus |

**Do not test** what you did not write: `List`, Entity Framework, properties without any logic.

**Always test** a rule with its valid and invalid case, and every mistake you have fixed.

<!--
The most important is the last line. When you find a bug, first write a test that fails because of it, then fix the bug. It never comes back.
-->

---
layout: section
---

# Tests of the Domain

---
class: large-code
---

# The first test

<<< ./assets/sln/Tests/Domain/RecipeNameTests.cs#fact {all|1|2|4|6-7}

<div class="callout">
<v-switch at="1">
<template #0>A test is a method in a separate project, for example <code>CookBook.Domain.UnitTests</code>.</template>
<template #1><code>[Fact]</code> tells xUnit that this method is a test.</template>
<template #2>The name says <b>what</b> we do, <b>with what</b>, and <b>how it ends</b>.</template>
<template #3>We do one thing with the tested class.</template>
<template #4><code>Assert</code> throws when it is not true. A test that does not throw has passed.</template>
</v-switch>
</div>

<!--
You have seen tests since the first lecture, now we write them. The library is xUnit.

[click] Without the attribute it is an ordinary method and nobody runs it.

[click] Read the name aloud. When the test fails, the name is the first thing you see.

[click] One call of the tested code.

[click] The expected value goes first, the actual one second. The other way round the message would lie to you.
-->

---
class: dense
---

# Words we will use

| Word | What it means | In xUnit |
|---|---|---|
| **test** | checks one behaviour of the code | a method with `[Fact]` |
| **test class** | tests of one class | `RecipeTests` for `Recipe` |
| **test project** | tests of one project | `CookBook.Domain.UnitTests` |
| **runner** | finds the tests and runs them | `dotnet test`, the window in the IDE |

<!--
The method from the previous slide is one test. It is in the class RecipeNameTests, and the class is in a project of its own.

The IDE and the command line use the same runner, so the results are the same. Other words come when we need them.
-->

---
class: large-code
---

# Arrange, act, assert

<<< ./assets/sln/Tests/Domain/RecipeTests.cs#aaa {all|4-6|8-9|11-13}

<div class="callout">
<v-switch at="1">
<template #0>Every test has the same three parts.</template>
<template #1><b>Arrange:</b> a recipe with one ingredient.</template>
<template #2><b>Act:</b> one operation. Two operations are usually two tests.</template>
<template #3><b>Assert:</b> it failed, for the right reason, <b>and</b> the recipe has not changed.</template>
</v-switch>
</div>

<!--
The rule from the last exercise: the last ingredient can not be removed.

[click] Prepare everything the test needs. Nothing comes from other tests.

[click] The operation we test. Only one, so that we know what has failed.

[click] The last assertion is the one students forget. A failure must not leave the object half changed. The code of the error says that it failed because of our rule and not for another reason. A success has no error, so the test would fail too.
-->

---
class: large-code
---

# How to name a test

```text {all|2|3|4}
RemoveIngredient_LastOne_FailsAndKeepsIt
RemoveIngredient                             what do we call?
                 LastOne                     in which situation?
                         FailsAndKeepsIt     what should happen?
```

- **The situation is in the data?** Two parts are enough: `IsNew_LastsSevenDays`.
- **The class** has the name of the tested one: `Recipe` → `RecipeTests`.
- **One style for the whole team.** CookBook writes whole sentences: `RecipeName_With_Same_Value_Should_Be_Equal`.

<!--
The name of the test from the previous slide. It has three parts with underscores between them. In ordinary methods we do not use underscores, in tests they help reading.

[click] The method we call. In the list, all tests of one method are next to each other.

[click] What is special about this case. This is the part students leave out.

[click] The expected result, not how it is checked.

In the project, docs/rules.md says which test checks which rule. With good names you only copy them.
-->

---
class: large-code
---

# Which name helps you?

CI says that one of them has failed. When do you know what to repair?

```text
Test1
RemoveIngredientTest
RemoveIngredient_Works
RemoveIngredient_LastOne_FailsAndKeepsIt
```

<div v-click="1">

- **1** says nothing, **2** only where to look, **3** hides what "works" means.
- **4** is a rule of the domain. You do not have to open the test.

</div>

<div v-click="2" class="callout">

You can not find a name? The test probably checks **too many things**. Split it.

</div>

<!--
Let them vote with fingers, one to four.

[click] A list of tests with good names is documentation of the domain, and it is always up to date.

[click] A name like "creates, renames and deletes a recipe" is three tests.
-->

---
class: large-code
---

# One test, more inputs

<<< ./assets/sln/Tests/Domain/RecipeNameTests.cs#theory {all|1-5|6|10-11}

<div class="callout">
<v-switch at="1">
<template #0>A theory runs once for every row of data.</template>
<template #1>Every row is one <b>test case</b>. Four rows, four results.</template>
<template #2>The values from the row are the parameters of the method.</template>
<template #3>The code of the error is checked too. Otherwise the test could pass for a different reason.</template>
</v-switch>
</div>

<!--
We do not want to copy the same test four times.

[click] Theory instead of Fact, and the data. Ask what is interesting about the fourth row: with spaces it has four characters.

[click] An ordinary parameter.

[click] Not only that it failed, but why it failed. We check the code, the text for people can change.
-->

---
class: large-code
---

# Mistakes live at the limit

A recipe has 1–10 ingredients. Which numbers do you test?

<div v-click="1">

<<< ./assets/sln/Tests/Domain/RecipeTests.cs#boundary {2-3,8-9|8-9|2-3}{at:2}

</div>

<!--
Let students say the numbers first, then click.

[click] Four values are enough. Five or seven would not tell us anything new.

[click] Zero and eleven are just outside. They have a test of their own, because there we also check the code of the error.

[click] One and ten are just inside. When somebody writes "less than" instead of "less or equal", exactly one of these rows fails.
-->

---
clicks: 5
---

# See every test fail once

<script setup>
import session from './assets/terminal/first-failure.cast?raw'
</script>

<Terminal :cast="session" />

<!--
A small rule and one test with three cases. One click plays one step.

[click] The rule: the duration has to be positive. Ask if somebody sees the mistake.

[click] The test: minus one, zero and one, the values around the limit.

[click] Read the message from the top: which test, with which values, what we expected and what we got. Zero was accepted.

[click] The red line is the old one, the green line is the new one. The fix is one character.

[click] All three pass. A test you have never seen fail may not test anything, so break the code once and look at it.
-->

---
class: large-code
---

# What is wrong with this test?

The test should prove that two durations with the same value are equal. It passes.

<<< ./assets/sln/Tests/Domain/RecipeDurationTests.cs#equality-wrong {all|7}

<div v-click="1" class="callout warning">

It compares two `TimeSpan`s from .NET. It would pass even if `RecipeDuration` were a class compared by reference.

</div>

<div v-click="2">

<<< ./assets/sln/Tests/Domain/RecipeDurationTests.cs#equality-right {all}

It protects a **decision**: when somebody changes the record to a class, this test fails.

</div>

<!--
Give them half a minute. A hint: what type do we compare? This test was really in CookBook.

[click] Value of the result, and then Value of the duration. We have tested the TimeSpan from Microsoft.

[click] One Value less and we compare our objects. The compiler wrote the equality of the record, so we do not test the compiler, we test that it still is a record. Always ask: which mistake in my code would make this test fail?
-->

---
class: large-code
---

# Prepare data in one place

```csharp
// in every test again
var recipe = Recipe.Create(
    RecipeName.CreateObject("Lemonade").Value,
    [Guid.NewGuid()],
    new DateTimeOffset(2027, 3, 1, 0, 0, 0, TimeSpan.Zero)).Value;
```

<<< ./assets/sln/Tests/Domain/RecipeTests.cs#builder {all|3-7}

A test then shows only what is **important** for it: `CreateRecipe(lemon)`.

<!--
When creating the object takes five lines, nobody sees what the test is about.

[click] A method with reasonable default values. A test passes only what it cares about. When the constructor changes, you fix one place, not fifty.

Today is static, and it is all right, because nobody can change it. We will see the other case soon.
-->

---
class: large-code
---

# Time is an input too

<<< ./assets/sln/Examples/Domain/Recipe.cs#is-new {all}

<<< ./assets/sln/Tests/Domain/RecipeTests.cs#is-new {all|2-3}{at:1}

With `DateTimeOffset.Now` inside, the result would depend on the day when the test runs.

When only whole days matter, as in your project, use **`DateOnly`**.

<!--
Read the method: a recipe is new for seven days. The current time is a parameter, the domain does not look at the clock.

[click] So we can test the sixth and the seventh day, again just around the limit.

In the project you have the same: is the rental late? Pass today as a parameter. A rental counts days, so a type with hours and time zones would only cause trouble.
-->

---
class: dense
---

# A good message saves you the debugger

The list has `Lemonade` and `Soup`, the test expects `Pancakes`:

| Assertion | Message |
|---|---|
| `Assert.True(names.Contains("Pancakes"))` | `Expected: True` <br> `Actual: False` |
| `Assert.Contains("Pancakes", names)` | `Item not found in collection` <br> `Collection: ["Lemonade", "Soup"]` <br> `Not found: "Pancakes"` |
| `names.Should().Contain("Pancakes")` | `Expected names {"Lemonade", "Soup"} to contain "Pancakes".` |

**Use the assertion made for your question.** `Assert.True` knows only yes and no.

The last one is from **AwesomeAssertions**, a free library. More in the part for self-study.

<!--
Three assertions with the same meaning. Read the messages and ask which one is enough to find the mistake without a debugger.

The third one is from the library AwesomeAssertions. The class Assert is enough for the project, but you may use it. More about it is in the part for self-study.

In CI you often have only this message.
-->

---
layout: section
---

# Fixtures and Isolation

---
class: dense
---

# An isolated test

The result depends **only on the tested code**. The test passes alone and with others, in any order, today and tomorrow, on every computer.

| What can break it | How to isolate the test |
|---|---|
| an object that more tests change | a new object for every test |
| a database | every test has its own, in memory |
| a file | a unique name, delete it at the end |
| the current time | pass it as a parameter, or `TimeProvider` |
| e-mail, a web service | replace it with a stand-in object |

**Why?** When it fails, you look in the tested code and in the test, not everywhere.

<!--
This is the main idea of the whole chapter. First we see what breaks isolation, then how to prepare a test so that it is isolated.

You already know the row with time. Stand-in objects come after the break.
-->

---
class: large-code
---

# Do both tests pass?

<<< ./assets/sln/Tests/XUnit/Lifetime.cs#counter {all|3}

<div v-click="1" class="callout">

**Yes.** xUnit creates **a new object of the class for every test**, so both of them start with zero.

</div>

<!--
Vote: both, one of them, or none? Hands up.

[click] Both. The field belongs to the object, and every test has its own object. This is on purpose, tests should not influence each other. NUnit, for example, does it the other way by default.
-->

---
clicks: 4
---

# A static field is shared by all tests

<script setup>
import session from './assets/terminal/shared-state.cast?raw'
</script>

<Terminal :cast="session" />

<div v-click="4">

`readonly` does not help: the list is still the same, but its **content changes**.

</div>

<!--
Two simple tests, and one word that spoils them.

[click] Find the word. It is static, on line 3. Will the tests pass?

[click] They do. We are lucky with the order.

[click] Somebody renames one of the tests: red is before, green is after. Nothing else.

[click] And a test fails. xUnit does not promise any order, renaming has changed it. The mistake is not in the test that has failed, it is the static list. Such a test is worse than none, because the team stops trusting the results.

Static itself is not the problem. A constant date for all tests is fine, a list that tests change is not.
-->

---

# What runs at the same time?

![Tests of two classes in time](./assets/img/parallel.svg)

- Tests **in one class** run one after another, but **the order is not guaranteed**.
- **Different classes** run at the same time, so your test shares the computer with others.

<!--
The upper half is what xUnit does when you do not set anything. Each class is one row, two classes run at once.

The lower half is the same with the attribute Collection. It is slower, but these two classes never meet.

It speeds up the tests, and it is the reason for the most common trap in the project. Look at the next slide.
-->

---
clicks: 5
---

# Two classes, one database file

<script setup>
import session from './assets/terminal/shared-database.cast?raw'
</script>

<Terminal :cast="session" />

<!--
You will learn about DbContext next week. Today it is enough that it represents the database, here a file.

Two classes of tests, both delete and create the same database file before each test. Run alone, each of them is right.

[click] Look at the name of the file. It is always the same.

[click] Two classes with the same test. Before each test the constructor deletes the database and creates it again, so it looks safe.

[click] One test has failed. The table already exists, although we have just deleted the file. The other class was faster.

[click] Nothing has changed, we run it again, and now the other class has failed.

[click] And again. Which class fails is a matter of luck. When the results differ without a change of the code, look for something shared.
-->

---
class: dense
---

# What is a fixture?

**Fixture** = everything that has to be ready **before the tested code runs**: objects, data, a file, a database.

| Where you write it | Created | Good for |
|---|---|---|
| in the test (**arrange**) | for this test | what is important for the test |
| constructor and `Dispose` | **for every test** | what all tests in the class need |
| `IClassFixture<T>` | **once for the class** | slow to create, tests only read it |
| `ICollectionFixture<T>` | **once for more classes** | the same, for several classes |

**Start at the top.** The lower you go, the faster the tests are, and the less they are isolated.

In **NUnit**, *test fixture* is the name of the whole test class. Do not let tutorials confuse you.

<!--
We have seen what goes wrong, now how to do it right.

The word comes from workshops: a fixture holds the part in the same position every time.

Go from the top. The first row is the arrange part you know. The second row is on the next slide, the third one a bit later, the last one is for self-study.

The last sentence is the most important one. We share only when we have a reason, and the reason is time.
-->

---
class: large-code
---

# Constructor before, `Dispose` after

<<< ./assets/sln/Tests/XUnit/Lifetime.cs#set-up {all|3|5-11|13}

<div class="callout">
<v-switch at="1">
<template #0>For every test: constructor, test, <code>Dispose</code>.</template>
<template #1><b>Before:</b> what every test in the class needs. Asynchronous code belongs to <code>IAsyncLifetime</code>.</template>
<template #2><b>The test</b> works with its own file.</template>
<template #3><b>After:</b> clean up. It runs also when the test has failed.</template>
</v-switch>
</div>

<!--
There is no attribute SetUp as in other libraries, xUnit uses what C# already has.

[click] A field or a constructor. A temporary file with a unique name.

[click] The test itself.

[click] Dispose is from lecture 2. It is called even after a failure, so no files are left behind.
-->

---
class: large-code
---

# Every test has its own database

<<< ./assets/sln/Tests/Application/SqliteTest.cs#sqlite {all|3|5-9|11-13|14}

<div class="callout">
<v-switch at="1">
<template #0>Test classes inherit from this one. <code>DbContext</code> represents the database.</template>
<template #1>SQLite in memory: every connection has <b>its own</b> database.</template>
<template #2>It exists only while the connection is open, so we open it for the whole test.</template>
<template #3>More contexts can work with one database.</template>
<template #4>Closing the connection deletes the database.</template>
</v-switch>
</div>

<!--
Back to the two classes and one file, this is the solution. You can copy it to the project in phase 2, you do not need it for phase 1. CookBook does the same.

[click] No file, so there is nothing to share. It is a real SQLite, only in memory. Do not mix it up with the InMemory provider of Entity Framework, we get to it later.

[click] Open first, then create the tables.

[click] We will need two contexts in one test, you will see why.

[click] The constructor and Dispose run for every test, so every test starts with an empty database.
-->

---
class: large-code
---

# Sharing on purpose: a fixture

<<< ./assets/sln/Tests/XUnit/Fixtures.cs#fixture {all|1-5|7|9-11}

<div class="callout">
<v-switch at="1">
<template #0>Some things are too slow to be created for every test.</template>
<template #1>An ordinary class. It is created <b>once</b> for all tests in the class.</template>
<template #2><code>IClassFixture</code>: xUnit passes it to the constructor.</template>
<template #3><b>Tests may only read it.</b> What one test changes, the others can see.</template>
</v-switch>
</div>

<!--
Sometimes we want to share, for example a large file we only read.

The test searches in the list, it does not test the list itself.

[click] The comment is the important part: nobody changes it. The list is read-only.

[click] The interface is empty, it only tells xUnit what to create.

[click] The trap: people put a database into a fixture and every test adds something. Then we are back at the static list, only better hidden.
-->

---

# How long does a fixture live?

![One class fixture, a new object of the test class for every test](./assets/img/fixture.svg)

- **The constructor** runs again for every test, **the class fixture** is created only once.
- Test B can run before test A. If A changes the fixture, B sometimes sees it, and sometimes not.

<!--
The picture shows one class with two tests and one class fixture.

Look at the lower row first: two tests, two objects of the test class. That is the isolation from the beginning of this chapter.

The upper row is the shared part. It lives longer than both tests, so a change made by one test stays there for the other one.
-->

---
class: large-code
---

# Test data are shared too

```csharp {all|1-2|4-5|7-9}
// the same five recipes are prepared for every test
await SeedDatabaseAsync();

// 1. depends on data you do not see
Assert.Equal(5, (await service.GetListAsync()).Count);

// 2. the test creates what it talks about
var soup = await SaveRecipeAsync("Soup");
Assert.Contains(await service.GetListAsync(), recipe => recipe.Id == soup.Id);
```

<div class="callout">
<v-switch at="1">
<template #0>A common set of data is comfortable, until somebody needs a sixth recipe.</template>
<template #1>Every test has its own database, so they do not run into each other. And still they depend on the same data.</template>
<template #2>Why five? A sixth recipe for a new test breaks this one, and all similar ones.</template>
<template #3>Everything important is in the test. A new recipe in the common data does not matter.</template>
</v-switch>
</div>

<!--
The third kind of sharing, and the least visible one.

[click] The database is separate, so this looks fine.

[click] A colleague adds a recipe for a new test and twenty old tests fail. Nobody knows which number was important.

[click] The test creates its own recipe and looks for it. Common data are good for filling the background, not for exact numbers.
-->

---
class: dense
---

# "It fails only sometimes"

| What you see | Look for |
|---|---|
| passes alone, fails with others | a static field, a shared file |
| fails after renaming or adding a test | dependence on the order |
| every run is different | parallel classes using one thing |
| passes at home, fails in CI | decimal comma, time zone, paths `C:\` |
| fails at midnight or on Mondays | `DateTime.Now` |
| items in a different order | a query without `OrderBy` |

**Do not just run it again until it passes.** A random failure is a mistake: in the test, or in the code.

<!--
Keep this table for the project. Read the first column, students will recognise something from their previous projects.

The fourth row is typical for us: a Czech computer writes a decimal comma, the server in CI a decimal point.

Then a break.
-->

---
layout: section
---

# SOLID and Dependency Injection

---

# Five questions about a class

| | Principle | Ask |
|---|---|---|
| **S** | Single Responsibility | How many reasons are there to change it? |
| **O** | Open/Closed | Can I add a new case without editing the old code? |
| **L** | Liskov Substitution | Can I use the derived class anywhere instead of the base one? |
| **I** | Interface Segregation | Does the caller need everything it gets? |
| **D** | Dependency Inversion | Do the rules know the technology? |

They have one goal: **code that can be changed and tested**, also half a year from now.

<!--
You need this now, before the first phase, not at the end of the semester. You have already met all five, only without the names.

Read the questions. When you review the code of a colleague, ask them. We will take them one by one.
-->

---
class: large-code
---

# S: how many reasons to change?

<<< ./assets/sln/Examples/Solid/SingleResponsibility.cs#manager {all|5|7,12|11}

<div class="callout">
<v-switch at="1">
<template #0>Count them before we go on.</template>
<template #1><b>1. The rule changes</b> → belongs to the domain.</template>
<template #2><b>2. The form of messages changes</b> → belongs to the presentation.</template>
<template #3><b>3. The storage changes</b> → belongs to the infrastructure.</template>
</v-switch>
</div>

<!--
A class called Manager. It works, and still: who can ask for its change? Let them count.

[click] The customer: a name should have at least five characters.

[click] The designer: we do not want a console but a window.

[click] The administrator: not a file but a database. Three reasons, three layers from the last lecture. And how would you test the rule about the name here? You have to read the console and clean up a file.
-->

---
class: large-code
---

# O: a new case is a new class

<<< ./assets/sln/Examples/Solid/OpenClosed.cs#switch {all|5-7}

<div v-click="2">

<<< ./assets/sln/Examples/Solid/OpenClosed.cs#markdown {all}

A new format does not touch the old ones. You know this from exercise 2.

</div>

<!--
Open for new things, closed for changes of the old ones.

[click] For every format we have to open this method, and a mistake can break the formats that worked.

[click] In exercise 2 we added Markdown as a new class with the interface IRecipeExporter. The rest of the application did not change. When there are only three cases and no more will come, a switch is fine.
-->

---
class: large-code
---

# L: a derived class keeps the promise

An array implements `IList<T>`, so this compiles:

<<< ./assets/sln/Tests/Solid/SolidTests.cs#liskov {all|1|3}

<div v-click="2" class="callout">

The interface promises `Add`, an array can not do it. The caller has to know the real type, and that is what we wanted to avoid.

</div>

The same mistake: a square that inherits from a rectangle, in lecture 2.

<!--
The compiler checks that the methods exist. It can not check that they do what everybody expects.

[click] The variable says: I am a list.

[click] And the list refuses to add an item. This is directly in .NET, so it happens to the best. When you write NotSupportedException in a derived class, the inheritance is probably wrong.
-->

---
class: large-code
---

# I: ask only for what you need

A service that shows one recipe gets this interface:

<<< ./assets/sln/Examples/Solid/InterfaceSegregation.cs#fat {all|3|4-7}

<div v-click="3">

<<< ./assets/sln/Examples/Solid/InterfaceSegregation.cs#small {all}

A small interface says **what the service needs**, and it is easy to replace in a test.

</div>

<!--
One interface for everything looks practical.

[click] The service needs one method.

[click] And it can also delete ingredients and send e-mails. A fake for a test would need all five methods.

[click] This is why CookBook has separate repositories. Do not go too far, an interface for every method is lasagna again.
-->

---
class: large-code
---

# D: this can not be tested

<<< ./assets/sln/Examples/Testability/RecipeReport.cs#untestable {all|5|6|7-9}

<div class="callout">
<v-switch at="1">
<template #0>How many recipes are new this week? Try to write a test.</template>
<template #1><code>new</code> inside a method: the test needs a real file with this name.</template>
<template #2>A static property: tomorrow the result is different.</template>
<template #3>These lines are what we want to test, and we can not get to them.</template>
</v-switch>
</div>

<!--
Ask what the test would have to do. Create a file, set the clock of the computer.

[click] The report knows a concrete class and its file. Nobody can give it another one.

[click] The hidden second input. You can not see it from outside.

[click] A simple calculation, but nobody can test it without the first two lines.
-->

---
class: large-code
---

# D: ask in the constructor

<<< ./assets/sln/Examples/Testability/RecipeReport.cs#testable {all|1|5-6}

<div class="callout">
<v-switch at="1">
<template #0>The same calculation. What has changed?</template>
<template #1>Both inputs are visible: where the recipes come from, and what time it is.</template>
<template #2>The method does only its own work.</template>
</v-switch>
</div>

`TimeProvider` is a class from .NET, the application passes `TimeProvider.System`.

<!--
Compare it with the previous slide, nearly nothing has changed.

[click] The class says what it needs and does not care who creates it. TimeProvider was made exactly for this.

[click] The calculation is the same as before.
-->

---
class: large-code
---

# D: and now it can be tested

<<< ./assets/sln/Tests/Application/RecipeReportTests.cs#report {all|4-5|6-7|9-11}

<div class="callout">
<v-switch at="1">
<template #0>No file, and the clock shows what we want. <code>Substitute.For</code> creates a stand-in object.</template>
<template #1>We say what it returns: two recipes, from the first and from the ninth of March.</template>
<template #2>Today is the tenth of March.</template>
<template #3>Only one of them is from the last week.</template>
</v-switch>
</div>

<!--
The test we could not write two slides ago.

[click] The test decides which recipes there are. Substitute.For creates an object with the given interface, and Returns says what its method returns. More about it in the part about the application layer.

[click] And what time it is.

[click] The result is the same today and in ten years.
-->

---
class: dense
---

# Three similar names

| Name | What it is | In our example |
|---|---|---|
| **Dependency inversion** | a principle: the rules own the interface, the technology implements it | `RecipeReport` knows only `IRecipeSource` |
| **Dependency injection** | a technique: an object gets what it needs from outside | the constructor with two parameters |
| **Inversion of control** (IoC) | a general idea: somebody else creates and calls my objects | the container on the next slide |

You can use injection **without** a container: the test on the previous slide has just done it.

<!--
Students mix these three up, and so do many tutorials. DI usually means the second one, the D in SOLID is the first one.

Inversion says which way the references go, you know it from lecture 3. Injection says how the object gets there. And IoC container is the usual name of the library that does it for you.
-->

---
class: large-code
---

# The container builds the objects

```csharp {all|1|2-3|4|6-7}
services.AddSingleton(TimeProvider.System);
services.AddScoped<IRecipeRepository, EfRecipeRepository>();
services.AddScoped<RecipeService>();
services.AddTransient<RecipeEditViewModel>();

using var scope = provider.CreateScope();
var service = scope.ServiceProvider.GetRequiredService<RecipeService>();
```

| Registration | How many objects | For example |
|---|---|---|
| `AddSingleton` | one for the whole application | settings, time |
| `AddScoped` | one for one operation | `DbContext`, repositories, services |
| `AddTransient` | a new one every time | view models |

**Trap:** a singleton that gets a `DbContext` keeps it forever.

<!--
Dependency injection from lecture 3, now with the lifetime. The container reads the constructor, creates everything it needs and then the object itself.

[click] One for all. It must not have any state that somebody changes.

[click] One for one operation: the repository and the service that uses it. All repositories inside share one DbContext. In a web application it is one request, in MAUI you create the scope yourself.

[click] A new one for every screen.

[click] First a scope, one operation, and then the service from it. When the scope ends, the DbContext is disposed. Only the start of the application asks the container. Anywhere else use a constructor, otherwise the dependencies are hidden again.
-->

---

# SOLID is not a checklist

- A class with a single method is **not** the goal.
- An interface with a single implementation needs a reason: a layer boundary, or a test.
- A `switch` over a closed set of values is fine.
- **The code hurts?** It is hard to test, or one change touches five files. Now look for the principle that helps.

> A method with one line and a class with one method are as unreadable as a class with a thousand lines.

<!--
Every year somebody splits the project into three hundred classes. Do not do it.

The best signal is the test. When you need twenty lines of preparation, the class does too much or knows too much.
-->

---
layout: section
---

# Clean Code

---
class: large-code
---

# Code is read more often than written

```csharp {all|1-3|5-6}
var d = GetData();
foreach (var x in d.Where(i => i.T > 30)) // over 30
    Process(x);

foreach (var recipe in recipes.Where(recipe => recipe.Duration > MaxDuration))
    MarkAsSlow(recipe);
```

- A name says **what it is**: `recipe`, not `x` or `data`.
- One concept, one word: not `Delete` here and `Remove` there for the same thing.
- A `bool` answers a question: `IsNew`, `HasReviews`, `CanBeRented`.
- A number has a name: `Recipe.MaxIngredients`, not `10`.

<!--
You know most of it from other courses, so only what we see in projects again and again.

[click] Ask what this code does. Nobody knows, and the comment does not help either.

[click] The same code, and no comment is needed.
-->

---
class: large-code
---

# Leave early

```csharp {all|1-10|12-16}
if (recipe is not null)
{
    var result = recipe.RemoveIngredient(ingredientId);
    if (result.IsSuccess)
    {
        await dbContext.SaveChangesAsync();
        return Result.Success();
    }
}
return Result.Failure(/* what has failed? */);

if (recipe is null) return Result.Failure(/* not found */);
var result = recipe.RemoveIngredient(ingredientId);
if (result.IsFailure) return result;
await dbContext.SaveChangesAsync();
return Result.Success();
```

<!--
The size of a method is not measured in lines but in the number of things you have to remember when you read it.

[click] Every condition moves the code to the right, and what happens in the other case is far away. The last line does not know what has failed, and the error from the domain is lost.

[click] First solve what is wrong and leave. The main way goes straight down: load, decide, save.
-->

---
class: dense
---

# Which comment helps?

All four are from CookBook:

```csharp
// 1: Return all error messages as a single string
return string.Join(Environment.NewLine, errorMessages);

// 2: Unlike the other fields, a missing image means that the recipe has no image, ...
var restResult = recipe.UpdateRest(request.ImageUrl, request.Duration, request.Type);

// 3: _contextOptionsBuilder.LogTo(Console.WriteLine);

// 4: Ids are created in the domain, not by the database.
builder.Property(x => x.Id).ValueGeneratedNever();
```

<div class="grid grid-cols-2 gap-x-6">
<CodeSource name="L04/comment-redundant"> (1)</CodeSource><CodeSource name="L04/comment-why"> (2)</CodeSource>
<CodeSource name="L04/comment-dead"> (3)</CodeSource><CodeSource name="L04/comment-ids"> (4)</CodeSource>
</div>

<v-click>

<div class="callout">

**2 and 4:** they say **why**, the code can not say it. **1** repeats the code. **3** is dead code, git remembers it.

</div>

</v-click>

<!--
Let students vote for each of them. It is our own code, so it does not have to be perfect.

[click] A good comment explains a reason, a surprise or a source. When a comment explains what the code does, try to rename something first.
-->

---
layout: section
---

# Tests of the Application Layer

---
class: large-code
---

# Replace what you do not test

<<< ./assets/sln/Tests/Application/RecipeServiceTests.cs#mock {all|5-6|7|9|11-12}

<div class="callout">
<v-switch at="1">
<template #0>The service needs a repository. The test has none, so it uses a substitute from <b>NSubstitute</b>.</template>
<template #1>An object with the interface <code>IRecipeRepository</code>. When asked for this id, it returns our recipe.</template>
<template #2>The service gets it in the constructor and does not know the difference.</template>
<template #3>We test the real service.</template>
<template #4>The recipe has a new name.</template>
</v-switch>
</div>

<!--
Phase 2: the service from the last lecture, load, decide, save.

[click] Substitute.For creates an object at run time. Without any setting, its methods return null or an empty task.

[click] This works only because the service asks for interfaces in the constructor.

[click] The service is real, only its surroundings are not.

[click] The test passes. Remember it, we will come back to it in two slides.
-->

---
class: large-code
---

# Was the method called?

<<< ./assets/sln/Tests/Application/RecipeServiceTests.cs#received {all|1-2|6-8}

<div v-click="2" class="callout">

`Received(1)` and `DidNotReceive()` check the **calls**, not the result.

</div>

**Be careful:** a test that lists every call only repeats the code. It breaks with every change, even with a correct one.

In tutorials you will find the words **mock**, **stub** and **fake**, and the library **Moq**: also stand-ins for a real object. We use NSubstitute.

<!--
Sometimes the call itself is the result: an e-mail was sent, nothing was saved.

[click] The repository does not know any recipe, so it returns null.

[click] The service failed and nothing was saved. Use it for things you can not see in any other way.
-->

---
clicks: 4
---

# Which test finds the missing line?

<script setup>
import session from './assets/terminal/missing-save.cast?raw'
</script>

<Terminal :cast="session" />

<!--
The method that renames a recipe, two kinds of tests.

[click] Load, decide, save. Look at the line that saves.

[click] A colleague deletes it by mistake. The application changes the name on the screen, and after a restart the old one is back.

[click] Tests with substitutes pass. The recipe in memory really has a new name.

[click] The test with a database has found it. We could check the call of SaveChanges with the substitute, but you would have to think of it for every method.
-->

---
class: large-code
---

# The same service, a real database

<<< ./assets/sln/Tests/Application/RecipeServiceTests.cs#database {all|4|6-10|12-13}

<div class="callout">
<v-switch at="1">
<template #0>The class inherits from <code>SqliteTest</code>, so every test has its own database.</template>
<template #1>A recipe and its ingredient are saved.</template>
<template #2>The service works with its own context, as in the application.</template>
<template #3><b>Another context</b> reads the result, so it has to come from the database.</template>
</v-switch>
</div>

<!--
The test from the recording. This is how tests in phase 2 should look.

[click] A method of the base class saves the data and closes its context.

[click] The real repository, the real context, the real service.

[click] The trap: a context remembers the objects it has loaded. If we asked the same one, it would give us the recipe from memory and the missing save would not be found. So we take a new one.
-->

---

# A substitute, or a database?

| | Substitute | SQLite in memory |
|---|---|---|
| **Finds** | mistakes in decisions of the service | also mistakes in queries, mapping and saving |
| **Speed** | about a millisecond | tens of milliseconds |
| **Good for** | failures that are hard to cause, e-mails, time | everything that reads or saves data |
| **Breaks when** | the way of calling changes | the behaviour changes |

**In the project:** services against SQLite. Substitutes only where the database does not help.

<!--
Neither of them is the only right one. For your project the database is the better investment: a few tests cover the service, the repository and the mapping at once. The assignment asks for it.
-->

---
class: large-code
---

# Do not use the EF Core InMemory provider

A recipe refers to an ingredient that is **not in the database**:

<<< ./assets/sln/Tests/Application/InMemoryProviderTests.cs#sqlite {all}

<<< ./assets/sln/Tests/Application/InMemoryProviderTests.cs#in-memory {all|3}

It is a list of objects, not a relational database: **no foreign keys, no transactions, no SQL, no migrations.** The test passes and the application fails.

The authors of EF Core discourage it too. Use **SQLite in memory**, it is a real database.

<!--
You will find it in many tutorials, so one slide why not. The names are nearly the same: SQLite in memory is right, UseInMemoryDatabase is wrong.

SQLite checks referential integrity and refuses the recipe.

[click] The InMemory provider saves the nonsense. The test is green and the mistake waits for the user.
-->

---
layout: section
---

# Continuous Integration

---

# "It works on my machine"

1. You push a commit.
2. A server takes a **clean** copy of the repository.
3. It builds the code and runs all tests.
4. The whole team can see the result.

It finds what you can not see at home: a file you forgot to commit, a path with your user name, a package only you have.

**The rule of the team:** a broken build is repaired before anything else.

<!--
In the project five people write into one repository. Without CI you find out the evening before the submission that it does not compile anywhere else.

It is not a control from us, it is a help for you. We only look if you use it.
-->

---
class: large-code
---

# A pipeline for your project

<<< ../../Project/azure-pipelines.yml#basics yaml {all|1-3|5-6|8-12}

<div class="callout">
<v-switch at="1">
<template #0>A file <code>azure-pipelines.yml</code> in the root of the repository. <a href="https://github.com/nesfit/ICS/blob/master/Project/azure-pipelines.yml">Copy it from the assignment.</a></template>
<template #1><b>When:</b> after a push to any branch.</template>
<template #2><b>Where:</b> a new virtual machine every time.</template>
<template #3><b>What:</b> steps, one after another. The first one installs .NET 11.</template>
</v-switch>
</div>

<!--
The pipeline is code, so it is in the repository and has a history. You do not have to write it, it is a part of the assignment. But you should understand it.

[click] Every branch, so you know about a mistake before you merge it.

[click] Linux is faster and enough for phases 1 and 2.

[click] The machine is empty, so first the SDK.
-->

---
class: large-code
---

# Build, test, publish the results

<<< ../../Project/azure-pipelines.yml#build yaml {all|1-2|4-7}

<<< ../../Project/azure-pipelines.yml#results yaml {all|3|5-8}{at:3}

<!--
The same commands you use at home.

[click] When the build fails, the tests are skipped. The last step fails too, because it has no results, so always read the first red one.

[click] The results are saved into a file.

[click] Azure DevOps shows the file as a table of tests. The condition is important: without it, the step is skipped exactly when a test has failed.

[click] The last line makes the pipeline fail when there are no results. No tests must not look like success.
-->

---

# Nobody pushes to `main`

**Project settings → Repositories → your repository → Policies → `main`**

- **Require a minimum number of reviewers:** 1 is enough.
- **Build Validation:** add your pipeline.

From now on, `main` changes only by a **pull request**: the build passes, the tests pass, a colleague has read it.

<div class="callout warning">

A new organization has to **ask Microsoft for free CI** and it can take several days. Do it now, not in phase 2.

</div>

<!--
Two settings, five minutes of work, and main always works. A small branch every day is better than one large at the end.

Repeat the warning. Every year some teams find out a week before the submission.
-->

---
class: large-code
---

# Phase 3: MAUI needs Windows

```yaml {all|2|4-5}
pool:
  vmImage: windows-latest

- script: dotnet workload install maui-windows
  displayName: Install MAUI
```

- Two changes in the same file, tests stay as they are.
- The build takes several minutes instead of one.
- `maui-windows` is enough when the application is built only for Windows, as in CookBook.

<!--
Only so that you know what to expect. The template has these lines prepared in a comment.

[click] Another machine.

[click] And one more step, because MAUI is not a part of the SDK. When you build for Android too, install the workload maui.
-->

---
layout: section
---

# Your Project

---

# Tests in phase 1

- a project `*.Domain.UnitTests`, tests run with `dotnet test`;
- **every rule of the domain:** a valid and an invalid case, values around the limit;
- after a failure, the object **has not changed**;
- `docs/rules.md` says which test checks which rule;
- time is a parameter: a rental that ends today, and one that ended yesterday.

**Start with the test of your most complicated rule.** If it is hard to write, change the design now, while it is cheap.

Submission: **14 March 2027**.

<!--
Two weeks are left. Do not write tests in the last evening: they are here to help you with the design.

Suggest a way of work: one rule, its test, a commit.
-->

---

# Common mistakes

- **A test without an assertion:** it only shows that nothing has thrown.
- **Only the happy path:** nobody has tried the limit and the failure.
- **`Assert.True(result.IsFailure)` and nothing more:** the reason can be a different one.
- **A shared static object with test data:** the order decides about the result.
- **Tests written on the last evening:** they confirm what the code does, not what it should do.
- **CI turned on a day before the submission.**

<!--
All of these come from real projects. The third and the fourth one are the hardest to find, you have seen both today.
-->

---

# What to remember

- A test has **three parts** and a name that says what is broken.
- Test **around the limit**, and check that a failure has changed nothing.
- **Nothing shared:** no static data that change, no common file, no hidden data.
- What a class needs, it gets **in the constructor**. Then it can be tested.
- Services are tested against **SQLite**, not against the InMemory provider.
- **CI** runs the tests, so that people do not have to remember them.

> If it is hard to test, it is hard to use.

**Next week:** databases and Entity Framework.

<!--
If students remember only one line, it should be the third one. And once more: ask for the free CI today.
-->

---
layout: section
---

# For Self-Study

---

# Check your understanding

1. Why does xUnit create a new object of the class for every test?
2. Which tests run at the same time, and which never do?
3. Two tests pass alone and one of them fails when they run together. Where do you look?
4. What is the difference between `IClassFixture` and a field created in the constructor?
5. Which values would you test for a rental of 1 to 14 days?
6. Which SOLID principle is broken by `throw new NotSupportedException()` in a derived class?
7. Why does the domain get the current time as a parameter?
8. Why does the test read the result with another `DbContext`?
9. What does the InMemory provider not check?
10. Why are the results of tests published also after a failure?

---
class: large-code
---

# When tests must not run together

Some things exist only once: the console, the current directory, a port.

<<< ./assets/sln/Tests/XUnit/Fixtures.cs#collection

<div class="callout warning">

First try to **remove** what is shared. Turning parallel runs off hides the mistake and slows down everything.

</div>

A collection can also share one fixture. Only then you need its definition:

<<< ./assets/sln/Tests/XUnit/Fixtures.cs#collection-fixture

<!--
The last resort. Classes with the same name of the collection never run at the same time. To keep them apart from all other tests as well, there is DisableParallelization on the definition.
-->

---
class: dense
---

# Assertions of xUnit

| Question | Assertion |
|---|---|
| Are they equal? | `Assert.Equal(expected, actual)` |
| Is there exactly one? | `var item = Assert.Single(list)` |
| Is it there? | `Assert.Contains(item, list)` |
| Does it hold for all? | `Assert.All(names, name => Assert.NotEmpty(name))` |
| Does it throw? | `Assert.Throws<CookBookException>(() => ...)` |

Asynchronous code: `await Assert.ThrowsAsync<...>(...)`, do not forget the `await`.

---
class: large-code
---

# Assertions you can read

<<< ./assets/sln/Tests/Domain/RecipeTests.cs#awesome {all|1|2|3}

<<< ./assets/sln/Tests/Domain/RecipeTests.cs#equivalent {all}{at:4}

<div class="callout" v-click="4">

`BeEquivalentTo` compares **content**, item by item, also for objects that are not equal by `==`.

</div>

The library **AwesomeAssertions** is free. **FluentAssertions 8** and newer needs a paid licence for commercial use, this is its free continuation.

<!--
The class Assert from xUnit is enough for the project. This library reads better and has better messages, so you may use it. Choose one for the whole team.

[click] Read it as a sentence: result should be true.

[click] Conditions can be connected.

[click] The text says why, and it will be a part of the message.

[click] The most useful method. It compares two objects property by property, lists too. You would write ten assertions otherwise.

You will find FluentAssertions in many tutorials. The code is nearly the same, only the licence has changed.
-->

---

# Test first

**Test-driven development:** write the test before the code.

1. **Red:** a test for the next small rule. It fails.
2. **Green:** the simplest code that makes it pass.
3. **Refactor:** clean up, the tests watch over you.

You think about **how the code will be used** before you write it, and every rule has a test.

It works well for the domain and for fixing bugs. For screens and experiments less so. You have seen it in exercise 3, when we removed the last ingredient.

---
class: large-code
---

# A fake without a library

```csharp
public class FakeRecipeRepository : IRecipeRepository
{
    private readonly Dictionary<Guid, Recipe> _recipes = [];

    public Task<Recipe?> GetByIdAsync(Guid id)
        => Task.FromResult(_recipes.GetValueOrDefault(id));

    public void Add(Recipe recipe) => _recipes[recipe.Id] = recipe;
}
```

An ordinary class is sometimes clearer than a configured substitute, for example when many tests need the same behaviour.

---

# How much is tested?

```sh
dotnet test --collect:"XPlat Code Coverage"   # needs the package coverlet.collector
```

- **Coverage** says which lines ran during the tests.
- A low number shows what nobody has tried.
- A high number **does not prove** that the tests are good: a test without an assertion counts too.

Do not chase 100 %. Look at the rules of the domain that nobody has covered.

---
class: dense
---

# Patterns you already use

| Pattern | In CookBook | What it is good for |
|---|---|---|
| **Factory method** | `Recipe.Create` | an object that can not be created wrong |
| **Repository** | `IRecipeRepository` | the application does not know the database |
| **Strategy** | `IRecipeExporter` in exercise 2 | choose an algorithm when the program runs |
| **Observer** | `event`, `INotifyPropertyChanged` | tell others and do not know them |
| **Dependency injection** | constructors, `AddScoped` | replace a part, for example in a test |

A pattern is a **name for a solution**. First you have the problem, then the pattern. More of them in lecture 12.

<!--
Only names for things you have already seen, so that you understand each other in the team. Lecture 12 has the others.

Do not look for places where to use a pattern. When you have a problem, look if somebody has solved it.
-->

---

# Let the tools do it

| Tool | What it does |
|---|---|
| `.editorconfig` | rules of the style for the whole team, in the repository |
| `dotnet format` | formats the code by these rules |
| `<TreatWarningsAsErrors>` | a warning stops the build |
| analyzers in the IDE | names, unused code, possible `null` |

**Do not discuss spaces in a review.** Discuss names, tests, and where the code belongs.

<!--
Agree on the style once, in the first week, take the file from CookBook. Then nobody has to think about it.

Warnings as errors hurt when you turn them on at the end. On the first day it is free.
-->

---
class: large-code
---

# Version 3: a test of the architecture

<<< ../_snippets/L04/v3-architecture-test.cs {all|4-6}

<CodeSource name="L04/v3-architecture-test.cs" />

The rule "the domain does not know the infrastructure" is a test too. It uses the library **ArchUnitNET**.

In the project the references between projects do most of this work. **Optional.**

---
class: dense
---

# References and further reading

- xUnit, [Shared Context between Tests](https://xunit.net/docs/shared-context) and [Running Tests in Parallel](https://xunit.net/docs/running-tests-in-parallel).
- [AwesomeAssertions](https://awesomeassertions.org) and [NSubstitute](https://nsubstitute.github.io).
- Microsoft, [Choosing a testing strategy for EF Core](https://learn.microsoft.com/ef/core/testing/choosing-a-testing-strategy).
- Microsoft, [Unit testing best practices](https://learn.microsoft.com/dotnet/core/testing/unit-testing-best-practices).
- Microsoft, [Azure Pipelines for .NET](https://learn.microsoft.com/azure/devops/pipelines/ecosystems/dotnet-core) and [branch policies](https://learn.microsoft.com/azure/devops/repos/git/branch-policies).
- Robert C. Martin, *Clean Code*, 2008.
- Vladimir Khorikov, *Unit Testing Principles, Practices, and Patterns*, 2020.
- Kent Beck, *Test-Driven Development by Example*, 2002.

This lecture is based on the lectures by Michal Tichý (testing and CI) and Martin Dybal (SOLID and clean code).
