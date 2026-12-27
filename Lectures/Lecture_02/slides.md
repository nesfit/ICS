---
theme: ../_theme
title: Object-Oriented Programming in C#
footer: ICS – Lecture 2 – Object-Oriented Programming in C#
layout: cover
---

# Object-Oriented Programming in C#

## Classes, interfaces, generics, exceptions, delegates, events and lambdas

Jan Pluskal

<!--
Two hours and one hour. Break after the part about inheritance, the third hour starts with exceptions. When time runs out, skip partial types.

The first half (classes, inheritance, interfaces) is needed for the domain in lecture 3. The second half (delegates, events, lambdas) is needed for LINQ in lecture 6 and MVVM in lecture 7.
-->

---

# Lecture Outline

1. Objects and encapsulation
2. What a class contains
3. Inheritance, polymorphism and interfaces
4. Records, structs and other types
5. Generics
6. Exceptions
7. Delegates, events and lambda expressions
8. Tuples

The samples are tests in `Lectures/Lecture_02/assets/sln`, some code comes from CookBook, versions `1-simple` and `2-clean-services`.

<!--
The first five points are about data and types, the rest is about behaviour. In the exercise after the lecture we use an interface, an exception and an event.
-->

---
layout: section
---

# Object-Oriented Programming

---

# What is an object?

Object-oriented programming first appeared in **SIMULA 67**. It describes a program as a set of objects, similar to those in the real world.

| | A real dog | An object in a program |
|---|---|---|
| **Properties** | length, colour of the coat, age | data in **fields** |
| **Behaviour** | barks, bites, grows older | functions, called **methods** |

An object **connects data with the behaviour** that works with them.

In C you have a `struct` and functions beside it. Here they belong together.

<!--
Ask what a dog has and what it can do. Everybody answers, and this is the whole idea. SIMULA comes from Norway and its purpose was simulation, that is why it copied the real world.
-->

---
class: large-code
---

# A dog in C#

<<< ./assets/sln/Examples/FirstDog.cs#dog {all|3|5|7|9-11}

<div class="callout">
<v-switch at="1">
<template #0>A <b>class</b> is a construction plan of an object.</template>
<template #1>Data that others can not see. The name starts with <code>_</code>.</template>
<template #2>Data that everybody can change. We will soon replace it with something better.</template>
<template #3>Behaviour.</template>
<template #4>Methods work with the hidden data. From outside nobody can set an age of −5.</template>
</v-switch>
</div>

<!--
The same dog in code. First what it has, then what it can do.

[click] Private: a secret of the dog.

[click] Public: anyone can write anything here. It is a bad example on purpose.

[click] A method. The result is written after the arrow.

[click] The dog grows older only by a birthday. That is the reason why age is hidden.
-->

---
class: large-code
---

# One class, many objects

<<< ./assets/sln/Tests/FirstDog.cs#first-dog {all|1-2|4-5|7-8}

<div class="callout">
<v-switch at="1">
<template #0>How many dogs are there and how old are they?</template>
<template #1><code>new</code> creates an object according to the plan.</template>
<template #2>A method is called on one particular object.</template>
<template #3>Only Rex is two years old, every object has its own fields.</template>
</v-switch>
</div>

<!--
Ask before the first click: how many dogs, and how old?

[click] One plan, two dogs. The second one gets another breed.

[click] We do not call a birthday of all dogs, only of Rex.

[click] Rex is two, Beth is zero. Each object has its own memory.
-->

---

# Three principles of OOP

| Principle | Meaning | What it gives you |
|---|---|---|
| **Encapsulation** | an object protects its data | a rule is in one place and can not be bypassed |
| **Inheritance** | a type extends another type | shared code and a common base |
| **Polymorphism** | one call, different behaviour | new types without changing the existing code |

Encapsulation is the most important one. You will need it in every class.

<!--
Three words for the whole lecture. Encapsulation comes now, the other two in the next chapter. If you remember only one, remember the first.
-->

---
class: large-code
---

# The same in CookBook

<<< ../_snippets/L02/ingredient.cs {all|3-4|6|8-9|11}

<CodeSource name="L02/ingredient.cs" />

<div class="callout">
<v-switch at="1">
<template #0>A <b>class</b> is a plan. <code>new Ingredient("Lemon")</code> creates an <b>object</b>.</template>
<template #1>Data: every ingredient has its own id and name.</template>
<template #2>The constructor runs when the object is created.</template>
<template #3>It refuses a value that makes no sense.</template>
<template #4>From here on, every ingredient has a valid name.</template>
</v-switch>
</div>

<!--
An ingredient has the same structure as a dog. This is the code from the exercise.

[click] Both have only get. Nobody can rename an ingredient later.

[click] It has no return type and the name of the class.

[click] We refuse the wrong value at the door. The object is not created at all.

[click] Nobody has to check it again anywhere else. This is the reward.
-->

---
class: large-code
---

# Encapsulation: hide the data

<<< ../_snippets/L02/recipe-list.cs {all|1|2}

<CodeSource name="L02/recipe-list.cs" />

<div class="callout">
<v-switch at="1">
<template #0>Who can change the ingredients of a recipe?</template>
<template #1>Only the class <code>Recipe</code>. Nobody else can see the list.</template>
<template #2>Others get a view for reading. It has no <code>Add</code>.</template>
</v-switch>
</div>

<!--
Ask: who can clear the ingredients of a recipe?

[click] The list is private. Readonly means that the variable can not point to another list, not that the list can not change.

[click] People from outside can count and print. If we returned the list itself, everybody could change it.
-->

---

# Encapsulation: offer operations

<<< ../_snippets/L02/add-ingredient.cs {all|1|3-4|6}

<CodeSource name="L02/add-ingredient.cs" />

<div class="callout">
<v-switch at="1">
<template #0>The only way to add an ingredient.</template>
<template #1>The name says what the operation means, not how it works inside.</template>
<template #2>The rule is checked every time.</template>
<template #3>The data changes only when everything is fine.</template>
</v-switch>
</div>

<!--
We have hidden the list, so we have to offer something.

[click] Not "GetList and add there", but a sentence from the kitchen: add an ingredient.

[click] The rule is in one place. No screen can forget it.

[click] We are here only when the rule holds.
-->

---
class: dense
---

# Access modifiers

| Modifier | Who can use it |
|---|---|
| **`public`** | everyone |
| **`private`** | only the same type |
| `protected` | the same type and types derived from it |
| **`internal`** | the same assembly (project) |
| `protected internal` | the same assembly **or** derived types |
| `private protected` | derived types in the same assembly |

Without a modifier, members are `private` and types `internal`. **Start with `private`** and open only what others need. More modifiers are in the part for self-study.

<!--
For the project three are enough: private, public and internal. Protected comes with inheritance. When you forget the modifier, you get the strictest one, and that is good.
-->

---
layout: section
---

# Class

---

# What a class can contain

| Member | Purpose |
|---|---|
| **field** | stores data, usually `private` |
| **property** | access to data from outside |
| **constructor** | creates a valid object |
| **method** | an operation |
| **event** | notifies others about a change |
| constant, nested type | values and types that belong to the class |
| indexer, operator | `list[0]`, `a + b` for your own types |

<!--
The contents of this chapter. We have seen a field, a constructor and a method. Now a property, events come in the third hour. You will rarely write the last two.
-->

---

# Property: a field with a guard

<<< ./assets/sln/Examples/Timer.cs#full {all|3|5-7|8-13}

From outside it looks like a field: `timer.Minutes = 5;`

<!--
We want a simple use, as with a field, and a check, as in a method.

[click] The data is private as before.

[click] Runs when somebody reads the value.

[click] Runs when somebody writes it. The word value is what stands on the right side of the assignment.
-->

---

# Property without the field

The compiler can create the field. In C# 14 it is available as `field`:

<<< ./assets/sln/Examples/Timer.cs#field-keyword {all|5|6-8}

When there is nothing to check, this is enough:

```csharp
public int Minutes { get; set; }
```

Do not use public fields. A property can get a check later without changing the code that uses it.

