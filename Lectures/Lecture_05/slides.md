---
theme: ../_theme
title: Databases and Entity Framework
footer: ICS – Lecture 5 – Databases and Entity Framework
layout: cover
---

# Databases and Entity Framework

## How to save the domain, and how to see what really happens

Jan Pluskal

<!--
100 minutes, then exercise 4. Break after the part about relationships.

When time runs out, skip the slide about dates in SQLite, students can read it. Seeding, the ER diagram, registration and the messages of errors are in the part for self-study. Do not skip how to show the SQL and Include, students need them the most.
-->

---

# Lecture Outline
1. Persistence: why a file is not enough
2. Databases in short: tables, keys, SQL
3. Entity Framework: from the domain to tables
4. Relationships and deleting
5. Saving and loading: look at the SQL
6. Migrations and repositories
7. Common errors and phase 2 of the project

<!--
In lecture 4 we used a database in tests and I said: more next week. So here it is.

Phase 1 is due on Sunday. Today is for phase 2.

Most students have the course about databases in the same semester. They have probably seen tables there, but not queries, joins and transactions. So points 1 and 2 start from zero. Ask who has already written a SELECT and go faster if it is most of them.
-->

---
layout: section
---

# Persistence

---
class: large-code
---

# What is left when the program ends?

```csharp
var recipes = new List<Recipe>();       // in the memory of the program
```

The list lives **only in memory**. When the application ends, the operating system takes the memory back and the recipes are gone.

**Persistence** = the data **outlive the program**. They are saved on a disk and the next start reads them again.

<div v-click="1" class="callout">

You already did it once: in exercise 2 we saved recipes to a **JSON file**. Is it enough?

</div>

<!--
Start from what they know: a list of recipes in CookBook. Ask what happens to it when they close the console.

[click] Let them think for a moment. For one user and twenty recipes it is enough, and many small applications do it that way.
-->

---
class: dense
---

# Why is a file not enough?

There are 10 000 recipes in `recipes.json`. What do we have to do to...

| Task | A JSON file | A database |
|---|---|---|
| change one name | write the whole file again | changes one row |
| find recipes with lemon | read everything to memory | finds them and returns only those |
| two programs change two recipes at once | the second one overwrites the first | both changes are saved |
| the power goes off while saving | half of a file | the old data, or the new ones |
| save a recipe without a name | nobody notices | refuses it |

<!--
Go row by row and always ask about the file first.

The second row is the one we will meet all the time: the work is done where the data are, not in our program. In the project you must not load a whole table and search in it in C#.

If both programs change the same recipe, a database alone is not enough either, there is a slide about it in the part for self-study.

All of this could be written by hand over a file. The result would be a database, only a worse one.
-->

---

# What is a database?

<img src="./assets/img/database.svg" alt="The application asks in SQL, the database system returns rows and works with files" class="max-h-44">

- **Database:** organised data. **Database system:** the program that takes care of them. In everyday speech, "database" means both.
- Our code never works with the files. It asks in **SQL** and gets the answer.
- **Relational** databases keep data in **tables**. There are other kinds, we use this one.

A database can be a **server** for many applications (PostgreSQL), or a **library** inside one application (**SQLite**).

<!--
Go through the picture from the left. The application sends a question, the system finds the data in its files and returns rows.

SQL is a language, we look at it in a moment.

SQLite is in every phone and in every browser. It is one file and nothing has to be installed, so we use it in the course. A server is needed when more computers work with the same data.
-->

---
layout: section
---

# Databases in Short

---

# A table

| Id | Name | Duration |
|---|---|---|
| r1 | Lemonade | 300 |
| r2 | Soup | 1800 |
| r3 | Lemonade | 600 |

- **Row** = one recipe. **Column** = one property, and it has a **type**: text, number...
- All rows have the same columns. The list of tables and columns is called the **schema**.

<div v-click="1" class="callout">

There are two lemonades. How do we say which one we want to delete? By the **primary key**: a column that is **different in every row**. Here it is `Id`.

</div>

<!--
A table is similar to a sheet in Excel, only with strict rules. Compare it with C#: the table is a class, the row is an object, the column is a property.

[click] The name is not enough, it can be the same twice, and it can change. You know this from lecture 3: an entity has an identity. The primary key is the same thing in a database. In our domain it is a Guid, here the ids are short to be readable.
-->

---
class: dense
---

# Why not everything in one table?

| Recipe | Duration | Ingredient | Amount | Unit |
|---|---|---|---|---|
| Lemonade | 300 | Lemon | 3 | Pieces |
| Lemonade | 300 | Water | 500 | Ml |
| Soup | 1800 | Water | 1000 | Ml |

What happens when we want to...

- rename `Water`? We have to find **all rows**, and when we miss one, there are two different waters.
- add `Sugar` that no recipe uses yet? **There is no row for it.**
- delete the soup? If it were the only recipe with water, **water would disappear** too.

<div v-click="1" class="callout">

**Every fact should be written only once.** So we make a table for each kind of thing and connect them.

</div>

<!--
This is what everybody would draw first, and in Excel it is even right. Ask the three questions one by one.

[click] You know the rule from code: do not repeat yourself. In the course about databases it is called normalisation and there is much more about it. For us it is enough to have one table for one kind of thing.
-->

---

# Tables connected by keys

<img src="./assets/img/tables.svg" alt="Three tables with example rows" class="max-h-56">

**Foreign key** = a column with the primary key of a row in **another** table.

A row in the middle is an **entry**: one ingredient in one recipe, and its amount.

**Can you read it?** What is in the soup, and how much?

<div v-click="1" class="callout">

`r2` → the entry `e3` → `i2`: **1000 ml of water.** Water is written only once.

</div>

<!--
The same data as on the previous slide, now in three tables. The red arrows show where the foreign keys lead. We will use the word entry all the time: lemonade has two entries.

Give them half a minute for the question. They have to go from the soup through the middle table to the ingredients.

[click] First find r2 in the middle table, then i2 on the right. A database does exactly the same when it answers. We come back to this picture several times.
-->

---
class: large-code
---

# Four commands of SQL

```sql {all|1-2|4|6|8}
SELECT Name, Duration FROM Recipes
WHERE Duration < 600;

INSERT INTO Ingredients (Id, Name) VALUES ('i3', 'Sugar');

UPDATE Recipes SET Name = 'Best lemonade' WHERE Id = 'r1';

DELETE FROM Ingredients WHERE Id = 'i3';
```

<div class="callout">
<v-switch at="1">
<template #0>We say <b>what</b> we want, not how to find it. Capital letters are only a habit.</template>
<template #1><b>Read:</b> which columns, from which table, and only rows for which the condition is true.</template>
<template #2><b>Add</b> a row: the columns, and then their values in the same order.</template>
<template #3><b>Change</b> a column in the rows that match.</template>
<template #4><b>Delete</b> the rows that match. Without <code>WHERE</code> it would be <b>all of them</b>.</template>
</v-switch>
</div>

A command that reads is called a **query**. `SELECT *` means all columns.

<!--
This is most of the SQL we need today. JOIN and transactions come on the next slides. You will not write it, Entity Framework does, but you have to be able to read it.

[click] Read it aloud, it is nearly an English sentence.

[click] One new row in one table.

[click] The key in the condition, so exactly one recipe changes.

[click] The sugar goes away again. Nothing points to it, so the database allows it. Ask what the last command does without WHERE. Everybody does this mistake once.
-->