<!--
The same timer without the line with the field.

[click] Nothing special for reading, so only get.

[click] Field is the hidden variable. Most properties have no check, and the short form at the bottom is enough.
-->

---

# Who can set a property and when

<<< ./assets/sln/Examples/Properties.cs#kinds {all|3|4|5|6|7}

<!--
Four ways to write a property and one that has no data. Always ask: who may change it, and when?

[click] Nobody, after the object is created.

[click] Anyone and at any time. Choose it only when there is no rule.

[click] All can read it, only the class changes it. We use this one most often in the domain.

[click] The creator must fill it in and then it is fixed.

[click] It has no data. It is computed again every time, so it can never be out of date.
-->

---
class: large-code
---

# Creating and changing an object

<<< ./assets/sln/Tests/Classes.cs#order {all|1|3-4|5-6}

<div class="callout">
<v-switch at="1">
<template #0>The braces after the constructor are an <b>object initializer</b>.</template>
<template #1>Without <code>Customer</code> it does not compile, because the property is <code>required</code>.</template>
<template #2>Allowed: a public setter, and an operation of the class.</template>
<template #3>Refused by the compiler.</template>
</v-switch>
</div>

<!--
The order from the previous slide in use. What does not compile?

[click] Parentheses are the constructor, braces set properties. Try to leave the customer out.

[click] The note is free. We do not write "paid is true", we say "pay".

[click] Two errors found before the program runs. This is what the modifiers are for.
-->

---
class: large-code
---

# Constructors

<<< ./assets/sln/Examples/Rectangle.cs#constructors {all|4-8|10-12}

<!--
A constructor makes sure that there is no half-finished object.

[click] It gets the values and stores them. What base means is a matter of inheritance, we will see it soon.

[click] A rectangle without values. It does not do the work itself, it asks the other constructor.
-->

---
class: large-code
---

# Calling a constructor

<<< ./assets/sln/Tests/Classes.cs#constructors {all|1|2}

- `base(…)` calls a constructor of the parent, `this(…)` another constructor of the same class.
- The called constructor runs first, then the body of this one.
- Thanks to `this(1, 1)`, the properties are set in only one place.

<!--
Two constructors, two ways to create a rectangle.

[click] The compiler chooses by the parameters.

[click] When the type is on the left, it does not have to be repeated on the right.
-->

---

# More about constructors

- If you do not write any constructor, the compiler adds an empty one.
- If you write one with parameters, **the empty one is no longer there**.

A **primary constructor** has parameters directly after the name of the class:

<<< ./assets/sln/Examples/Properties.cs#primary {all|1|3}

- It is good for simple classes and for services that only receive other services.
- If you use the parameter in a method, it becomes a hidden field that can be changed.

<!--
The second point surprises people: you add a constructor and new without values stops working.

[click] The parameters belong to the whole class. You will see it in the services of CookBook.

[click] We copy the value to a property. Without this line nobody outside could read it.
-->

---

# Methods

An operation for others is `public`, a helper is `private`:

<<< ../_snippets/L02/rename.cs {all|1-5|7-11}

<CodeSource name="L02/rename.cs" />

<div class="callout">
<v-switch at="1">
<template #0>A public operation and a private helper.</template>
<template #1>First the check, then the change.</template>
<template #2><code>static</code>: the method does not need any object, only its parameter.</template>
</v-switch>
</div>

<!--
How to divide a class into methods.

[click] Two steps that can be read as a sentence: check the name, change it.

[click] The same check is used by the constructor, so it is written once. It works only with its parameter, so it is static.
-->

---

# Signature of a method

```csharp
public static decimal Divide(decimal a, decimal b)
```

| Part | Here | In the signature? |
|---|---|---|
| access and other modifiers | `public static` | no |
| return type | `decimal` | **no** |
| name | `Divide` | **yes** |
| types and order of parameters | `(decimal, decimal)` | **yes** |

- Two methods of one class can not have the same signature.
- The names of parameters do not matter.
- For a **delegate** the return type matters too. We will get to it.

<!--
Ask what has to be different for two methods to have the same name. The surprising row is the return type: the compiler could not know which one you want when you ignore the result.
-->

---
class: large-code
---

# Overloading and local functions

Methods may have the same name if they have different **parameters**. A body with one expression is written with `=>`:

<<< ./assets/sln/Tests/Classes.cs#overloads {all|1-2|3}

A helper used by a single method can be inside it:

<<< ./assets/sln/Tests/Classes.cs#local {all|5|3}{at:3}

<!--
The rule from the previous slide in use.

[click] One name, because it is one idea. The compiler chooses by the number of values.

[click] Only the result is different. This is not enough.

[click] A small helper inside a method. Nobody else can see it.

[click] It can be used before the line where it is written.
-->

---

# `static`

| | Belongs to | Example |
|---|---|---|
| **instance** member | one object | `recipe.Rename("Tea")` |
| **static** member | the class | `Guid.NewGuid()`, `Math.Max(1, 2)` |

- A `static class` contains only static members and you can not create it.
- Good for functions without state and for constants.
- **Avoid static variables.** They are shared by the whole application, so tests influence each other and dependencies are not visible.

<!--
Who do I ask: one recipe, or the class? Rename needs a particular recipe, Max does not need any object. The last point is the important one, it will return with tests in lecture 4.
-->

---
layout: section
---

# Inheritance and Polymorphism

---

# Shapes

![Hierarchy of shapes](./assets/img/shapes.svg)

Solid line: **is a** (inheritance). Dashed line: **can do** (interface).

<!--
This picture is the plan of the whole chapter, we will write every box in code. Read it from the bottom: a square is a rectangle, a rectangle is a shape. A label is not a shape, but it can be drawn too.
-->

---
class: large-code
---

# Abstract class

<<< ./assets/sln/Examples/Shape.cs#shape {all|1|5|7-8|9}

<div class="callout">
<v-switch at="1">
<template #0>What all shapes have in common. <code>IDrawable</code> is an interface, we will get to it.</template>
<template #1><code>abstract</code> class: you can not create "a shape", only a circle or a rectangle.</template>
<template #2><code>protected</code>: only derived classes can call it.</template>
<template #3><code>abstract</code> methods: have no body, a derived class <b>must</b> provide them.</template>
<template #4><code>virtual</code> method: has a body, a derived class <b>may</b> replace it.</template>
</v-switch>
</div>

<!--
Start with the top box. Everything that is true for every shape is here, and only once.

[click] Abstract means incomplete. Ask: what would be the area of "a shape"? Nobody knows, so nobody can create one.

[click] Protected is between private and public. Nobody else could call this constructor anyway, the class is abstract.

[click] A shape has an area and can be drawn, but we do not know how. The semicolon instead of a body is a task for the derived class.

[click] Here we do know a reasonable answer. Notice that it calls Area, which does not exist yet: the derived class will add it.
-->

---
class: large-code
---

# Derived class

<<< ./assets/sln/Examples/Circle.cs#circle {all|1|5|10-11|12}

<div class="callout">
<v-switch at="1">
<template #0>It inherits the name and adds a radius.</template>
<template #1>A class can have only <b>one</b> parent.</template>
<template #2><code>base(…)</code> calls the constructor of the parent.</template>
<template #3><code>override</code> provides the missing methods.</template>
<template #4><code>override</code> replaces the method, <code>base</code> calls the original one.</template>
</v-switch>
</div>

<!--
The first real shape. Find what it inherits, what it adds and what it replaces.

[click] The colon means "is a". There is only one parent. In C++ there can be more, in C# not.

[click] The parent has to be created first, so we pass the name to it. Only then runs our body.

[click] The two tasks from the previous slide. Without them the class does not compile, we will see it in a moment.

[click] This one is voluntary. We do not write the whole text again: base gives us the original and we add the radius.
-->

---
class: large-code
---

# The final class

<<< ./assets/sln/Examples/Square.cs#square {all|1|3|7-8}

- `Area()` comes from `Rectangle`, only the constructor makes the sides equal.
- Forgotten `override` gives a warning: the method would only *hide* the original one.
- `sealed class` can not be inherited from. A `sealed override` can not be replaced further.

<!--
The third generation: a square, a rectangle, a shape.

[click] Sealed says that the design ends here. Nobody can inherit from a square.

[click] The whole trick is in the constructor: one side is passed twice. The area is already correct, we write nothing.

[click] These two are replaced, because a square has its own name and its own picture.
-->

---
clicks: 4
---

# A promise that has to be kept

<script setup>
import session from './assets/terminal/abstract.cast?raw'
</script>

<Terminal :cast="session" />

A derived class that is not `abstract` has to implement everything that is missing.

<!--
What happens when we forget Area? One click plays one command.

[click] Read the code. Ask what is wrong before the next click.

[click] The compiler names the class and the missing method. We learn it now and not when a user runs the program.

[click] One line was added, it is highlighted.

[click] It runs. The radius is one, so the area is pi.
-->

---
class: large-code
---

# Polymorphism

<script setup>
import program from './assets/online/polymorphism.cs?raw'
</script>

<RunOnline :code="program" />

<<< ./assets/sln/Tests/Inheritance.cs#polymorphism {all|1|4-5|7}

<div class="callout">
<v-switch at="1">
<template #0>One loop for all shapes.</template>
<template #1>The variable has the type <code>Shape</code>, the objects have different types.</template>
<template #2>Which <code>Area</code> runs is decided <b>at runtime</b> by the type of the object.</template>
<template #3>A new shape does not require a change of the loop.</template>
</v-switch>
</div>

<!--
The most important slide of the chapter. We want the total area of different shapes.

[click] Three different objects in one array. It works, because each of them is a shape.

[click] There is no if and no switch. We say "tell me your area" and every object uses its own formula.

[click] Twelve, four and pi. Ask what changes in the loop when we add a triangle. Nothing.
-->

---

# What is in `text`?

<script setup>
import program from './assets/online/hiding.cs?raw'
</script>

<RunOnline v-click="1" :code="program" />

<<< ./assets/sln/Tests/Questions.cs#hiding {all}

<<< ./assets/sln/Tests/Questions.cs#hiding-use {all}

<v-click>

<div class="callout">

`black circle`. `override` is chosen by the type of the **object**, `new` by the type of the **variable**.

</div>

</v-click>

<!--
Let students vote before the click. Point at the two words that matter: override and new.

[click] Black circle. New only hides the original method. It is almost always a mistake, and the compiler gives a warning when the word new is missing.
-->

---

# What is in `label`?

<<< ./assets/sln/Tests/Questions.cs#constructor {all}

<<< ./assets/sln/Tests/Questions.cs#constructor-use {all}

<v-click>

<div class="callout">

`radius 0`. The constructor of the parent runs first, `_radius` is not set yet. **Do not call virtual methods in a constructor.**

</div>

</v-click>

<!--
Let students vote before the click: "radius 5", "radius 0", or an exception?

[click] Radius 0. The parent runs first and calls a method of a child that is not ready yet. The compiler does not warn you.
-->

---
class: large-code
---

# Interface

A contract: **what** a type can do, not how. Members are `public`, unless you write something else.

<<< ./assets/sln/Examples/Interfaces.cs#definitions {all|1-4|6-9}

<!--
An abstract class says what a type is. An interface says only what it can do. There is no data and no constructor.

[click] Whoever signs this contract can be drawn. How is not our business.

[click] A contract can also ask for a property. A circle has no corners, so it will not sign this one.
-->

---
class: large-code
---

# Implementing interfaces

After the colon comes the parent class, then **any number** of interfaces:

<<< ./assets/sln/Examples/Interfaces.cs#triangle {all|1|3|5-6}

- `Corners` comes from an interface: no `override`.
- `Area` and `Draw` are abstract in the class `Shape`: `override` is needed.
- `Triangle` is also `IDrawable`, because every `Shape` is.

<!--
A triangle has one parent and signs one more contract.

[click] First the parent, with a value for its constructor, then the interfaces.

[click] Corners is asked for by the interface. There is nothing to replace, so there is no override.

[click] These two come from the parent, where they are abstract. That is why override is here.
-->

---
class: large-code
---

# Unrelated types, the same ability

<<< ./assets/sln/Examples/Interfaces.cs#label {all|1}

<<< ./assets/sln/Tests/Inheritance.cs#interfaces {all|1|3-4}{at:2}

The loop knows nothing about shapes and labels. It needs only something that can be drawn.

<!--
Why do we need interfaces when we have an abstract class? Because of this label.

[click] A piece of text. It has no area and no reason to be a shape, but it can be drawn.

[click] Two shapes and a text in one array. An array of shapes could not do it.

[click] The same polymorphism as before. The loop knows only the contract.
-->

---

# Abstract class or interface?

| | Abstract class | Interface |
|---|---|---|
| Says | what the type **is** | what the type **can do** |
| Contains | data, constructors, code | mostly only a list of members |
| How many | one parent | any number |
| Example | `Shape`, `EntityBase` | `IDisposable`, `IRecipeRepository` |

- An interface can contain default code, but use it only when extending an existing interface.
- **Interfaces are the basis of architecture**: in lecture 3 they separate the application from the database.

<!--
When you hesitate, start with an interface: a class can have many of them, but only one parent. Choose an abstract class when there is code to share. In lecture 3 interfaces separate the application from the database.
-->

---
class: large-code
---

# Changing the type of a reference

<<< ./assets/sln/Tests/Inheritance.cs#casts {all|1-2|3|5-6|8}

<div class="callout">
<v-switch at="1">
<template #0>The object never changes, only what we know about it.</template>
<template #1>Every circle is a shape.</template>
<template #2>The type of the <b>variable</b> decides what you can call.</template>
<template #3>Not every shape is a circle, so you have to say it.</template>
<template #4>When it is not true, you get an exception.</template>
</v-switch>
</div>

<!--
There is one object on this slide and we only look at it in different ways.

[click] To a more general type: always possible, nothing has to be written.

[click] The object still has its radius, but we have said that we know only a shape. The compiler believes the variable.

[click] Back to a circle. The compiler can not be sure, so we take the responsibility. No new object is created.

[click] Here we were wrong. The program compiles and ends with an exception. How to avoid it is on the next slide.
-->

---
class: large-code
---

# Test the type safely

<<< ./assets/sln/Tests/Inheritance.cs#is-as {all|3-4|6-7}

- Prefer `is` with a variable. The compiler does not let you use it when the test fails.
- If you often ask for the type, a virtual method is probably missing.

<!--
Two ways to ask first.

[click] The question and the variable in one step. This is what you should write.

[click] The older way: null instead of an exception. You must not forget to check it.
-->

---
class: large-code
---

# Pattern matching

<<< ./assets/sln/Tests/Inheritance.cs#patterns {all|3|4|5|6}

<div class="callout">
<v-switch at="1">
<template #0>The first pattern that matches wins, so more specific ones go first.</template>
<template #1>A value.</template>
<template #2>A type and the value of its property, with a variable for the result.</template>
<template #3>An interface and a comparison.</template>
<template #4>A type only.</template>
</v-switch>
</div>

<!--
The switch expression from lecture 1 can also ask about types. It reads from top to bottom.

[click] The simplest pattern: a value.

[click] A circle, and at the same time its radius is zero. We also get a variable to work with.

[click] It works with interfaces too. A rectangle and a square end here, a triangle does not: it has only three corners.

[click] All other shapes. Ask what happens if this line is the first one: the compiler reports that the line with the circle can never be reached.
-->

---

# Subtyping and inheritance

They are often confused, because `class Circle : Shape` gives you both at once:

| | Subtyping | Inheritance |
|---|---|---|
| Says | a circle **is** a shape | a circle **reuses the code** of a shape |
| Gives | a circle can be used where a shape is expected | less code |
| Without the other one | an **interface** | an object **inside** another object |

The compiler does not check that a derived class **behaves** as expected.

<!--
Two reasons why people write the colon. Being usable instead of the parent is the good one. Saving a few lines is not enough. The next slide shows what goes wrong.
-->