---
class: large-code
---

# JOIN puts the tables together

What is in the lemonade? The names are in one table, the amounts in another one.

```sql {all|2|3|4|1}
SELECT Name, Amount, Unit
FROM RecipeIngredient
JOIN Ingredients ON RecipeIngredient.IngredientId = Ingredients.Id
WHERE RecipeId = 'r1';
```

<div class="callout">
<v-switch at="1">
<template #0>One query, two tables.</template>
<template #1>We start with the entries. They have the amounts, but only keys of ingredients.</template>
<template #2>To each entry <b>add the row</b> of the ingredient whose key it has.</template>
<template #3>Only entries of the lemonade.</template>
<template #4>And now we can take columns <b>from both tables</b>.</template>
</v-switch>
</div>

<!--
Go back to the picture with three tables if they are lost. JOIN does what you did with your finger when you were looking for the soup.

[click] The middle table.

[click] ON says which rows belong together: the foreign key is the same as the primary key.

[click] You know WHERE already.

[click] The name comes from the ingredient, the amount and the unit from the entry. Remember the word JOIN, we will look for it in the SQL from Entity Framework.
-->

---
clicks: 3
---

# The same in a real database

<script setup>
import join from './assets/terminal/join.cast?raw'
</script>

<Terminal :cast="join" />

<!--
The three tables from the picture in a real SQLite database. The command sqlite3 sends one query and prints the result as a table.

[click] Recipes shorter than ten minutes. The duration is in seconds.

[click] What is in the lemonade, without JOIN. We get only keys, i1 and i2. For a person it is useless.

[click] The query from the previous slide, on one line. Now we can read it: three lemons and half a litre of water.
-->

---

# A database guards the data

| Rule | What it says |
|---|---|
| `NOT NULL` | the value must not be missing |
| `PRIMARY KEY` | every row has a different one |
| `UNIQUE` | no two rows with the same value, for example a user name |
| `FOREIGN KEY` | the row it points to exists |

These rules are called **constraints**. A command that breaks one of them **fails and changes nothing**.

<div v-click="1" class="callout">

"A recipe has 1 to 10 ingredients" is not here. **Rules of the domain stay in the domain**, the database is only the last check.

</div>

<!--
You write them once and they hold for everybody who works with the database, also for a colleague who changes the data by hand.

NULL means that there is no value. It is not zero and it is not an empty text. It is the same as null in C#.

[click] Do not move the logic from the domain to the database. Both have their place: the domain knows why, the database is the last check.
-->

---
class: large-code
---

# All, or nothing

A lemonade with two ingredients means **three rows in two tables**. What if the program crashes after the second one?

```sql {all|1,5|2-4}
BEGIN TRANSACTION;
INSERT INTO Recipes ...;
INSERT INTO RecipeIngredient ...;     -- lemon
INSERT INTO RecipeIngredient ...;     -- water
COMMIT;
```

**Transaction** = commands that belong together. Until `COMMIT` nothing is final, and when something fails, the database returns to the state **before the first one**.

<!--
Without a transaction there would be a lemonade without water in the database, and nobody would know that it is not complete.

[click] The beginning and the end. In the examples you will usually see a transfer of money: take it from one account, add it to another one.

[click] These three are saved together, or none of them is.

You will not write this either. Entity Framework does it every time you save, but you should know what it promises you.
-->

---
layout: section
---

# Entity Framework

---

# Objects and tables do not match

| In C# | In a database |
|---|---|
| a list inside an object | rows in another table |
| a reference to an object | a foreign key |
| `RecipeName`, a value object | a column with text |
| private constructors, rules | rows with any values |
| the same object = the same reference | the same row = the same primary key |

Somebody has to **translate** between them. By hand, or with a library.

**ORM** = object-relational mapping. We use **Entity Framework Core**.

<!--
Every row is work that somebody has to do when saving and loading. Remember the first and the last one, they cause the most surprises later.

ORM is any library that does this translation. Entity Framework Core is the one from Microsoft.
-->

---
class: large-code
---

# The same query by hand and with EF

<<< ./assets/sln/Tests/LoadingTests.cs#by-hand {all|2|3|5-7}

<div v-click="4">

<<< ./assets/sln/Tests/LoadingTests.cs#by-ef {all}

Entity Framework writes the SQL, passes the parameters and creates the objects.

</div>

<!--
Find the recipe called lemonade, first without any ORM.

[click] SQL is only text for the compiler. A typing error shows up when the program runs.

[click] The value goes in as a parameter. Never put it into the text of the SQL yourself, that is SQL injection.

[click] And then read the columns by their order, one by one.

[click] The same thing in C#. The name is a value object from our domain, and we compare it as any other value. The compiler checks the names, and the result is a list of recipes. How it works inside is a topic of the next lecture.
-->

---

# What EF does, and what stays with you

- **It writes the SQL** for queries and changes.
- **It creates the tables** from your classes, and changes them later.
- **It knows what you have changed** in the objects.

<div class="callout warning">

It does not know **what you wanted**. It can load a million rows because of one word, and it will not say anything.

</div>

So today we look at the SQL all the time. You do not have to write it, **you have to read it**.

<!--
Three things it does for you, and each has its chapter today.

The warning is the most important sentence of this lecture. In the part about saving and loading you will see how to display the SQL.
-->

---

# Which database?

**SQLite:** one file, no server, nothing to install. It is enough for the project.

| | Package |
|---|---|
| SQLite | `Microsoft.EntityFrameworkCore.Sqlite` |
| PostgreSQL | `Npgsql.EntityFrameworkCore.PostgreSQL` |
| SQL Server | `Microsoft.EntityFrameworkCore.SqlServer` |

The package for one database is called a **provider**. EF is the same, the SQL is different.