---

# Is a square a rectangle?

<<< ./assets/sln/Examples/SquareProblem.cs#problem {all|9-10}

<<< ./assets/sln/Tests/SquareProblem.cs#stretch-use {all|1|2}{at:2}

`Stretch` sets the width to 10, the height to 2 and returns the area.

- In geometry yes, here **no**: a square can not keep the promise of independent sides.
- Our `Square` was correct, because the sides of our `Rectangle` can not be changed.

<!--
Everybody learned at school that it is. This rectangle can be changed, our first one could not.

[click] The square keeps its sides equal: when you set one, it changes both.

[click] We set 10 and 2, a rectangle gives 20.

[click] Ask why it is 4: the second assignment changed the width as well. This is the Liskov substitution principle: a derived type must work everywhere the parent works.
-->

---
class: large-code
---

# How to read `await`

The next samples work with a database, and that takes time:

<<< ./assets/sln/Tests/Async.cs#await {all|1|3|4}

<<< ./assets/sln/Tests/Async.cs#await-use {all|1}{at:4}

- `await`: continue when the result is ready. The thread can do other work **in the meantime**.
- `Task<string>` is a promise of a `string`, `Task` is a promise without a value.
- Do not forget `await`, and never write `.Result`. Why is in lecture 10.

<!--
Only how to read it. The project needs it in phase 2, before lecture 10. Do not explain threads.

[click] Two signs of such a method: async and Task. Async at the end of the name is a convention.

[click] Here we wait, for example for a database. The program is not frozen in the meantime.

[click] We return an ordinary string. The compiler puts it in the Task.

[click] With await we get the string. Without await we would have only the promise.
-->

---

# CookBook: what all entities have in common

<<< ../_snippets/L02/entity-base.cs {all|1|3-4}

<CodeSource name="L02/entity-base.cs" />

<<< ../_snippets/L02/ingredient-constructor.cs {all|1}{at:3}

<CodeSource name="L02/ingredient-constructor.cs" />

- `Recipe`, `Ingredient` and two more classes get the identity and the dates from here.
- `record` is a class with something extra, we will get to it.

<!--
Now the same ideas in the application you will start from.

[click] Abstract, because there is no such thing as "an entity" alone. Everything with an identity has an Id.

[click] When it was created and changed. Written once, and all entities have it. These are technical data for the database, that is why they have a public setter. Do not write the data of your own entities like this, in lecture 3 only methods change them.

[click] The same base as in the circle, only with an Id instead of a name.
-->

---

# CookBook: why is there no `Soup : Recipe`?

A soup **is** a recipe. The sentence makes sense, and still we do not inherit:

<<< ../_snippets/L02/recipe-type.cs {all|4}

<CodeSource name="L02/recipe-type.cs" />

- A soup has the same data and the same rules as a dessert. **Only a value is different.**
- An object can not change its class. A value can be corrected at any time.
- A subclass makes sense when the **behaviour** is different, as with `Area()`.

<!--
Ask first: would you write a class Soup? Let them give reasons.

[click] For us it is one value. A common mistake in projects is a class for every noun in the assignment. Ask what the soup does differently. If nothing, it is a value.
-->

---

# Inherit, or contain?

**Inherit** when all three are true:

- the sentence "a circle **is** a shape" makes sense;
- the derived type can be used **everywhere** the parent is used;
- the derived type **behaves** differently, not only has other data.

In other cases let the object **contain** another one: `Recipe` contains a list of ingredients, it does not inherit from `List`.

If `Recipe` inherited from `List<RecipeIngredient>`, anyone could call `Clear()` and break the rule about 1–10 ingredients.

<!--
The summary of the chapter for your project. Go through the three questions with the soup: the first answer is yes, the third one is no. When you are not sure, let the object contain the other one.
-->

---

# Everything is an `object`

| Method | Default for a class | Override when |
|---|---|---|
| `ToString()` | the name of the type | you want readable output |
| `Equals()` | the same object | the values should decide |
| `GetHashCode()` | by the object | **always together with `Equals`** |
| `GetType()` | the actual type | can not be overridden |

You rarely write `Equals` by hand. A **record** does it for you.

<!--
The parent of all classes, even when you do not write it. Remember one thing: Equals and GetHashCode always together, otherwise a Dictionary will not find your object. Break after this slide.
-->

---
layout: section
---

# Other Types

---
class: large-code
---

# Record: data compared by value

<<< ./assets/sln/Tests/DataTypes.cs#record {all}

<<< ./assets/sln/Tests/DataTypes.cs#record-use {all|1|2|3,5|6|7}{at:1}

One line gives you properties with `init`, a constructor, `Equals`, `ToString` and `with`.

<!--
How much code would this be as a class? About thirty lines.

[click] A constructor for free. The properties can not be changed later.

[click] We do not change Mads, we make a changed copy. This is what with is for.

[click] Two different objects with the same values are equal. With a class they would not be.

[click] Really two objects in memory.

[click] And a readable text. Good in logs and in failed tests.
-->

---

# When to use a record

- **Good for:** requests and responses, value objects, settings, messages
- **Not for:** entities with an identity. Two recipes with the same name are still two recipes. In CookBook they are records only to be short, so compare `Id`, not `==`.

Beware of collections inside a record:

<<< ./assets/sln/Tests/DataTypes.cs#record-list {all|1-2|4}

- `with` copies references too, both copies share the list.
- A record is a reference type. `record struct` is a value type.

<!--
The question is: what makes two things the same? For a person's address it is the values, for a recipe it is its identity.

[click] Two menus that look the same. Ask whether they are equal.

[click] They are not. A record compares its members, and the list is compared by reference.
-->

---
class: large-code
---

# Union: one of several types

New in C# 15. The result is a shape, or the information that there is none:

<<< ./assets/sln/Tests/Unions.cs#union {all|3}

<<< ./assets/sln/Tests/Unions.cs#union-use {all|3|4}{at:2}

- `Find` returns `FindResult`. No `_` is needed. If you forget one of the types, the compiler gives a warning.
- In lecture 3 you will see `Result`, a solution of the same problem without a union.

<!--
Find returns a shape, or it finds nothing. How do we say it in the type? Null does not say why.

[click] One of two types. Nothing else can be put in.

[click] When it is a shape, we have it in a variable.

[click] When it is not, we know what was missing. Add a third type to the union and the compiler shows every switch that forgot it.
-->

---
class: dense
---

# Struct: your own value type

<<< ./assets/sln/Tests/DataTypes.cs#struct {all|1|3-4}

<<< ./assets/sln/Tests/DataTypes.cs#struct-use {all|2|3}{at:3}

- Good for small values that do not change: coordinates, a date, an amount.
- Always write `readonly struct`, otherwise you may change a copy by mistake.
- It can implement interfaces, but it can not inherit from a class.
- **If you are not sure, use a class or a record.**

<!--
Our own type that is copied, like a number. Do not explain Deconstruct now, it comes with tuples.

[click] Readonly: nobody can change it, so nobody can change a copy by mistake.

[click] Two small numbers. It should stay this small.

[click] Remember the picture from lecture 1: this is a copy, not a second arrow.

[click] All zeros, without the constructor. A rule in the constructor can be bypassed here, that is one reason to prefer a class.
-->

---
class: large-code
---

# Extension members

They add a method or a property to a type that you can not change:

<<< ./assets/sln/Tests/DataTypes.cs#extension {all|3|5|7-8}

<<< ./assets/sln/Tests/DataTypes.cs#extension-use {all|1-2}{at:4}

The whole **LINQ** consists of extension methods for `IEnumerable<T>`.

<!--
We can not open the class string and add a method. But we can pretend.

[click] For which type, and how we call the value.

[click] A property.

[click] A method. Inside it can use only what is public.

[click] It looks as if string always had it. Where, Select and the others in LINQ are made in this way.
-->

---

# Partial types

One class can be written in several files, if all parts have `partial`.

```csharp {all|1|3-4}
public partial class RecipeEditViewModel
{
    [ObservableProperty]
    public partial string Name { get; set; }
}
```

- The other part is created by a **code generator** during compilation.
- You will meet it in MAUI: one part of a view is XAML, the other one is C#.

Do not use it to split a class that is too large. Such a class has too many responsibilities.

<!--
You will rarely write it, but you will see it in MAUI on every screen.

[click] Partial: there is another part somewhere else.

[click] The attribute is a request: write the rest for me. We come back to it in lecture 7.
-->

---
class: large-code
---

# End of an object's life

- **Memory** is released by the garbage collector. You do not know when.
- **Files and connections** are released by `Dispose()`, called by `using`. You know exactly when.

<<< ./assets/sln/Tests/Resources.cs#using {all|1-4|6}

- It works for types with the interface `IDisposable`, **even if an exception is thrown**.
- If your class owns such an object, implement `IDisposable` and pass the call on.

<!--
Ask why the garbage collector is not enough. It does not know that somebody else is waiting for the file.

[click] The file is closed at the brace. The second program can open it now.

[click] The shorter form, you will use it more often. It is closed at the end of the block it is in, here the method, even when an exception flies out.
-->

---
layout: section
---

# Generics

---

# Why generics?

We need a stack of numbers, a stack of texts and a stack of recipes. What are the options?

| Option | Problem |
|---|---|
| `IntStack`, `StringStack`, `RecipeStack` | the same code again and again |
| one stack of `object` | errors appear only at runtime, casting, slower for numbers |
| **`Stack<T>`** | none of these |

- **Inheritance** reuses code through a common parent.
- **Generics** reuse code through a template with a place for a type.

<!--
You already use generics: List of string. Now we look at why they exist and how to write our own. Only the last row has no problem.
-->

---
class: large-code
---

# A stack for anything

<<< ./assets/sln/Examples/Stacks.cs#object-stack {all|3|6-7}

<<< ./assets/sln/Tests/Generics.cs#object-use {all|2|4}{at:3}

The compiler can not help. The error appears only when the program is running.

<!--
The first idea: everything is an object, so one stack is enough for all.

[click] Really anything can be here, a number next to a text.

[click] We put an object in and we get an object back. We have lost what it was.

[click] We wanted numbers. The compiler has no reason to complain.

[click] It fails much later and somewhere else than the mistake was made.
-->

---
class: large-code
---

# A generic stack

<<< ./assets/sln/Examples/Stacks.cs#generic-stack {all|1|3|6-7}

<<< ./assets/sln/Tests/Generics.cs#generic-use {all|1|2|5}{at:4}

`T` is a **type parameter**. The user of the class decides what it is.

<!--
The same class with one change.

[click] T in angle brackets is a parameter, only it is not a value but a type.

[click] An array of T, whatever it will be.

[click] It takes T and returns T. Nothing is lost.

[click] Here we decide: T is int.

[click] The same mistake as before, now it does not compile.

[click] And we get a number, without a cast.
-->

---
class: large-code
---

# Generic methods

<<< ./assets/sln/Tests/Generics.cs#method {all}

<<< ./assets/sln/Tests/Generics.cs#method-use {all|2}{at:1}

It works for any type, because it only moves the values and does nothing else with them.

<!--
Not only a class, a single method can have a type parameter too.

[click] We do not write the type, the compiler sees two strings. The method itself never needs to know what it moves.
-->

---
class: large-code
---

# Constraints

A **constraint** says what `T` must be able to do:

<<< ./assets/sln/Tests/Generics.cs#constraint {all|1|5}

Without the constraint, the compiler would not allow `CompareTo`.

<!--
We look for the largest item. But what does "larger" mean for any T?

[click] We allow only types that can be compared with themselves. Without where T is just an object.

[click] And because of that we can ask. Try it with recipes: the compiler refuses the call.
-->

---

# The most common constraints

| Constraint | `T` must be |
|---|---|
| `where T : IComparable<T>` | a type that implements the interface |
| `where T : EntityBase` | this class or a class derived from it |
| `where T : class` / `struct` | a reference type / a value type |
| `where T : notnull` | a type without `null` |
| `where T : new()` | a type with a public constructor without parameters |

<!--
The first two are the ones you will meet. The repository in CookBook has a constraint too: it does not accept just any class.
-->

---
class: large-code
---

# Generic method in CookBook

It reads a value of any enum from the console:

```csharp {all|1-2|4}
private static TEnum ReadEnum<TEnum>(string label)
    where TEnum : struct, Enum
{
    return Enum.TryParse<TEnum>(Read(label), ignoreCase: true, out var value)
        ? value
        : throw new CookBookException($"{label} is not valid.");
}
```

<CodeSource name="L02/read-enum"> (shortened)</CodeSource>

Used as `ReadEnum<RecipeType>("Type")` and `ReadEnum<MeasurementUnit>("Unit")`.

<!--
The menu asks for the type of a recipe and for the unit. Without generics there would be two almost identical methods.

[click] T must be an enum, otherwise TryParse would not make sense.

[click] Out and Try from lecture 1. A wrong text is not a disaster, we say it politely by our own exception.
-->

---
layout: section
---

# Exceptions

<!--
The third hour starts here. What does a method do when it can not do its work?
-->

---
class: large-code
---

# Throwing an exception

<<< ./assets/sln/Tests/Exceptions.cs#throw {all|3|5-6}

<div class="callout">
<v-switch at="1">
<template #0>An exception says: <b>I can not do what you asked me for.</b></template>
<template #1>A short form of the check for <code>null</code>.</template>
<template #2>The method ends here. Write what is wrong and use <code>nameof</code> for the name of the parameter.</template>
</v-switch>
</div>

<!--
In C it would return minus one and hope that somebody checks it. An exception can not be overlooked.

[click] One line for the most common check.

[click] Nameof instead of a text: when you rename the parameter, the message changes too.
-->

---

# Catching an exception

<<< ./assets/sln/Tests/Exceptions.cs#catch {all|3-6|7-10|11-14}

An exception of another type goes on to the caller. If nobody catches it, the program ends.

<!--
The other side: somebody has called us and it failed.

[click] What may fail. Keep this part short.

[click] Letters instead of a number. We know what to do, so we catch it.

[click] A number, but too large. We need the message, so we give the exception a name. Ask what happens with null: nobody here catches it.
-->

---

# How to choose `catch`

- The **first** matching block runs. Specific types go before general ones, otherwise the code does not compile.
- A condition can be added with `when`:

```csharp
catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
```

- **Catch only what you can handle.** You can not repair a `NullReferenceException`, fix the code.

<div class="callout warning">

Never write an empty `catch { }`. The error disappears and you will look for it for hours.

</div>

<!--
Catching everything is the most common mistake in projects. An empty catch hides the error from you, not from the user. Ask yourself: what will I do with it here? If nothing, do not catch it.
-->

---
class: dense
---

# `finally` always runs

<<< ./assets/sln/Tests/Exceptions.cs#finally {all|6-9|11|12}

<<< ./assets/sln/Tests/Exceptions.cs#finally-use {all|1|2}{at:4}

To close files use `using`. The compiler turns it into `try` and `finally`.

<!--
What has to happen always? Follow the order in the log.

[click] The usual way, and in the middle it may fail.

[click] Only when it fails.

[click] Always.

[click] Without an error: start, done, clean up.

[click] With an error, done is missing, but the cleaning is there. You rarely write finally, using does it for you.
-->

---
class: large-code
---

# Passing an exception on

Add a meaning and **keep the original exception**:

<<< ./assets/sln/Tests/Exceptions.cs#wrap {all|7|9}

To pass on the same exception, for example after writing it to a log, use only `throw;`.

`throw exception;` would lose the information about where the error happened.

<!--
The user does not understand "string was not recognized". We know that it was a date.

[click] We catch the technical error,

[click] and throw one with a meaning. The original one goes inside as the second parameter, so nothing is lost.
-->

---

# What an exception tells you

| Property | Contains |
|---|---|
| `Message` | a description of the error |
| `StackTrace` | the calls that led to the error: **read it from the top** and find your first file |
| `InnerException` | the original cause |