**Open the file and look inside:** Rider and Visual Studio Code can do it, or [DB Browser for SQLite](https://sqlitebrowser.org).

<!--
SQLite is a library inside our application, so a MAUI application can have its own database in the phone. The other two are separate programs, usually on a server.

Do not think that you can change the database by changing one line. Most of the code stays, but the migrations have to be created again.

Everybody in the team should be able to open the database and look at the rows. It answers half of the questions.
-->

---

# Dates in SQLite

SQLite has no type for a date, it saves a **text**. So it depends on what you choose:

| Type in C# | Compare and sort in the database |
|---|---|
| **`DateOnly`**: a day | yes |
| `DateTime`: a day and a time | yes |
| `DateTimeOffset`: also a time zone | **no**, the query ends with an exception |

For a day of a rental take `DateOnly`.

<!--
A small table that saves an evening. The domain compiles, saving works, and the first filter by a date ends with an exception.

The reason: the same moment can be written with different time zones, and texts can not be compared then. In PostgreSQL it works.
-->

---

# Where it belongs

<img src="./assets/img/layers.svg" alt="Infrastructure depends on Application, Application depends on Domain" class="max-h-68">

**Nearly all of today happens in one project**, `Infrastructure`. Only the interfaces of repositories are in `Application`. We will not change the domain.

<!--
The picture from lecture 3, without the presentation. The arrows are references between projects, everything points to the domain.

Packages of Entity Framework are in the lowest box. If you need to add one to the domain, something is wrong.
-->

---
layout: section
---

# From the Domain to Tables

---

# DbContext represents the database

<<< ./assets/sln/Infrastructure/CookBookDbContext.cs#context {all|1|3-4|6-7}

<div class="callout">
<v-switch at="1">
<template #0>One class for the whole database.</template>
<template #1><b>Options</b> say which database it is. The application passes a file, a test passes a database in memory.</template>
<template #2><b>DbSet</b>: you can ask it for recipes, add them and delete them. The table has the same name.</template>
<template #3><b>The model:</b> how classes are saved to tables. It is in separate classes, which this line finds.</template>
</v-switch>
</div>

<!--
This is the class we have only used so far.

[click] The constructor gets the options, just like any other dependency from the last lecture.

[click] There is a set for each aggregate root. RecipeIngredient is not here, because nobody should work with it without its recipe. It still has its table.

[click] We write these classes in a moment. When you forget this line, nobody uses them.
-->

---
class: dense
---

# What EF finds out by itself

| In the class | In the database |
|---|---|
| `DbSet<Recipe> Recipes` | table `Recipes` |
| property with a getter and a setter, also a private one | column with the same name |
| `Guid Id` or `RecipeId` in the class `Recipe` | primary key |
| `string` | required: `NOT NULL` |
| `string?` | may be empty: `NULL` |
| a list of other entities | a relationship and a foreign key |

These rules are called **conventions**. You configure only what is different.

<!--
Conventions are the reason why the simplest class works without any setting.

The second row has a trap: a property without any setter is not found automatically, it has to be configured. The fifth row is a good reason to use the question mark correctly.

But our domain is not that simple.
-->

---
class: large-code
---

# Will this work?

A context with our domain and **no configuration**:

```csharp
public DbSet<Recipe> Recipes => Set<Recipe>();
```

<div v-click="1">

```text
No suitable constructor was found for the type 'Recipe'.
Cannot bind 'name', 'duration' in
    'Recipe(Guid id, RecipeName name, RecipeDuration duration)'
```

</div>

<div v-click="2" class="callout">

It is not about the constructor. EF does not know how to save **`RecipeName`**, so it can not pass it there either.

</div>

<!--
Vote: works, or fails?

[click] It fails at the first use of the context, also when you only ask for ingredients. The model is always built as a whole. The message is shortened.

[click] The message leads you to the constructor and people start to change the domain. Look at what it can not bind: both parameters are value objects.
-->

---
class: large-code
---

# A value object is one column

<<< ./assets/sln/Infrastructure/RecipeConfiguration.cs#name {all|1|3|4}

<div class="callout">
<v-switch at="1">
<template #0>A <b>conversion</b>: two functions, one for each direction.</template>
<template #1>Which property we talk about.</template>
<template #2><code>RecipeName</code> → <code>"Lemonade"</code>. This is what will be in the column.</template>
<template #3><code>"Lemonade"</code> → <code>RecipeName</code>. It checks the rule again.</template>
</v-switch>
</div>

<!--
The domain does not change, we only explain it to Entity Framework.

[click] A lambda with the property, so renaming in the IDE works.

[click] When saving, take the text out.

[click] When loading, the same method as everywhere else. If somebody writes a name with two letters directly to the database, Value throws an exception. That is good, we learn about broken data at once.
-->

---
class: large-code
---

# A value object with two values

`Portions` from lecture 3 has `From` and `To`. That is **two columns**:

<<< ./assets/sln/Tests/PortionsTests.cs#complex-property

<<< ./assets/sln/Tests/PortionsTests.cs#complex-query {all|2}

```sql {all|all|1}{at:1}
WHERE "m"."Portions_To" >= @people
```

<div v-click="2" class="callout">

Do not save two values as **one text**. A query could not ask for only one of them.

</div>

<!--
Not everything fits into one column. ComplexProperty says: this object has no table and no id, its values belong to the table of the meal.

[click] In a query we go inside the object, and EF knows the column.

[click] It is tempting to write a conversion to "4-6". It works until the first question about the numbers.
-->

---
class: large-code
---

# One class for one entity

```csharp {all|1|3|5-8}
public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.Property(recipe => recipe.Name).HasConversion(...);
        builder.Property(recipe => recipe.Duration).HasConversion(...);

        builder.HasMany(recipe => recipe.Ingredients)...
    }
}
```

<div class="callout">
<v-switch at="1">
<template #0>The project <code>Infrastructure</code>, the folder <code>Configurations</code>.</template>
<template #1>The interface says which entity it is for. <code>ApplyConfigurationsFromAssembly</code> looks for it.</template>
<template #2>The only method.</template>
<template #3>Everything about saving a recipe is here.</template>
</v-switch>
</div>

This way of writing, method after method, is called the **Fluent API**.

<!--
Where do the lines from the previous slide belong? Three dots mean that the code is shortened.

[click] One class for each entity.

[click] It is called once, when the model is created.

[click] Conversions for value objects and relationships. The next chapter is about the last line.
-->

---
class: large-code
---

# Why not attributes?

You will find this in many tutorials:

```csharp
[Table("Recipes")]
public class Recipe
{
    [Key] public Guid Id { get; set; }
    [Required, MaxLength(100)] public string Name { get; set; }
}
```

- The **domain** now knows that it is saved in a database.
- Attributes can not do conversions, and they can do only a part of the relationships.
- `[MaxLength]` checks nothing in the domain. **A rule belongs to `RecipeName`.**

**In the project use only the Fluent API.**

<!--
It works, and for a small application without a domain it is fine.

In our architecture it is a mistake: the innermost layer would talk about tables. The third point is a common misunderstanding: the attribute is a message for the database, it does not check the value when you create the object. And SQLite does not check the length at all.
-->

---

# Private constructors stay private

```csharp {all|3|5}
public record Recipe : EntityBase, IAggregateRoot
{
    public RecipeName Name { get; private set; }

    private Recipe(Guid id, RecipeName name, RecipeDuration duration) : base(id) { ... }
}
```

EF calls the **private constructor**. It matches parameters to properties **by name**: `name` → `Name`.

<div class="callout">

You do not need an empty constructor, `public set` or `virtual`. **Do not open the domain because of the database.**

</div>

<!--
How does it create a recipe when the constructor is private? With reflection, it can see everything.

[click] A private setter is enough. A property without a setter works too, when you configure it.

[click] The names have to match. If a parameter was called title, you would see the error from a few slides ago. EF does not call Create, so a recipe from the database does not go through its rules, only its value objects do.

When you see advice on the internet to add a public parameterless constructor, it is for older versions.
-->

---
class: large-code
---

# Three more lines you will need

**Ids** are created in the domain, `Guid.NewGuid()`. Tell it to EF:

<<< ./assets/sln/Infrastructure/RecipeIngredientConfiguration.cs#id

**An enum** is saved as a number. As text, it can be read:

<<< ./assets/sln/Infrastructure/RecipeIngredientConfiguration.cs#unit

**A unique index**: no two ingredients with the same name.

<<< ./assets/sln/Infrastructure/IngredientConfiguration.cs#unique

<div v-click="1" class="callout warning">

An enum saved as **numbers**: adding a new value to the **middle** of it changes the meaning of the saved data.

</div>

<!--
The first line looks useless. Remember it, in the part about saving it will save us from the strangest error of this lecture.

The second one is a decision: numbers are smaller, text can be read in the database.

The third one is the constraint UNIQUE from the beginning. An index is like the one at the end of a book, the database finds the name without reading the whole table. In the project you need it for the inventory number and the user name.

[click] Zero was pieces, one was millilitres. Somebody adds kilograms between them, and all millilitres in the database are kilograms now. With text it can not happen.
-->

---
class: large-code
---

# And this is the result

```sql {all|2|3|4}
CREATE TABLE "Recipes" (
    "Id" TEXT NOT NULL CONSTRAINT "PK_Recipes" PRIMARY KEY,
    "Name" TEXT NOT NULL,
    "Duration" REAL NOT NULL
);
```

<div class="callout">
<v-switch at="1">
<template #0>EF wrote this SQL from our class and its configuration.</template>
<template #1>The property <code>Id</code> is the primary key by convention. SQLite has no type for a Guid.</template>
<template #2><code>RecipeName</code> is only text here.</template>
<template #3><code>RecipeDuration</code> is a number of seconds. That was our decision in the conversion.</template>
</v-switch>
</div>

<!--
Compare it with the class. There is nothing about the smallest length of the name, the rules stay in the domain.

[click] SQLite has only a few types: TEXT, REAL, INTEGER and BLOB.

[click] The conversion works.

[click] Why not TEXT for a duration? We want to sort and compare in the database, and with a number it works.

And the ingredients? They are not here, they need another table.
-->

---
layout: section
---

# Relationships

---
class: dense
---

# How many of them belong together?

| | Example | In the database |
|---|---|---|
| **1:N** | a recipe has many entries, an entry has one recipe | foreign key in the table of entries |
| **M:N** | a recipe has more ingredients, an ingredient is in more recipes | **a table between them** with two foreign keys |
| **1:1** | a user and their settings | foreign key with a unique value, or one table |

**N** and **M** mean "any number". The foreign key is always on the side of **many**.

<!--
Read it from both sides: how many entries has a recipe, how many recipes has an entry.

Ask for examples from the rental: a rental and its user is 1:N, a rental and the items is M:N.
-->

---

# M:N is two times 1:N

<img src="./assets/img/tables.svg" alt="Three tables with example rows" class="max-h-56">

- One recipe has many entries, one ingredient is in many entries.
- The table in the middle has **data of its own**: the amount and the unit.

In C# it is the class `RecipeIngredient`, you know it from exercise 3.

<!--
The picture from the beginning. Follow the red arrows, each of them is one 1:N.

Ask where the amount belongs. Not to the recipe, not to the ingredient. It belongs to the pair.
-->

---

# In your project: a rental and its items

A rental has more items. The same item is, over time, in more rentals. **M:N.**

**Which data belong to the pair**, not to the rental and not to the item?

<div v-click="1">

| `Rentals` | `RentalItems` | `Items` |
|---|---|---|
| who, from, to | **returned on**, state after return | inventory number, name |

- "Returned on" belongs to one item **in one rental**.
- EF can create a table for M:N by itself, from two lists. It has only two foreign keys, so there is **no place for your data**.

<div class="callout">

M:N in the project has to have **its own entity**, in the domain and in the database.

</div>

</div>

<!--
The same picture, only the names are different. Let them answer first.

[click] When it was returned, and in what state.

In tutorials you will see two lists that point to each other and nothing more. It is short, and it is enough for tags on an article. Not for a rental.
-->

---
class: large-code
---

# 1:N: a recipe owns its entries

<<< ./assets/sln/Infrastructure/RecipeConfiguration.cs#ingredients {all|1|2|3-4|5}

<div class="callout">
<v-switch at="1">
<template #0>Read it as a sentence: a recipe has many entries, and each entry has one recipe.</template>
<template #1>The list in the class. EF writes directly to the private field <code>_ingredients</code>.</template>
<template #2>Empty: an entry has no property with its recipe, and it does not need one.</template>
<template #3>The foreign key is only in the table, not in the class: a <b>shadow property</b>. <code>IsRequired</code>: there is no entry without a recipe, so <code>NOT NULL</code>.</template>
<template #4>When we delete a recipe, its entries are deleted too.</template>
</v-switch>
</div>

<!--
Start with the owner, the recipe.

[click] Ingredients is read-only from outside. EF finds the field with the same name and an underscore.

[click] In the domain you go from the recipe to its entries, never back.

[click] The table has to know the recipe, the class does not. CookBook has a property RecipeId instead, both are right.

[click] An entry without its recipe makes no sense.
-->

---
class: large-code
---

# M:N: an entry points to an ingredient

<<< ./assets/sln/Infrastructure/RecipeIngredientConfiguration.cs#ingredient {all|1-2|3|4}

<div class="callout">
<v-switch at="1">
<template #0>The second half of M:N, in the configuration of <code>RecipeIngredient</code>.</template>
<template #1>One ingredient, many entries. Neither class has a property for it, so the brackets are empty.</template>
<template #2>The entry has only <code>IngredientId</code>. The ingredient is another aggregate.</template>
<template #3>An ingredient that is used can not be deleted.</template>
</v-switch>
</div>

**Between aggregates only an id.** Inside one aggregate a list.

<!--
The other direction, from the entry to the ingredient.

[click] The type is in the angle brackets, because there is no property to take it from.

[click] You know the reason from exercise 3: who loads a recipe should not be able to change an ingredient. The database still checks that the ingredient exists. CookBook has a property for the ingredient here, but only for queries: when the domain touches it, it throws.

[click] The next slide is about this line.
-->

---
class: dense
---

# What happens to the others when I delete?

| `OnDelete` | When I delete a recipe... | Good for |
|---|---|---|
| `Cascade` | its entries are deleted too | parts of one aggregate |
| `Restrict` | it is refused while it has entries: by the database, or already by EF when they are loaded | another aggregate, history |
| `SetNull` | entries stay, with an empty foreign key | an optional relationship |

**When you write nothing:** a required foreign key means **`Cascade`**, an optional one only empties the key, in entities the context has loaded.

<div class="callout warning">

Always write it. With `Cascade` on the ingredient, deleting salt would silently delete it **from all recipes**.

</div>

<!--
Deleting is a decision about your domain, not a technical detail.

Ask: a user of the rental leaves and we delete them. What should happen to their rentals? The history should stay, so Restrict, or do not delete the user but mark them as inactive.

The default value is dangerous: a required foreign key is a cascade. A recipe could stay without any ingredient, although our domain does not allow it. The database does not know that rule.
-->

---
class: large-code
---

# What happens?

Lemonade is saved and it uses a lemon. The relationship has `Restrict`.

<<< ./assets/sln/Tests/SavingTests.cs#delete-used {all|3}

<div v-click="2">

```text
DbUpdateException: An error occurred while saving the entity changes.
                   See the inner exception for details.
  InnerException: SQLite Error 19: 'FOREIGN KEY constraint failed'.
```

**The important message is in the inner exception.** Look there first.

</div>

<!--
Vote: the lemon is deleted, the recipe is deleted, nothing happens, or an exception.

[click] The answer comes on this line, not on Remove. Remove has not sent anything yet.

[click] An exception, and it says nothing useful. Read the inner one: a foreign key.

In the application, ask first how many recipes use the ingredient and return a Result with a nice error. The database is the last line of defence. CookBook does both.

Then a break.
-->

---
layout: section
---

# Saving and Loading

---
clicks: 5
---

# Look at the SQL

<script setup>
import sql from './assets/terminal/sql.cast?raw'
</script>

<Terminal :cast="sql" />

<!--
A small program: a recipe with two ingredients is already saved. One click plays one step.

[click] This is how you turn it on. LogTo gets a method and calls it with every SQL command. Here it prints to the console.

[click] The program loads the lemonade and prints how many ingredients it has. Vote: two, zero, or an exception?

[click] Zero. No exception, no warning. And now read the SQL: there is only the table Recipes, nobody has asked for ingredients. LIMIT 2 is there because Single wants to know whether there are more of them.

[click] We say that we want the ingredients too. The green line is the new one.

[click] LEFT JOIN adds the second table, and there are two ingredients. The SELECT in brackets finds the lemonade first, because LIMIT has to count recipes and not their ingredients. You know JOIN from the beginning. LEFT means that a recipe without any ingredient stays in the result too. You do not have to be able to write this SQL. You have to see that the table you need is there.
-->

---

# How to see the SQL

**In the application**, when you create the options:

```csharp
options.UseSqlite(connectionString)
    .LogTo(Console.WriteLine, LogLevel.Information)
    .EnableSensitiveDataLogging();      // also values of parameters, only on your computer
```

**In MAUI** there is no console: `.LogTo(text => Debug.WriteLine(text), LogLevel.Information)`

**In a test**, to its output: `.LogTo(output.WriteLine, LogLevel.Information)`

**One query**, without running it, also in the debugger:

<<< ./assets/sln/Tests/LoadingTests.cs#to-query-string

<!--
Copy the first one to the project on the first day. Without the last line you see question marks instead of values. In a real application it would write personal data to a log, so never leave it on there.

Debug.WriteLine writes to the output window of the IDE, when the application runs with the debugger.

In a test, output is ITestOutputHelper from the constructor of the test class. Exercise 4 uses it.

The last one is the fastest: stop in the debugger and ask the query for its SQL.
-->

---
class: large-code
---

# Ask for what you need

<<< ./assets/sln/Tests/LoadingTests.cs#include {all|2|3}

```sql
SELECT ... FROM (
    SELECT ... FROM "Recipes" AS "r" WHERE "r"."Id" = @id LIMIT 2
) AS "r1"
LEFT JOIN "RecipeIngredient" AS "r0" ON "r1"."Id" = "r0"."RecipeId"
```

<div class="callout">
<v-switch at="1">
<template #0>Without <code>Include</code> the list is <b>empty</b>, and nothing tells you.</template>
<template #1><code>Include</code> loads the entries in the same query.</template>
<template #2><code>SingleAsync</code> sends the query and waits for the result.</template>
<template #3><code>SingleAsync</code> sends the query and waits for the result.</template>
</v-switch>
</div>

<div v-click="3" class="callout warning">

An aggregate loaded without its parts is dangerous: `recipe.AddIngredient(...)` would count an empty list.

</div>

<!--
The same thing with our domain. The SQL has the same shape as in the recording: first find the recipe, then join its entries.

[click] Say what you want. For a list inside a list there is ThenInclude.

[click] Until this method, nothing is sent. More about it next week.

[click] The recipe would let you add an eleventh ingredient, because it sees none. So the aggregate has to be loaded always as a whole. In the chapter about repositories we write it only once.
-->

---
class: large-code
---

# Nothing is saved until SaveChanges

<<< ./assets/sln/Tests/SavingTests.cs#add {all|4|5|6}

<div class="callout">
<v-switch at="1">
<template #0>How many <code>INSERT</code>s are sent, and when?</template>
<template #1>None. The context only remembers the lemon.</template>
<template #2>None. It remembers the recipe and everything inside it, so also its entry.</template>
<template #3>Three, for three tables. <b>All of them, or none:</b> it is one transaction.</template>
</v-switch>
</div>

<div v-click="3">

EF finds the right order: first the ingredient and the recipe, then the entry that points to them.

</div>

<!--
We have not written a single INSERT.

[click] Add does not work with the database, that is why it is not asynchronous.

[click] We have not added the entry, it is a part of the recipe.

[click] The transaction from the beginning of the lecture: when the third one fails, the first two do not stay in the database. So call SaveChanges once at the end of the operation, not after every line.
-->

---

# The context remembers what you did

<img src="./assets/img/states.svg" alt="States of an entity: Detached, Added, Unchanged, Modified, Deleted" class="max-h-72">

Every object has a **state** in the context. `SaveChanges` turns states into commands.

The part of the context that does it is the **change tracker**. `dbContext.Entry(recipe).State` tells you the state.

<!--
Start with a new object on the left: the context does not know it, Detached. After Add it is Added. SaveChanges sends an INSERT and the object is Unchanged.

An object from a query starts on the right, as Unchanged. When you change it, it becomes Modified. When you remove it, Deleted.

When a change does not get to the database, ask for the state. It is one of two things: Detached, or somebody has forgotten SaveChanges.
-->

---
class: large-code
---

# Where is the update?

<<< ./assets/sln/Tests/SavingTests.cs#rename {all|1|2|3}

<div v-click="4">

```sql
UPDATE "Recipes" SET "Name" = @p0
WHERE "Id" = @p1
```

**Load, change, save.** You do not need any `Update`.

</div>

<!--
Ask what is missing. Nothing.

[click] The context gives us a recipe and remembers its original values.

[click] We call the domain. It does not know anything about a database.

[click] The context compares the current values with the original ones.

[click] Only the changed column is there. The method Update exists too, but it marks all columns as changed. You need it only for an object that did not come from this context.
-->

---
class: large-code
---

# True, or false?

<<< ./assets/sln/Tests/LoadingTests.cs#same-object {all|1-2|4}

<div v-click="3" class="callout">

**True.** Two queries went to the database, but one context has only **one object for one row**.

</div>

<div v-click="4">

This is why tests read the result with **another context**. The same one would return the object from memory, even when the save has failed.

</div>

<!--
The same recipe twice. Is it the same object?

[click] Both queries are really sent, you would see them in the log.

[click] Remember, for the database the same row means the same primary key.

[click] The context looks at the key in the result, finds out that it already has such an object, and returns it.

[click] The answer to a question from lecture 4: why there are two contexts in a test.
-->

---

# A context lives only for one operation

| | |
|---|---|
| **The lifetime** | one operation: load, change, save, and `Dispose` |
| **Too long** | it remembers everything, gets slower, and shows old data |
| **At the same time** | never two operations in one context |

```text
InvalidOperationException: A second operation was started on this context instance
before a previous operation completed.
```

**The usual reason:** one context used from two places at once, for example two screens or `Task.Run`. With a database on a server also a forgotten `await`.

<!--
Creating a context is cheap, so do not save it for later.

The message in the middle is one of the most common ones in the last phase, when the user interface is added. The first query still runs and the second one has already started. In books you read that somebody forgot await. SQLite does its work before the method returns, so there look for a context that is used from two threads.

That is why it is registered as scoped. In MAUI you create the scope for each operation yourself, we get to it with the user interface.
-->

---
class: large-code
---

# The strangest error of today

A recipe from the database, a new entry. `ValueGeneratedNever()` is **not** in the configuration.

<<< ./assets/sln/Tests/LoadingTests.cs#new-entry {all|6}

<div v-click="2">

```text
DbUpdateConcurrencyException: The database operation was expected to affect
1 row(s), but actually affected 0 row(s); data may have been modified or deleted...
```

</div>

<div v-click="3" class="callout">

The entry already **has an id**, so EF thinks it is in the database, and sends `UPDATE` instead of `INSERT`. The solution is `ValueGeneratedNever()`.

</div>

<!--
Load a recipe, add sugar, save. Everything looks right.

[click] The domain creates an entry with a new Guid.

[click] The message talks about concurrency, as if somebody else had changed the data. Nobody else is here, and people look for hours.

[click] By default, EF expects that it creates the ids itself. An object with an id must be an old one. So it updates a row that does not exist. One line in the configuration says: ids come from us. It is the line from the chapter about tables, and CookBook has it for every entity.
-->

---
layout: section
---

# Migrations

---

# The model changes, the data have to stay

Version 1 is used by a hundred people. Version 2 adds a description to an ingredient. **What about their database?**

| | `EnsureCreated()` | `Migrate()` |
|---|---|---|
| no database yet | creates it | creates it |
| an older database | **does nothing** | changes it and keeps the data |
| use it for | experiments, tests before the first migration | **the application**, and then also its tests |

**Migration** = a step from one version of the database to the next one, written in C# and saved in Git.

<!--
When you develop alone, you delete the database and create it again. Your users can not do that.

The dangerous cell is in the middle: EnsureCreated sees some database, does nothing and says nothing. Then the first query fails.

In lecture 4 the tests used EnsureCreated, because there were no migrations. In exercise 4 we replace it with Migrate, so every test checks the migrations too.

Do not combine them. A database created by EnsureCreated has no history and Migrate fails on it.
-->

---
clicks: 7
---

# A new property

<script setup>
import migration from './assets/terminal/migration.cast?raw'
</script>

<Terminal :cast="migration" />

<!--
A program that prints ingredients, and a database with two of them.

[click] It works: lemon and water.

[click] We add a property to the class, the green line.

[click] And it fails. The class has a description, the table does not. "No such column" means: you have changed the model and the database does not know about it.

[click] This command compares the model with the last migration and writes the difference. AddDescription is a name we have chosen.

[click] What it has created: add a column, it may be empty. Always read it. It is code as any other and it goes to a review.

[click] This applies it to the database.

[click] Both ingredients are still there, and they have a description.
-->

---
class: large-code
---

# What is in a migration

```csharp {all|1-4|6-9}
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<string>(name: "Description", table: "Ingredients", ...);
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropColumn(name: "Description", table: "Ingredients");
}
```

- `...ModelSnapshot.cs`: how the model looks **after the last migration**. The next one is compared with it.
- The table `__EFMigrationsHistory` in the database: which migrations have **already been applied**.

<!--
The same migration, now both methods.

[click] Up: to the newer version.

[click] Down: back. Descriptions are lost, a migration can not save what has no place.

Look out for DropColumn and DropTable in Up. When you rename a property, EF sometimes thinks that you have deleted one column and added another one. Then change it to RenameColumn by hand.
-->

---
class: dense
---

# Commands you need

```sh
dotnet tool restore                              # installs dotnet ef by dotnet-tools.json
dotnet ef migrations add AddDescription --project src/CookBook.Infrastructure
dotnet ef database update --project src/CookBook.Infrastructure
dotnet ef migrations remove --project src/CookBook.Infrastructure      # the last one, not applied yet
```

`dotnet ef` needs the package `Microsoft.EntityFrameworkCore.Design` in `Infrastructure`, and it has to create your context. In a solution without a web application, help it:

```csharp
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CookBookDbContext>
{
    public CookBookDbContext CreateDbContext(string[] args)
        => new(new DbContextOptionsBuilder<CookBookDbContext>()
            .UseSqlite("Data Source=cookbook.db").Options);
}
```

**First change the model, then create the migration.** The application calls `Database.Migrate()` when it starts.

<!--
You do not have to remember them, you will find them here and in exercise 4.

The first line needs a file with the version of the tool in the repository, so the whole team has the same one. Create it once: dotnet new tool-manifest, dotnet tool install dotnet-ef. Older versions of the SDK put the file into the folder .config, it works in both places.

The factory is used only by the tool, never by the application. A MAUI project can not be started by it, so you will need the factory in the project.
-->

---

# Migrations in a team

1. **One change of the model, one migration, one commit.** Never edit the database by hand.
2. **Do not change** a migration that somebody else already has. Add a new one.
3. **Two people created a migration at the same time?** Git shows a conflict in the snapshot:
   - take the version from `main`, delete **your** migration and create it again,
   - delete also your **local database**, if your migration was already applied to it.
4. The database file **does not belong to Git**, migrations do.

A test tells you that somebody has forgotten a migration:

```csharp
Assert.False(dbContext.Database.HasPendingModelChanges());
```

<!--
Five people and one database model, this is where teams lose the most time.

Third point in detail: do not merge the snapshot by hand. Take theirs, remove your migration files and run migrations add again. It takes a minute.

Agree that one person at a time changes the model, or at least say it to the others.

The test takes one line and it is in exercise 4.
-->

---
layout: section
---

# Repositories

---
class: large-code
---

# The application says what it needs

```csharp {all|1-2|4-7}
// Application: what we need
public interface IRecipeRepository : IRepository<Recipe> { ... }

// Infrastructure: how it is done
public class EfRecipeRepository(CookBookDbContext dbContext)
    : EfRepository<Recipe>(dbContext), IRecipeRepository
{ ... }
```

**Repository** = a collection of aggregates. Get one by its id, add one, delete one.

- **One for each aggregate**, not for each table. There is no repository for `RecipeIngredient`.
- It has no `Update` and no `Save`.

<!--
Lecture 3, dependency inversion: the interface belongs to the one who needs it.

[click] The interface is in the application layer.

[click] The implementation knows Entity Framework and how the recipe is saved.

A repository should look like a list in memory. When you change an object from a list, you do not call Update either.
-->

---
class: large-code
---

# Nobody can forget Include any more

<<< ../_snippets/L03/ef-recipe-repository.cs {all|1|3-4|5}

<CodeSource name="L03/ef-recipe-repository.cs" />

<div class="callout">
<v-switch at="1">
<template #0>The repository of recipes. An aggregate is always loaded <b>as a whole</b>.</template>
<template #1>A general method would load only the recipe. This one returns <code>null</code> when there is no such recipe.</template>
<template #2>Everything that belongs to the recipe.</template>
<template #3><code>OrDefault</code>: a missing recipe is an ordinary situation, not an exception.</template>
</v-switch>
</div>

<!--
You saw this code in lecture 3, now you know all of it.

[click] The service decides what a missing recipe means, usually a Result with a failure.

[click] The rules of the recipe need both lists. This is the main reason for a repository: one place that knows how to load the aggregate.

[click] And one query is sent.
-->

---
class: large-code
---

# More repositories, one SaveChanges

```csharp {all|1|3-4|6}
public class RecipeService(..., ICookBookDbContext dbContext)

ingredientRepository.Add(sugar);
recipe.AddIngredient(sugar.Id, amount, MeasurementUnit.G);

await dbContext.SaveChangesAsync(cancellationToken);
```

- `ICookBookDbContext` is an interface in `Application`, our context implements it.
- All repositories in one operation share **one context**.
- The context collects the changes, and `SaveChangesAsync` saves them **all, or none**.

This pattern is called **Unit of Work**, and `DbContext` already is one. Do not write your own around it.

<!--
Why does a repository not have a Save? Here is the reason. The code is shortened, the last lines are inside a method of the service.

[click] The service gets the context through an interface. Be honest about the price: the interface contains DbSet, so the application layer knows a bit of Entity Framework. We said it in lecture 3, it is a practical compromise and you may use it in the project.

[click] Two aggregates change, each has its own repository.

[click] One transaction. If every repository saved by itself, there could be sugar in the database and no sugar in the recipe.

In CookBook it is always the last thing the service does.
-->

---
layout: section
---

# Common Errors

---

# No message, only a wrong result

| What you see | Look for |
|---|---|
| an empty list, `null` instead of an object | a missing `Include` |
| the change is not in the database | a missing `SaveChangesAsync`, or a `Detached` object |
| old data on the screen | a context that lives too long |
| something else has disappeared | `Cascade` where you do not want it |
| it is slow | many commands in the log instead of one |

<div class="callout">

**Three steps:** read the **inner exception** → look at the **SQL** → open the **database** and look at the rows.

</div>

<!--
An error with a message is the better case: read it, and look into the tables in the part for self-study. These are worse, nothing tells you that something is wrong.

The three steps solve nearly everything. Was the command sent? Was it the right one? What is in the table? Only then ask a colleague or an AI, and give them the SQL, not just the code.

The last row, many commands instead of one, is a topic for next week.
-->

---

# Phase 2 of your project

From this lecture you need:

- a configuration for every entity, **no attributes in the domain**
- M:N in its own table with its own data
- `OnDelete` written for every relationship
- a unique index for the inventory number and the user name
- migrations in Git, the application applies them when it starts
- interfaces of repositories in `Application`, implementations in `Infrastructure`
- the ER diagram generated from the code in `docs`, the code is in the part for self-study

**Submission: Sunday 11 April.** Services, filtering and sorting come next week.

<!--
Phase 1 is due this Sunday, 14 March. So today only take a picture of this slide and return to it on Monday.

The unique index: HasIndex and IsUnique, we write it in the exercise too. Check it in the service too, because the user needs a nice message, not an exception from the database.
-->

---

# What to remember

- The **domain does not know** the database. The configuration explains it to EF.
- **M:N with data** = its own entity, two foreign keys.
- `Cascade` inside an aggregate, `Restrict` between aggregates.
- Without `Include` the list is **empty and nobody tells you**.
- **Load, change, `SaveChangesAsync`.** One context for one operation.
- First the model, then the migration.

> You do not have to write SQL. You have to read it.

**Now:** exercise 4, we save the domain from exercise 3.

<!--
If they remember only one thing, it should be the quotation: turn on the SQL and read it.

In the exercise we do all of this on the domain from the last time, and we do not change a line in it.
-->

---
layout: section
---

# For Self-Study

---

# Check your understanding

1. What would you lose if the recipes were in one JSON file?
2. What does a foreign key protect you from?
3. Where does the amount of an ingredient belong, and where would "returned on" belong in the project?
4. What happens to the entries when you delete a recipe? And when you delete an ingredient?
5. When is the `INSERT` sent?
6. Why is there no `Update` in the repository?
7. The list of ingredients is empty, although they are in the database. What do you check?
8. What is the difference between `EnsureCreated` and `Migrate`?
9. Two colleagues have created a migration at the same time. What do you do?
10. Why does a test read the result with another context?

---
class: dense
---

# What the message really means

| You see | Look for |
|---|---|
| `no suitable constructor was found` | a value object without a conversion, or a different name of a parameter |
| `no such table`, `no such column` | a migration that is missing or not applied; another database file than you think |
| `FOREIGN KEY constraint failed` | an id that does not exist, or deleting something that is used |
| `UNIQUE constraint failed` | two rows with the same value; the initial data were added twice |

<!--
Open it when you see one of these messages, you will.

The second one has a hidden trap: SQLite creates an empty file when it can not find yours. So the program works with another database than the one you are looking at. Print the whole path.
-->

---
class: dense
---

# And these come from the context

| You see | Look for |
|---|---|
| `expected to affect 1 row(s), but actually affected 0` | missing `ValueGeneratedNever()` |
| `cannot be tracked because another instance...` | two objects with the same id in one context, usually after `Update` |
| `a second operation was started` | one context used from two threads or screens; a missing `await` |
| `has been severed` | deleting something with loaded entries and `Restrict` |
| `could not be translated` | a method that SQL does not know, see lecture 6; or a `DateTimeOffset` in SQLite |

<!--
You have seen two of them in the lecture, the last one is a topic of lecture 6.

The second one: an object from another context is passed to Update, while this context already has its own object for the same row. Load, change, save, and it can not happen.
-->

---

# Cycles and more ways to delete

<img src="./assets/img/cascade.svg" alt="Deleting a category reaches the same entry in two ways" class="max-h-52">

- Deleting a category reaches the entry **in two ways**. SQL Server refuses to create such tables, SQLite allows it.
- **A cycle:** a recipe requires its best review and a review requires its recipe. Which one do you save first?

**Solution:** `Cascade` only inside one aggregate, `Restrict` everywhere else. No cycles: go in **one direction**.

<!--
Category is not in our example, imagine that ingredients and recipes belong to it.

Two arrows come to the same row. Some databases do not want to decide and give you an error about multiple cascade paths.

The second point is a real cycle. Neither of them can be saved first, because each needs the key of the other one. If you have it in the project, ask which direction you really need.

With one direction, just like in our diagrams, you never meet either of them.
-->

---
class: large-code
---

# How many UPDATEs?

The name in the database is `Lemonade`.

<<< ./assets/sln/Tests/SavingTests.cs#three-changes {all|2-4}

<div v-click="2" class="callout">

**None.** The context compares the value at the beginning with the value at the end, and they are the same.

</div>

<!--
Guess first: three, one, zero?

[click] Look at the last name.

[click] Zero. It does not record the steps, it compares the values when saving.
-->

---

# Seed: data for the beginning

<<< ./assets/sln/Infrastructure/DbSeeder.cs#seed {all|3-4|6-9|11-12}

<div class="callout">
<v-switch at="1">
<template #0>For a demonstration, for development, and for the person who marks your project.</template>
<template #1>Only into an empty database. Without this check the second start fails: names of ingredients are unique.</template>
<template #2>Through the domain, so the data follow its rules. Relationships need the ids: first create the ingredients.</template>
<template #3>One <code>SaveChanges</code> for everything.</template>
</v-switch>
</div>

<!--
An empty application is hard to show and hard to test. Entry and CreateRecipe are small helper methods.

[click] Ask whether there is something already.

[click] Do not write rows, create objects. When a rule changes, the seed fails and you know about it. The entry needs the id of the lemon, and it has it, because ids are created in the domain.

[click] EF finds out the order.

There is also the method HasData, which writes the data to a migration. It can not use private constructors and it needs fixed ids, so we do not use it. And do not use the seed as data for tests, you know why from the last lecture.
-->

---
class: dense
---

# The diagram from the code

<div class="grid grid-cols-[6fr_5fr] gap-6">
<div>

```text
erDiagram
    Ingredients {
        TEXT Id PK
        TEXT Name
    }
    Recipes {
        TEXT Id PK
        REAL Duration
        TEXT Name
    }
    RecipeIngredient { ... }
    Ingredients ||--o{ RecipeIngredient : "Restrict"
    Recipes ||--o{ RecipeIngredient : "Cascade"
```

</div>
<div>

```mermaid {scale: 0.62}
erDiagram
    Recipes {
        TEXT Id PK
        REAL Duration
        TEXT Name
    }
    Ingredients {
        TEXT Id PK
        TEXT Name
    }
    RecipeIngredient {
        TEXT Id PK
        TEXT Amount
        TEXT IngredientId FK
        TEXT RecipeId FK
        TEXT Unit
    }
    Recipes ||--o{ RecipeIngredient : "Cascade"
    Ingredients ||--o{ RecipeIngredient : "Restrict"
```

</div>
</div>

EF knows the whole model, so [twenty lines of code](https://github.com/nesfit/ICS/blob/master/Lectures/Lecture_05/assets/sln/Infrastructure/ErDiagram.cs) can print it as a **Mermaid** diagram. Save it to `docs`, GitHub and the wiki in Azure DevOps draw it.

<!--
Phase 2 wants an ER diagram generated from the code, not drawn by hand. A drawn one is out of date the next day.

On the left is the output of the method, on the right the same text drawn. The sign with three lines means many, the one with two lines means exactly one.

The link leads to the code, you may use it in the project. For Visual Studio there is also an extension, EF Core Power Tools. It is also useful for checking yourself: is Cascade only where you want it?
-->

---
class: large-code
---

# Registration

```csharp {all|1-2|4-5}
services.AddDbContext<CookBookDbContext>(options =>
    options.UseSqlite($"Data Source={databaseFilePath}"));

services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
services.AddScoped<IRecipeRepository, EfRecipeRepository>();
```

<CodeSource name="L05/registration" />

<div class="callout">
<v-switch at="1">
<template #0>The method <code>AddInfraServices</code> in the project <code>Infrastructure</code>, the application calls it when it starts.</template>
<template #1>The context is <b>scoped</b>: one for one operation.</template>
<template #2>Repositories too, and they get the same context. The first line works for every aggregate.</template>
</v-switch>
</div>

The path to the file comes from the settings. **Passwords to a database never belong to Git.**

<!--
Now put it together, with the container from the last lecture. The code is shortened.

[click] AddDbContext registers it as scoped, you do not have to say it.

[click] Open generic: whoever asks for a repository of ingredients gets EfRepository of ingredients.

SQLite has no password. Any other database does, and it belongs to user secrets or to a variable in the environment.
-->

---
class: dense
---

# Transactions and ACID

A **transaction** is a group of commands that belong together. A database promises for it:

| | | For example |
|---|---|---|
| **A**tomicity | all, or nothing | a recipe is never saved without its entries |
| **C**onsistency | constraints hold before and after | no entry points to a deleted ingredient |
| **I**solation | others do not see it half done | a list of recipes does not contain an unfinished one |
| **D**urability | what is confirmed, survives | also when the power goes off |

`SaveChangesAsync` is one transaction. When you need more of them together:

```csharp
await using var transaction = await dbContext.Database.BeginTransactionAsync();
// more SaveChangesAsync, raw SQL...
await transaction.CommitAsync();
```

---

# One implementation for all

<<< ../_snippets/L05/ef-repository.cs {all|1-2|4|6-7|9-11}

<CodeSource name="L05/ef-repository.cs" />

<div class="callout">
<v-switch at="1">
<template #0>From CookBook. Is it worth it, when <code>DbSet</code> can do all of this?</template>
<template #1>A generic class only for aggregate roots, the compiler does not allow anything else.</template>
<template #2>The table for this type.</template>
<template #3><code>virtual</code>, because some aggregates have to load more.</template>
<template #4>One line each. Nothing is saved yet.</template>
</v-switch>
</div>

<!--
Four lines of code, so why do we have it?

[click] Because of this constraint nobody can ask for an entry without its recipe.

[click] Set returns the same DbSet as the property in the context.

[click] The recipe overrides this method, because it loads its ingredients too.

[click] The application does not see anything else. The interface says what it may do with the data.
-->

---
class: large-code
---

# The database already exists

We go from classes to tables: **Code First**. The other way is **Database First**:

```sh
dotnet ef dbcontext scaffold "Data Source=old.db" Microsoft.EntityFrameworkCore.Sqlite
```

- It generates classes and a context from an existing database.
- It is useful for old systems that you can not change.
- The classes have no rules. **Do not use them as your domain**, map them to it.

In the project use Code First.

---
class: dense
---

# Fluent API: what else it can do

| Method | What it does |
|---|---|
| `HasKey(x => new { x.RecipeId, x.Id })` | primary key of more columns |
| `HasIndex(x => x.Name).IsUnique()` | no two rows with the same value |
| `HasMaxLength(100)` | length of a text, but SQLite does not check it |
| `Ignore(x => x.AverageMark)` | do not save it |
| `HasQueryFilter(x => !x.IsDeleted)` | a condition added to every query |

All of them: [Creating and configuring a model](https://learn.microsoft.com/ef/core/modeling/).

---

# Lazy loading

EF can load a list when somebody asks for it for the first time. It needs a package, `virtual` properties and classes that can be inherited from.

```csharp
foreach (var recipe in recipes)                         // 1 query
    Console.WriteLine(recipe.Ingredients.Count);        // and one more for every recipe
```

- A hundred recipes mean **101 queries**. The problem is called **N + 1**.
- You can not see from the code where a query is sent.
- It forces the domain to change because of the database.

**We do not use it.** `Include` says clearly what is loaded.

---
class: large-code
---

# Your own SQL

When the query can not be written in C#, or when it is too slow:

```csharp
var name = "Lemonade";
var recipes = await dbContext.Recipes
    .FromSql($"SELECT * FROM Recipes WHERE Name = {name}")
    .ToListAsync();
```

It looks like putting text together, but `FromSql` makes a **parameter** from the value, so it is safe.

<div class="callout warning">

`FromSqlRaw` with a text you have put together yourself is open to **SQL injection**.

</div>

In the project you do not need it.

---
class: dense
---

# Two people change the same row

1. Anna and Ben open the same recipe.
2. Anna saves a new name. Then Ben saves his own.
3. Anna's change is gone, and nobody knows about it.

**Optimistic concurrency:** the row has a version, and it is changed only when nobody has changed it in the meantime.

```csharp
builder.Property(recipe => recipe.Version).IsConcurrencyToken();
```

```sql
UPDATE "Recipes" SET "Name" = @p0, "Version" = @p1 WHERE "Id" = @p2 AND "Version" = @p3
```

No row was changed? EF throws `DbUpdateConcurrencyException`, and the application asks the user. SQLite does not change the version by itself, you have to do it. In the project it is **optional**.

---
class: dense
---

# References and further reading

- Microsoft, [Entity Framework Core](https://learn.microsoft.com/ef/core/), especially [Relationships](https://learn.microsoft.com/ef/core/modeling/relationships), [Cascade delete](https://learn.microsoft.com/ef/core/saving/cascade-delete) and [Value conversions](https://learn.microsoft.com/ef/core/modeling/value-conversions).
- Microsoft, [Migrations in team environments](https://learn.microsoft.com/ef/core/managing-schemas/migrations/teams).
- Microsoft, [SQLite provider limitations](https://learn.microsoft.com/ef/core/providers/sqlite/limitations).
- SQLite, [Quirks, Caveats and Gotchas](https://www.sqlite.org/quirks.html).
- [DB Browser for SQLite](https://sqlitebrowser.org).
- Martin Fowler, [Repository](https://martinfowler.com/eaaCatalog/repository.html) and [Unit of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html).
- Jon P Smith, *Entity Framework Core in Action*, 2nd edition, 2021.

This lecture is based on the previous version by Jan Pluskal, with slides prepared by Michal Mrnuštík and Michal Orlíček.