<!--
When you ask for help, send all three. The message alone is usually not enough. The next slide shows how to read them.
-->

---
clicks: 2
---

# Reading an unhandled exception

<script setup>
import session from './assets/terminal/exception.cast?raw'
</script>

<Terminal :cast="session" />

<!--
A program that crashes. One click plays one command.

[click] Read the code. Ask which line causes the error and which line will be reported.

[click] Read the type and the message, skip the lines of the library, find our first file. Then follow the highlighted lines: 12, 6 and 2. The mistake is on line 2, the exception was thrown on line 12.
-->

---

# Common types of exceptions

| Type | Meaning |
|---|---|
| `ArgumentException`, `ArgumentNullException` | the caller passed a wrong value |
| `InvalidOperationException` | not possible in the current state of the object |
| `NullReferenceException` | an error in the code: access to `null` |
| `NotImplementedException` | not finished yet |

Use an existing type if it fits. Create your own when somebody will want to catch it separately.

<!--
The type says who made the mistake. The first row: the caller. The third row: the author of this code. Never throw NullReferenceException yourself.
-->

---
class: dense
---

# Exceptions in CookBook

An own type makes it possible to recognise a broken rule from an error in the code:

<<< ../_snippets/L02/exception.cs {all}

<CodeSource name="L02/exception.cs" />

The menu catches only this type and continues:

```csharp {all|1-4|5-8}
try
{
    AddRecipe();
}
catch (CookBookException exception)
{
    Console.WriteLine($"Error: {exception.Message}");
}
```

<CodeSource name="L02/menu-catch"> (shortened)</CodeSource>

In lecture 3 you will see another way: the operation returns a `Result`.

<!--
One line is enough for our own type. It is worth it, because now we can tell two situations apart.

[click] Here the user may enter a name that is too short.

[click] The user made a mistake, so we show the message and go on. An error in our code would not be caught here, and that is right.
-->

---
layout: section
---

# Delegates and Events

---
class: large-code
---

# Delegate: a method in a variable

<<< ./assets/sln/Tests/Delegates.cs#transformer {all|1|3}

<<< ./assets/sln/Tests/Delegates.cs#transformer-use {all|1|2}{at:3}

<div class="callout">
<v-switch at="1">
<template #0>Like a pointer to a function in C, but checked by the compiler.</template>
<template #1>The <b>type</b>: a method that takes an <code>int</code> and returns an <code>int</code>.</template>
<template #2>A method that matches the type.</template>
<template #3>The variable contains the method.</template>
<template #4>Calls the method stored in the variable.</template>
</v-switch>
</div>

<!--
Until now variables contained data. Now one will contain a method. Who knows C has seen it as a pointer to a function.

[click] A new type, like a class. The names inside do not matter, only the types do.

[click] An ordinary method. It fits, because it takes an int and returns an int.

[click] Without parentheses. We do not want the result, we want the method.

[click] With parentheses it is called. Nine.
-->

---
class: large-code
---

# Behaviour as a parameter

<<< ./assets/sln/Tests/Delegates.cs#higher-order {all|1|5}

<<< ./assets/sln/Tests/Delegates.cs#higher-order-use {all|1}{at:3}

- The loop is written once, **what to do** is decided by the caller.
- `Func<int, int>` is a ready-made type: takes an `int`, returns an `int`.

<!--
The loop is always the same, only the operation changes. So we make it a parameter.

[click] The second parameter is a method. Read Func from the left: takes an int, returns an int.

[click] We do not know what it does, and we do not need to.

[click] Square is passed without parentheses again. In lecture 6 you will see that Select is exactly this method.
-->

---

# Ready-made delegates

You rarely need your own type. The library has generic ones:

| Type | Method |
|---|---|
| `Action` | without parameters and without a result |
| `Action<string>` | takes a `string`, returns nothing |
| `Func<int>` | returns an `int` |
| `Func<int, string>` | takes an `int`, returns a `string` |
| `Predicate<int>` | takes an `int`, returns a `bool` |

In `Func`, the **last** type is always the result.

<!--
Action does something, Func returns something. That is all you have to remember. Give a few examples and let students say the type.
-->

---
class: large-code
---

# Reporting progress

<<< ./assets/sln/Tests/Delegates.cs#progress {all|1|3|8}

<div class="callout">
<v-switch at="1">
<template #0>Hard work that takes a long time. Somebody wants to know how far it is.</template>
<template #1>A method that is told the percentage.</template>
<template #2>We get it as a parameter.</template>
<template #3>We only call it. We do not know what it does with the number.</template>
</v-switch>
</div>

<!--
Copying of a large file. The method knows how far it is, but it does not know who is asking.

[click] We make our own type, because the name says what the number means.

[click] The caller passes what should happen.

[click] We announce it. It can end on the screen, in a file or in a progress bar.
-->

---
class: large-code
---

# A delegate can hold more methods

<<< ./assets/sln/Tests/Delegates.cs#reporters {all|1-2|4-5}

<<< ./assets/sln/Tests/Delegates.cs#multicast {all|1|2|4|6}{at:3}

- `+=` adds a method, `-=` removes it. When none is left, the variable is `null`.
- If the methods return a value, you get only the last one.

<!--
Two people are interested in the progress.

[click] One writes to the screen.

[click] The other one to a file.

[click] We begin with one method.

[click] The plus adds the other one. This is new compared with a pointer in C.

[click] One call, two methods.

[click] And the file contains the last value.
-->

---

# Event: notify those who are interested

The object announces **that** something happened. It does not know **who** is listening.

- **Button** → the user clicked
- **View model** → a value has changed, redraw it
- **Stock** → the price has changed

An `event` is a delegate with limited access. From outside you can only use `+=` and `-=`:

| | Public delegate | `event` |
|---|---|---|
| Subscribe and unsubscribe | yes | yes |
| Remove all others by `=` | **anyone** | nobody from outside |
| Raise it | **anyone** | only the class itself |

<!--
A radio station: it broadcasts and does not know who is listening. Then the table: a public delegate would allow anybody to silence the others, or to broadcast instead of the station.
-->

---
class: large-code
---

# Declaring and raising an event

<<< ./assets/sln/Examples/Stock.cs#stock {all|5|9-10|11}

<div class="callout">
<v-switch at="1">
<template #0>The usual form of an event in .NET.</template>
<template #1><code>EventHandler&lt;T&gt;</code>: a method with parameters <code>object? sender, T e</code>.</template>
<template #2>First change the state, so that subscribers see the new one.</template>
<template #3><code>?.</code> because without subscribers the event is <code>null</code>.</template>
</v-switch>
</div>

<!--
A stock and its price. The same three steps are in every event.

[click] What can be subscribed to. The name says what has happened, so it is in the past.

[click] We remember the old price and change it. First the change, then the announcement.

[click] Without subscribers it is null, that is why the question mark is here. This refers to who is calling.
-->

---
class: dense
---

# Data of an event

<<< ./assets/sln/Examples/Stock.cs#args {all|1}

- The class is derived from `EventArgs` and its name ends with `EventArgs`.
- Without data use `EventHandler` and `EventArgs.Empty`.

In MVVM you will meet this event of .NET. The user interface uses it to find out what to redraw:

```csharp
public interface INotifyPropertyChanged
{
    event PropertyChangedEventHandler? PropertyChanged;
}
```

<!--
What do we want to tell the subscribers? The old and the new price.

[click] The parent and the end of the name are conventions, all of .NET keeps them. The interface at the bottom is the reason why we talk about events: the whole user interface in lecture 7 works by it.
-->

---
class: large-code
---

# Subscribing to an event

<<< ./assets/sln/Tests/Delegates.cs#event-use {all|4-5|7-8|9-10|13}

An event keeps its subscribers in memory. If the source lives longer than the subscriber, **unsubscribe**.

<!--
The other side: who listens. How many prices will be in the list?

[click] A method with the shape that the event requires.

[click] We subscribe and the first change is recorded.

[click] We unsubscribe and the second one is not. A forgotten minus is a common reason why memory grows.

[click] Only the stock can announce its price. This is the difference from a delegate.
-->

---
layout: section
---

# Lambda Expressions

---
class: large-code
---

# From a method to a lambda

<<< ./assets/sln/Tests/Delegates.cs#transformer {all|3}

<<< ./assets/sln/Tests/Delegates.cs#method-to-lambda {all|1|2|3}{at:2}

A **lambda expression** is a method without a name, written where it is needed.

<!--
The method Square has one line and is used once. Does it need a name?

[click] What we want to get rid of.

[click] We know this way.

[click] The method has moved to the place where it is used. Read the arrow as "goes to": x goes to x times x.

[click] Another operation costs a few characters, not another method.
-->

---
class: large-code
---

# Forms of a lambda

<<< ./assets/sln/Tests/Delegates.cs#lambdas {all|1|2|3|4-8}

<div class="callout">
<v-switch at="1">
<template #0>On the left of <code>=></code> are parameters, on the right the result.</template>
<template #1>One parameter without parentheses. The types are known from the left side.</template>
<template #2>Several parameters.</template>
<template #3>No parameter.</template>
<template #4>Several statements need braces, and <code>return</code> if there is a result.</template>
</v-switch>
</div>

<!--
The same idea in four forms.

[click] The most common one.

[click] More parameters need parentheses.

[click] And so does none.

[click] A longer body. When it has more than three lines, give it a name and make a method of it.
-->

---

# Lambda in CookBook

<<< ../_snippets/L02/find-by-name.cs {all|3|4}

<CodeSource name="L02/find-by-name.cs" />

<div class="callout">
<v-switch at="1">
<template #0><code>Where</code> and <code>OrderBy</code> are extension methods with a delegate as the parameter. This is <b>LINQ</b>.</template>
<template #1>Which recipes to keep. The lambda also uses <code>text</code> from the surrounding method.</template>
<template #2>What to sort by.</template>
</v-switch>
</div>

<!--
This is why we have learned it. Read it as a sentence: from recipes take those that contain the text, sort them by name.

[click] The lambda is asked for every recipe: do I want this one? It returns true or false.

[click] Here it returns what to compare. More in lecture 6.
-->

---
class: large-code
---

# Closure: a lambda sees its surroundings

<<< ./assets/sln/Tests/Delegates.cs#closure {all|2|4|6}

<div class="callout">
<v-switch at="1">
<template #0>What is the result, 15 or 30?</template>
<template #1>The lambda captures the <b>variable</b>, not its value.</template>
<template #2>The variable changes.</template>
<template #3>The value is read when the lambda is called.</template>
</v-switch>
</div>

<!--
Let students vote: 15, or 30?

[click] Factor is not a parameter of the lambda, it comes from outside.

[click] We change it after the lambda was written.

[click] Thirty. The lambda does not remember the five, it remembers the variable.
-->

---
class: large-code
---

# What does the loop print?

<script setup>
import program from './assets/online/loop.cs?raw'
</script>

<RunOnline v-click="1" :code="program" />

<<< ./assets/sln/Tests/Questions.cs#loop {all}

<v-click>

<div class="callout">

`333`. All three lambdas captured the same variable `i`, and it is 3 when they are called.

Create a copy in the loop, or use `foreach`: it has a new variable in every step.

</div>

</v-click>

<!--
Let students vote before the click: 012, 222, or 333?

[click] Three times three. There is only one variable i and at the end of the loop it is 3. With foreach it would be correct.
-->

---

# Delegate or interface?

| Use a delegate when | Use an interface when |
|---|---|
| there is only one operation | several operations belong together |
| the caller writes it in place as a lambda | the implementation has its own state and name |
| there can be more subscribers | it is replaced as a whole, for example in tests |

`Where(recipe => …)` is a delegate, `IRecipeRepository` is an interface.

<!--
Both say "I need somebody who can do this". One operation written on the spot: a delegate. More operations that belong together: an interface. In the exercise we write an interface for export and an event for import.
-->

---
layout: section
---

# Tuples

---
class: large-code
---

# Tuples: several results

<<< ./assets/sln/Tests/DataTypes.cs#tuple {all|1}

<<< ./assets/sln/Tests/DataTypes.cs#tuple-use {all|1-2|4-5|7}{at:2}

Good inside a class. For public methods prefer a record, because it has a name.

<!--
We want the smallest and the largest number at once. In lecture 1 it was done by out.

[click] Two values in parentheses, and both have a name.

[click] We can keep them together,

[click] or divide them into two variables immediately.

[click] It works for our own types too. The next slide shows why.
-->

---

# Deconstruction: the opposite of a constructor

<<< ./assets/sln/Examples/Rectangle.cs#deconstruct {all|1|3-4}

<<< ./assets/sln/Tests/Classes.cs#deconstruction {all|1|3|4}{at:3}

The same way of writing works for your own class: a constructor puts values together, `Deconstruct` takes them out.

<!--
Point could do it. What has to be added to Rectangle?

[click] A method with this name. The compiler looks for it.

[click] Every out gives one value away.

[click] An ordinary rectangle.

[click] Two variables on the left, one object on the right. Here the method is called.

[click] The underscore says: I do not need this one.
-->

---

# What to remember

- An object **protects its data**: private fields, public operations.
- `virtual` and `override`: the type of the **object** decides.
- An abstract class says what a type **is**, an interface what it **can do**.
- A **record** is for data compared by value.
- Generics move errors **from runtime to compilation**.
- Catch only exceptions you can **handle**.
- A delegate is a method in a variable, an event is a delegate that others can only subscribe to.

**Next: the exercise.** We teach the command line of CookBook to export recipes, using an interface, an exception and an event.

<!--
Go back to the first point: if students take away only one thing, it should be private data and public operations. Then the break, and in the exercise we use most of this in one small program.
-->

---
layout: section
---

# For Self-Study

---

# Check your understanding

1. Why is the list of ingredients in `Recipe` private?
2. What is the difference between `abstract` and `virtual`?
3. When would you choose an interface and when an abstract class?
4. How does the comparison of two records differ from two classes?
5. What do we gain by `Stack<T>` compared to a stack of `object`?
6. Which exceptions should you catch?
7. Why does a class offer an `event` and not a public delegate?
8. Why do we need `using` for files when there is a garbage collector?

---

# Common mistakes

- **Public setters and lists everywhere:** the object can not protect its rules.
- **Inheritance only to share code:** use a method or let the object contain another one.
- **`is` for every type:** use a virtual method.
- **`catch (Exception)` around everything:** the error is hidden, not solved.
- **`throw exception;`** instead of `throw;`.
- **A forgotten unsubscribe:** the object stays in memory and still reacts.

---
class: dense
---

# All access modifiers

| Modifier | Same type | Derived type | Same assembly | Everywhere |
|---|---|---|---|---|
| `public` | yes | yes | yes | yes |
| `protected internal` | yes | yes | yes | no |
| `internal` | yes | only in the same assembly | yes | no |
| `protected` | yes | yes | no | no |
| `private protected` | yes | only in the same assembly | no | no |
| `private` | yes | no | no | no |

`file` is for types: they are visible only in the file where they are written.

Setters and getters can have their own modifier: `public string Name { get; private set; }`

---
class: dense
---

# Other modifiers

| Modifier | Used for | Meaning |
|---|---|---|
| `static` | types, members | belongs to the class, not to an object |
| `abstract`, `virtual` | members | must or may be replaced in a derived class |
| `override`, `new` | members | replaces, or only hides the original |
| `sealed` | classes, `override` | can not be inherited or replaced further |
| `readonly`, `const` | fields | set in the constructor, or during compilation |
| `partial` | types, members | is written in several parts |

Rarely: `unsafe`, `extern`, `volatile`. For asynchronous methods: `async`.

---
class: large-code
---

# Finalizer

```csharp
public class Recipe
{
    ~Recipe()
    {
        // runs some time before the memory is released
    }
}
```

- The compiler makes an override of `Object.Finalize()` from it. You can not write that override yourself.
- You do not know when it runs, or whether it runs at all.
- It is only for native resources, and even there `SafeHandle` is better. **Use `IDisposable`.**

---
class: dense
---

# Less common constraints

| Constraint | `T` must be |
|---|---|
| `where T : class?` | a reference type, `null` is allowed |
| `where T : EntityBase?` | this class or a derived one, `null` is allowed |
| `where T : U` | the same type as `U`, or derived from it |
| `where T : unmanaged` | a value type without references inside |
| `where T : allows ref struct` | anything, even a `ref struct` like `Span<int>` |
| `where T : default` | no constraint, used only when overriding a method |

More constraints can be combined: `where T : EntityBase, IComparable<T>, new()`

---
class: large-code
---

# Extension methods, the older form

The block `extension` is new in C# 14. In most code you will see `this` before the first parameter:

<<< ./assets/sln/Tests/DataTypes.cs#extension-classic {all|3}

- The call looks the same: `"soup".Shout()` returns `"SOUP!"`.
- They can not see private members, so they do not break encapsulation.

---
class: large-code
---

# Enum as a set of flags

<<< ./assets/sln/Tests/DataTypes.cs#flags {all|1|5-7}

<<< ./assets/sln/Tests/DataTypes.cs#flags-use {all|1|3}{at:3}

The values are powers of two, so each one has its own bit.

---
class: large-code
---

# Boxing

A value type stored in a variable of type `object` or an interface is copied to the heap:

<<< ./assets/sln/Tests/Generics.cs#boxing {all|1-2|3,5|6}

It costs time and memory. `List<int>` does not box, that is another reason for generics.

---
class: dense
---

# Variance: is a list of circles a list of shapes?

<<< ./assets/sln/Tests/Generics.cs#variance {all|1-3|5-7|9-10}

- `out T` in an interface: `T` only comes **out**, for example `IEnumerable<out T>`.
- `in T`: `T` only goes **in**, for example `Action<in T>`.
- You will rarely write it, but thanks to it you can pass `List<Circle>` where `IEnumerable<Shape>` is expected.

---
class: large-code
---

# A captured variable lives longer

<<< ./assets/sln/Tests/Delegates.cs#counter {all|3|4}

<<< ./assets/sln/Tests/Delegates.cs#counter-use {all|1-3|5-6}{at:3}

A local variable normally ends with the method. Here it lives as long as the lambda.

---
class: large-code
---

# Where is the variable created?

<<< ./assets/sln/Tests/Delegates.cs#counter-wrong {all|3|4}

<<< ./assets/sln/Tests/Delegates.cs#counter-wrong-use {all|2-3}{at:3}

Here `count` is **inside** the lambda, so every call starts with a new one. On the previous slide it was outside, and it survived.

---

# Lambda or local function?

| | Lambda | Local function |
|---|---|---|
| Written | in place, as a value | separately, it has a name |
| Type | a delegate | none is needed |
| Calls itself | complicated | yes |
| Overhead | an object with captured variables | usually none |

- A method expects a delegate, for example `Where(…)`: a **lambda**.
- You only want to divide a long method: a **local function**.

---
class: large-code
---

# Comparing delegates

<<< ./assets/sln/Tests/Delegates.cs#other-type {all}

<<< ./assets/sln/Tests/Delegates.cs#comparison {all|1-3|5|6}{at:1}

- Two delegates are equal if they hold the same methods **of the same objects** in the same order.
- Two delegate **types** are different even with the same signature. That is why we use `Func` and `Action`.

---
class: large-code
---

# What is inside a delegate

<<< ./assets/sln/Tests/Delegates.cs#target {all|4|5}

- `Method` describes the method, `Target` is the object it belongs to. For a static method it is `null`.
- That is why a forgotten subscription to an event keeps the subscriber in memory.

`transform(3)` is a short form of `transform.Invoke(3)`, and `transform = Square` of `transform = new Transformer(Square)`.

---
class: large-code
---

# CookBook: one method is different

Every repository loads an object by its `Id`:

<<< ../_snippets/L02/repository-get.cs {all|1}

<CodeSource name="L02/repository-get.cs" />

A recipe needs its ingredients and reviews too:

<<< ../_snippets/L02/recipe-repository-get.cs {all|1|3-4}{at:2}

<CodeSource name="L02/recipe-repository-get.cs" />

<!--
A repository loads and saves objects, more in lecture 5. Read `aggregate => aggregate.Id == id` as a condition, it is a lambda.

[click] Virtual: this is enough for most objects, but somebody may need more.

[click] A recipe does. The method has the same name, the caller does not see any difference.

[click] These two lines are the difference. Adding, updating and deleting are inherited without a change.
-->

---
class: dense
---

# CookBook: the parent calls the child

The base class of all screens decides **when** to load the data:

```csharp {all|4|7}
public async Task OnAppearingAsync()
{
    if (_forceDataRefresh)
        await LoadDataAsync();
}

protected virtual Task LoadDataAsync() => Task.CompletedTask;
```

<CodeSource name="L02/view-model-base"> (shortened)</CodeSource>

A screen decides **what** to load:

<<< ../_snippets/L02/settings-load.cs {all|1|4-5}{at:3}

<CodeSource name="L02/settings-load.cs" />

<!--
Until now the child called the parent by base. Here it is the other way round.

[click] The parent decides when. It calls a method and does not know what it does.

[click] It is virtual and empty, because some screens have nothing to load.

[click] The screen with settings replaces it.

[click] And decides what to load. This is the design pattern Template method. You will meet these classes again in lecture 7.
-->

---

# Three kinds of polymorphism

| Kind | One name works for… | In C# |
|---|---|---|
| **Subtype** | derived types | `virtual`, `abstract`, interfaces |
| **Parametric** | any type | generics: `List<T>` |
| **Ad hoc** | listed types | overloading of methods and operators |

In object-oriented programming, "polymorphism" usually means the first kind.

<!--
Only the names, you will meet them in books. All three were in the lecture.
-->

---
class: large-code
---

# Open and closed types

<<< ./assets/sln/Tests/Generics.cs#open-closed {all|1-2|3|5|6}

<div class="callout">
<v-switch at="1">
<template #0><code>SimpleStack&lt;T&gt;</code> is an <b>open</b> type: a template with a free place.</template>
<template #1>A <b>closed</b> type has the place filled in. Only closed types have objects.</template>
<template #2>Outside of a generic class or method there is no <code>T</code>.</template>
<template #3>Two closed types are two different types.</template>
<template #4>Since C# 14, <code>nameof</code> accepts an open type.</template>
</v-switch>
</div>

<!--
Two words that you will meet in documentation and in error messages.

[click] The template is filled in, we can create objects.

[click] Nobody has said what T is.

[click] A stack of numbers and a stack of texts have nothing in common except the template.

[click] A detail for logs and error messages.
-->

---
class: dense
---

# News in the language

| Version | What you can meet |
|---|---|
| C# 12 | primary constructors, collection expressions `[1, 2, ..others]`, default values of lambda parameters, `using Point = (int X, int Y);` |
| C# 13 | `params` for any collection, partial properties, `[^1] = 0` in an object initializer |
| C# 14 | `field` in properties, extension members, `recipe?.Note = "…"`, `nameof(List<>)`, partial constructors and events, your own `+=` |
| C# 15 | `union` |

The complete list: [What's new in C#](https://learn.microsoft.com/dotnet/csharp/whats-new/)

---

# References and further reading

- Microsoft, [Object-oriented programming in C#](https://learn.microsoft.com/dotnet/csharp/fundamentals/object-oriented/).
- Microsoft, [Exceptions and exception handling](https://learn.microsoft.com/dotnet/csharp/fundamentals/exceptions/).
- Microsoft, [Introduction to delegates and events](https://learn.microsoft.com/dotnet/csharp/delegates-overview).
- Joseph Albahari, [*C# in a Nutshell*](https://www.albahari.com/nutshell/).
- Jon Skeet, [*C# in Depth*](https://csharpindepth.com/).

Michal Orlíček helped to prepare the original slides.
