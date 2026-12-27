---
theme: ../_theme
title: LINQ and the Application Layer
footer: ICS – Lecture 6 – LINQ and the Application Layer
layout: cover
---

# LINQ and the Application Layer

## How to ask for data, and where to put the answer

Jan Pluskal

<!--
100 minutes, then exercise 5. Break after the part about when a query runs.

When time runs out, skip GroupBy, SelectMany and the two slides about version 3. Do not skip IEnumerable and IQueryable, the projection and the service: phase 2 of the project stands on them.
-->

---

# Lecture Outline

1. What a screen needs
2. LINQ over a list
3. When does a query run?
4. From LINQ to SQL
5. A query for a screen
6. A service: the way from the screen to the domain and back
7. Tests of a service
8. Commands and queries, phase 2 of the project

<!--
Last week we saved the domain to a database. Today we get from it what the user wants to see, and we write the layer between the domain and the screen.

Points 2 and 3 have nothing to do with a database. LINQ works over any list, so we learn it there first.
-->

---
layout: section
---

# What a Screen Needs

---

# A list of recipes

<img src="./assets/img/screen.svg" alt="A screen with a text field, the longest duration, a table with three columns and pages" class="max-h-74">

Search, filter, sorting, pages. **Your project has at least one such screen too**: the list of items to rent.

<!--
Almost every application has this screen. Ask what we need from the database for one row: a name, a duration and one number.

We do not need the amount of the lemon, its unit, or the reviews. Keep it in mind, we come back to it.
-->

---
class: large-code
---

# What we have after the last lecture

```csharp
Task<Recipe?> GetByIdAsync(Guid id);
void Add(Recipe recipe);
void Delete(Recipe recipe);
```

A repository returns **one whole recipe**, so that the domain can change it.

<div v-click="1" class="callout warning">

A list of 10 000 recipes by loading every one of them? Slow, and we would throw most of the data away.

</div>

<div v-click="2">

We need **to ask a question** and get only the answer. In C# there is a language for questions: **LINQ**.

</div>

<!--
This is the repository from exercise 4. It is made for changes: load, change, save.

[click] For the list we would load every recipe with all of its entries, and use three values from each.

[click] LINQ means Language Integrated Query. You already know SQL is a language for questions, and LINQ is one directly in C#.
-->

---
layout: section
---

# LINQ over a List

---
class: large-code
---

# Data for our examples

<<< ./assets/samples/Tests/Meal.cs#meal

<<< ./assets/samples/Tests/Meal.cs#data {all|3|4}

A plain list in memory. No database, no domain with rules, so that nothing is in the way.

<!--
We use these five meals in the whole first half. Leave the slide for a moment, students will return to it.

[click] For example lemonade: a drink, five minutes, two ingredients.

[click] Lemon cake is a dessert, and it has three.
-->

---

# The names of quick meals, sorted

<<< ./assets/samples/Tests/OperatorTests.cs#by-hand {all|1-6|8|10-12}

<div class="callout">
<v-switch at="1">
<template #0>What does this code do? How long did it take you to find out?</template>
<template #1><b>Filter:</b> only those up to 30 minutes.</template>
<template #2><b>Sort</b> by the duration.</template>
<template #3><b>Take one value</b> from each of them: the name.</template>
</v-switch>
</div>

<!--
Let them read it. The code is correct, but it says how to do it, and you have to find out yourself what it does.

[click] A new list, a loop, a condition, adding. Four things for one idea.

[click] Sorting needs a method that compares two meals. Is it a before b, or the other way round?

[click] And one more list and one more loop.
-->

---
class: large-code
---

# The same with LINQ

<<< ./assets/samples/Tests/OperatorTests.cs#by-linq {all|2|3|4|5}

<div class="callout">
<v-switch at="1">
<template #0>It says <b>what</b> we want, not how to do it. Each line gets the result of the previous one.</template>
<template #1><b>Where:</b> which ones to keep. The lambda returns <code>true</code> or <code>false</code>.</template>
<template #2><b>OrderBy:</b> by what to sort.</template>
<template #3><b>Select:</b> what to make from each of them.</template>
<template #4><b>ToList:</b> put the result into a new list.</template>
</v-switch>
</div>

The result: `Hot water`, `Lemonade`, `Pancakes`

<!--
You have seen it in lecture 1 and in lecture 2 with lambdas. Now we take it apart. Lambda is a small method without a name: on the left of the arrow is the parameter, on the right the result.

[click] The lambda is called for every meal. Five meals go in, three come out.

[click] The lambda returns the value to compare, LINQ does the comparing.

[click] Meals go in, texts come out.

[click] Why we need this one is the topic of the next part.
-->

---

# How it works together

```mermaid {scale: 0.78}
flowchart LR
    A["Lemonade 5<br>Lemon cake 60<br>Pancakes 20<br>Bread 180<br>Hot water 3"]
    B["Lemonade 5<br>Pancakes 20<br>Hot water 3"]
    C["Hot water 3<br>Lemonade 5<br>Pancakes 20"]
    D["'Hot water'<br>'Lemonade'<br>'Pancakes'"]
    A -->|Where| B -->|OrderBy| C -->|Select| D
```

- Every operator takes a **sequence** (`IEnumerable<T>`) and returns a new one.
- **The original list does not change.**
- They are extension methods from `System.Linq`, so they work for a list, an array, a dictionary...

<!--
The same query as a picture. Go from the left and always say what goes in and what comes out.

A sequence is anything you can go through by foreach. We know extension methods from lecture 2: the method looks as if it belonged to the list, but it is written elsewhere.
-->

---
class: large-code
---

# Where: which ones to keep

<<< ./assets/samples/Tests/OperatorTests.cs#where {all|1|2}

<div class="callout">
<v-switch at="1">
<template #0>The lambda is a <b>condition</b>. You can write anything that belongs to <code>if</code>.</template>
<template #1>Lemonade and hot water.</template>
<template #2>Only pancakes. Lemon cake takes an hour.</template>
</v-switch>
</div>

Nothing found? You get an **empty sequence**, never `null`.

<!--
In SQL it is WHERE, the same word.

[click] Two meals have the type Drink.

[click] More conditions: write and between them, or add another Where after the first one. The result is the same.
-->

---

# Select: what to make from it

<<< ./assets/samples/Tests/OperatorTests.cs#select {all|1|2|3}

<div class="callout">
<v-switch at="1">
<template #0>One goes in, one comes out. The <b>number of items does not change</b>, their type does.</template>
<template #1>A meal goes in, a <code>string</code> comes out.</template>
<template #2>A text put together from more values.</template>
<template #3>A new object with only two values. The type has no name, it is an <b>anonymous type</b>.</template>
</v-switch>
</div>

This is called a **projection**. We will use it for the table on the screen.

<!--
Do not mix them up: Where decides how many, Select decides what.

[click] Five names.

[click] Lemonade, five minutes in brackets.

[click] The compiler makes a class with these two properties. It is good inside of one method. When you return the result from a method, make a record.
-->

---
class: large-code
---

# OrderBy: sorting

<<< ./assets/samples/Tests/OperatorTests.cs#order-by {all|2|3}

<div class="callout">
<v-switch at="1">
<template #0>Lemon cake, Pancakes, Lemonade, Hot water, Bread</template>
<template #1>First by the type: Dessert, Drink, Pastry.</template>
<template #2>And <b>inside of one type</b> from the longest. <code>ThenBy</code> decides only when the first value is the same.</template>
</v-switch>
</div>

<!--
Read the result and check it with the list: desserts first, then drinks, then pastry.

[click] Texts are sorted by the alphabet.

[click] Descending means from the largest. Both OrderBy and ThenBy have this version.
-->

---
class: large-code
---

# What does it print?

<script setup>
import program from './assets/online/order-by-twice.cs?raw'
</script>

<RunOnline v-click="2" :code="program" />

<<< ./assets/samples/Tests/OperatorTests.cs#order-by-twice {all|2-3}

<div v-click="2" class="callout warning">

**Hot water.** The second `OrderBy` sorts everything again, by the duration only. For the second criterion use **`ThenBy`**: it would print `Pancakes`.

</div>

<!--
Vote: lemon cake, pancakes, or hot water.

[click] Look at these two lines. What does the second one do with the work of the first one?

[click] It is a common error in projects, and with a small list nobody notices.
-->

---
class: large-code
---

# One item

<<< ./assets/samples/Tests/OperatorTests.cs#one-item {all|1|2|3}

| | nothing found | more than one found |
|---|---|---|
| `First` | exception | the first one |
| `FirstOrDefault` | `null` | the first one |
| `Single` | exception | **exception** |
| `SingleOrDefault` | `null` | **exception** |

<!--
Four methods for one item. The difference is what happens when the data are not as you expect.

[click] The quickest one: sort and take the first. For First, sorting makes sense, otherwise you do not know which one you get.

[click] There is no soup, so soup is null. The compiler knows it and warns you.

[click] Single says: there is exactly one, and if not, it is an error. Use it for an id or a unique name. For numbers, default is zero, not null.
-->

---
class: large-code
---

# Yes or no, and numbers

<<< ./assets/samples/Tests/OperatorTests.cs#any {all|1|2|3}

<<< ./assets/samples/Tests/OperatorTests.cs#numbers

`Any` stops at the first match. Do not write `Count(...) > 0`, it goes through everything.

<!--
Here a sequence goes in and one value comes out. The second group is easy: two, two hundred sixty-eight, fifty-three point six, one hundred eighty.

[click] Is there at least one soup? No.

[click] Are all of them under an hour? No, the cake and the bread are not.

[click] A question about a list inside of a list: is there a meal with lemon in it? In the project: has the item any rental in this period?
-->

---
class: large-code
---

# Max of an empty list

```csharp
var empty = new List<Meal>();

empty.Sum(meal => meal.Minutes);        // 0
empty.Count();                          // 0
empty.Max(meal => meal.Minutes);        // ?
```

<div v-click="1" class="callout warning">

**An exception.** An empty list has no longest meal, and zero would be a lie. The same goes for `Min` and `Average`.

</div>

<div v-click="2">

When it can be empty, ask for a value that can be `null`:

<<< ./assets/samples/Tests/OperatorTests.cs#empty-max

</div>

<!--
Vote: zero, null, or an exception?

[click] InvalidOperationException: sequence contains no elements. In the project: the average rating of an item that nobody has rated yet.

[click] int with a question mark can be null, so Max has something to return. Then the screen can show a dash.
-->

---
class: large-code
---

# GroupBy: statistics

<<< ./assets/samples/Tests/OperatorTests.cs#group-by {all|2|5|6-7}

<div class="callout">
<v-switch at="1">
<template #0>How many meals of each type do we have, and how long does the longest one take?</template>
<template #1>Five meals become <b>three groups</b>: Drink, Dessert, Pastry.</template>
<template #2><code>Key</code> is the value we have grouped by.</template>
<template #3>A group is a sequence too, so all operators work on it.</template>
</v-switch>
</div>

<!--
It comes to use for reports: the number of rentals for each month, the most active users.

[click] Think of piles on a table, one for each type.

[click] The name of the pile.

[click] Count what is in the pile, find the longest in it. The result has three rows: Drink 2 and 5, Dessert 2 and 60, Pastry 1 and 180.
-->

---
class: large-code
---

# SelectMany: a list of lists

<<< ./assets/samples/Tests/OperatorTests.cs#select-many {all|1|2|3}

<div class="callout">
<v-switch at="1">
<template #0>What do we have to buy to cook everything?</template>
<template #1>One list for each meal. That is not what we want.</template>
<template #2><b>SelectMany</b> puts them together into one list. There are repetitions in it.</template>
<template #3><b>Distinct</b> removes repetitions, <b>Order</b> sorts the values themselves.</template>
</v-switch>
</div>

<!--
You will not need it every day, but when you do, nothing else helps.

[click] Select always gives one result for one meal, so here five lists.

[click] Ten items, water is there five times.

[click] Three items for the shopping list.
-->

---
class: dense
---

# The most common operators

<div class="grid grid-cols-2 gap-6">
<div>

| What I want | Operator | In SQL |
|---|---|---|
| only some | `Where` | `WHERE` |
| to transform | `Select` | `SELECT ...` |
| to sort | `OrderBy` `ThenBy` | `ORDER BY` |
| a part | `Skip` `Take` | `OFFSET` `LIMIT` |
| groups | `GroupBy` | `GROUP BY` |

</div>
<div>

| What I want | Operator | In SQL |
|---|---|---|
| one | `First` `Single` | `LIMIT` |
| yes or no | `Any` `All` | `EXISTS` |
| is it there | `Contains` | `IN` |
| a number | `Count` `Sum` `Max` | `COUNT` `SUM` |
| unique | `Distinct` | `DISTINCT` |

</div>
</div>

Joining, sets and dictionaries are in the part for self-study.

<!--
Do not read it. It is a table to come back to when they write the project.

Point at the third column. It is not a coincidence, and the second half of the lecture is about it.
-->

---
layout: section
---

# When Does a Query Run?

---
class: large-code
---

# What does it print?

<script setup>
import program from './assets/online/deferred.cs?raw'
</script>

<RunOnline v-click="4" :code="program" />

<<< ./assets/samples/Tests/ExecutionTests.cs#deferred {all|2|4|6}

<div v-click="4" class="callout">

**3.** `Where` has not searched for anything. It only **remembers what to do**, and it is done at the moment when somebody wants the result.

</div>

<!--
Vote: two or three?

[click] Here we write the query. Five and twenty are quick, so two?

[click] Then we add one more number to the original list.

[click] And only here we ask how many there are.

[click] Three. A query is a recipe, not a meal: writing it down cooks nothing. This is called deferred execution.
-->

---
class: large-code
---

# ToList: do it now

<<< ./assets/samples/Tests/ExecutionTests.cs#to-list {all|2|6}

<div v-click="2" class="callout">

**2.** `ToList` has gone through the data and saved the result into a **new list**. What happens to the original later does not matter.

</div>

| Writes the query down | Runs it |
|---|---|
| `Where`, `Select`, `OrderBy`, `GroupBy`, `Skip`, `Take`... | `ToList`, `First`, `Any`, `Count`, `Sum`..., `foreach` |

A simple rule: **it returns a sequence → it waits. It returns a value or a list → it runs.**

<!--
The only change is ToList at the end of the second line.

[click] Now the query runs here.

[click] Two. The table below says which operators run the query. You do not have to learn it, the rule under it is enough.
-->

---
class: large-code
---

# How can a method wait? yield

<script setup>
import program from './assets/online/yield.cs?raw'
</script>

<RunOnline :code="program" />

<<< ./assets/samples/Tests/ExecutionTests.cs#yield {all|1|6|3}

<div class="callout">
<v-switch at="1">
<template #0>Our own <code>Where</code> for quick meals. It returns a sequence, and there is no list in it.</template>
<template #1>A method that returns <code>IEnumerable&lt;T&gt;</code>...</template>
<template #2>...can hand over <b>one value</b> and stop at this place.</template>
<template #3>When somebody wants the next one, it <b>continues from where it stopped</b>.</template>
</v-switch>
</div>

`Quick([5, 60, 20]).First()` tests only the number 5. Nobody has asked for the rest.

<!--
LINQ is not magic, you could write most of it yourself. This is almost what Where looks like inside.

[click] The return type is a sequence.

[click] Yield return is not return: the method does not end, it only waits.

[click] The loop goes on when foreach asks for another value. When nobody asks, it never goes on.

The last line shows why it is good: First takes one value and the rest is never tested.
-->

---
class: large-code
---

# How many meals are tested?

<<< ./assets/samples/Tests/ExecutionTests.cs#twice {all|3|4}

There are five meals, the first one is quick.

<div v-click="3" class="callout warning">

**6.** The query runs **twice**: `Any` stops after the first meal, `Count` starts again and goes through all five. Over a database it would be **two SQL queries**.

</div>

<div v-click="3">

**When you need the result more than once, save it by `ToList`.**

</div>

<!--
The lambda counts how many times it was called. Let them guess: five, six, ten?

[click] Any wants to know if there is at least one. The first meal is quick, so it ends.

[click] Count has to know about all of them. And it does not remember that somebody has already tested the first one.

[click] One plus five. Visual Studio and Rider warn you about it: possible multiple enumeration.
-->

---
layout: section
---

# From LINQ to SQL

---
class: large-code
---

# The same query over a database

<<< ./assets/samples/Tests/DatabaseTests.cs#in-database {all|1|2|3}

<div v-click="2">

```sql
SELECT "r"."Id", "r"."Duration", "r"."Name"
FROM "Recipes" AS "r"
WHERE "r"."Duration" <= @limit
```

</div>

<div class="callout">
<v-switch at="1">
<template #0>It looks the same as over a list. Who does the filtering?</template>
<template #1>We start from a table, not from a list.</template>
<template #2>EF <b>translates</b> the lambda to SQL. It is not called for any recipe.</template>
<template #3>The query is sent <b>here</b>. Always write the version with <code>Async</code>: with a database on a server the application is not blocked while it waits. SQLite is an exception, see lecture 7.</template>
</v-switch>
</div>

<!--
Limit is a RecipeDuration of thirty minutes, prepared on the line before.

[click] DbSet from the last lecture.

[click] There is WHERE in the SQL. The database has done the work and sent three rows.

[click] The same rule as before: Where only writes the query down, ToListAsync runs it. That is why EF can put the whole query together first.
-->

---
class: dense
---

# How can it read a lambda?

| | `IEnumerable<T>` | `IQueryable<T>` |
|---|---|---|
| where it comes from | a list, an array, any sequence | `DbSet<T>` |
| what `Where` gets | a method it can **call** | a **description** of the method it can read |
| who does the work | our program | the database |
| when it can not do something | you do not notice | an exception |

```csharp
Where(Func<Recipe, bool> predicate)                   // IEnumerable
Where(Expression<Func<Recipe, bool>> predicate)       // IQueryable
```

The description is called an **expression tree**: "take `Duration` of the recipe, compare it with `limit`, less or equal".

<!--
You write the same lambda in both cases. The compiler decides by the type on the left of the dot what to make of it.

For a list it makes a method. For a database it makes data: a tree with the property, the comparison and the value. EF goes through the tree and writes SQL from it.

Remember the two names: IEnumerable works in memory, IQueryable in the database.
-->

---
class: large-code
---

# Where is the work done?

<<< ./assets/samples/Tests/DatabaseTests.cs#enumerable {all|1|2}

<div v-click="3" class="callout warning">

**In memory.** The variable has the type `IEnumerable`, so its `Where` calls the lambda. The database gets a query for the **whole table**:

```sql
SELECT "r"."Id", "r"."Duration", "r"."Name" FROM "Recipes" AS "r"
```

</div>

<!--
Vote: in the database, or in memory?

[click] Notice the type of the variable. The code compiles, because IQueryable is also an IEnumerable.

[click] The same Where, the same lambda.

[click] The result is correct, all tests pass. Only it loads everything. In phase 2 you lose points for exactly this.
-->

---
clicks: 4
---

<script setup>
import where from './assets/terminal/where.cast?raw'
</script>

# One word makes the difference

<Terminal :cast="where" />

<!--
A small program with ten thousand recipes. LogTo from the last lecture prints the SQL.

[click] The variable is an IEnumerable, as on the previous slide.

[click] There is no WHERE in the SQL. We have loaded ten thousand recipes and needed five.

[click] I change one word in the program, the type of the variable.

[click] Now there is WHERE, and five recipes came. Try it at home with var: what type does it have?
-->

---
class: large-code
---

# Not every C# can become SQL

<<< ./assets/samples/Tests/DatabaseTests.cs#is-quick

<<< ./assets/samples/Tests/DatabaseTests.cs#own-method

<div v-click="1" class="callout warning">

`InvalidOperationException`: The LINQ expression ... **could not be translated**.

</div>

<div v-click="2">

- EF sees only the **name** of the method, not what is inside. The database does not have it.
- The same with a **computed property**, for example `rental.IsClosed`: it is C#, not a column.
- Write the condition directly in the lambda, from what is in the table.
- The message offers `AsEnumerable`. **Do not take it**: it loads the whole table.

</div>

<!--
The compiler has nothing against it. When do we find out?

[click] When the query runs, not when it is written down. So every query needs a test with a real database. In the project you will meet it with the state of a rental: ask if all items have the day of their return.

[click] Do not take the advice from the message without thinking. AsEnumerable means: from now on, in memory. That is the error from the previous slide.
-->

---
class: large-code
---

# Value objects in a query

`Name` of a recipe is a `RecipeName`, not a `string`. How do we look for a part of it?

```csharp
recipe.Name.Value.Contains("lemon")             // exception: could not be translated
EF.Functions.Like((string)recipe.Name, "%lemon%")
```

```sql
WHERE "r"."Name" LIKE '%lemon%'
```

- The configuration says how to save `RecipeName` **as a whole**. EF knows nothing about `Value` inside of it.
- Converting to `string` is what the database really has in the column. The domain has an operator for it:

<<< ../../src/Exercise-05-Application/CookBook.Domain/Recipes/ValueObjects/RecipeName.cs#to-string

`LIKE` looks for a pattern, `%` stands for any text.

<!--
You will meet it in the project as soon as you start with searching.

The column contains a text, the property is an object. In the configuration we have written how to go from one to the other, and EF does it only for the whole object.

Because of queries we add two things to the domain: this conversion, and the operators for comparing two durations. They are single lines and they do not know anything about a database.
-->

---

# Searching and diacritics

`LIKE` in SQLite ignores upper and lower case, but **only for letters without diacritics**.

| In the database | Search | Found |
|---|---|---|
| `Cukr` | `cukr` | yes |
| `Čaj` | `Čaj` | yes |
| `Čaj` | `čaj` | **no** |

- `Contains` is different: it does distinguish case, `lemon` does not find `Lemon`.
- Other databases have their own rules, SQL Server for example has them in the settings.

<div v-click="1" class="callout">

**In the project it is all right.** Do not load the whole table to memory because of it.

</div>

<!--
SQLite knows upper and lower case only for the letters from the English alphabet. For it, small č and capital Č are two different characters.

[click] We know about it and we do not take points for it. A correct solution would be another column with the name prepared for searching. But whoever solves it by ToList and searching in C# loses points for filtering in memory.
-->

---
layout: section
---

# A Query for a Screen

---

# First: what goes to the screen

<<< ../../src/Exercise-05-Application/steps/1/CookBook.Application/Recipes/RecipeListResponse.cs#response

One row of the table and nothing more. Such an object is called a **DTO** (Data Transfer Object), in CookBook a **response**.

<div v-click="1" class="callout">

**Why not return `Recipe`?**

- The screen would get methods that change the recipe, and nobody would save the change.
- We would have to load the entries, only to count them.
- When we change the domain, the screens break.

</div>

<!--
Look at the picture from the beginning: a name, a duration, the number of ingredients. And an id, so that we know what to open after a click.

It is a record without rules. It is only for reading.

[click] An entity must not leave the application layer. It is a requirement in phase 2, and it is also a matter of comfort: every screen has exactly what it needs.
-->

---
class: large-code
---

# Projection: load only what you show

<<< ../../src/Exercise-05-Application/steps/1/CookBook.Application/Recipes/RecipeService.cs#list {all|2|4-8|8}

<div class="callout">
<v-switch at="1">
<template #0>From the table directly to the response.</template>
<template #1>The context, but only through the <b>interface</b> <code>ICookBookDbContext</code>.</template>
<template #2><code>Select</code> says which columns we want. Entities are not created at all.</template>
<template #3>No <code>Include</code>! The database <b>counts</b> the entries, it does not send them.</template>
</v-switch>
</div>

<!--
This is the query from exercise 5.

[click] The application must not know that there is SQLite. The interface has only the tables and SaveChangesAsync. AsNoTracking on the next line says that we only read, we come back to it.

[click] A name, a duration, a number. The amounts stay where they are. Why may we write Value here? Because the last Select is finished in C#, from a loaded column. In Where or OrderBy it would be an exception.

[click] Include is needed when you want to have the list in memory. When you only ask about it inside of a query, EF finds out by itself. On the next slide is the SQL.
-->

---

# What was sent

```sql {all|1-4|2-4}
SELECT "r"."Id", CAST("r"."Name" AS TEXT), "r"."Duration", (
    SELECT COUNT(*)
    FROM "RecipeIngredient" AS "r0"
    WHERE "r"."Id" = "r0"."RecipeId")
FROM "Recipes" AS "r"
```

<div class="callout">
<v-switch at="1">
<template #0>One query for the whole list.</template>
<template #1>Exactly four values, as in the response.</template>
<template #2>A query inside of a query: for each recipe, count its entries.</template>
</v-switch>
</div>

**Compare the SQL with the screen.** Is there a column you do not show? Is there a column missing? Then the query is not right.

<!--
You do not have to be able to write it. You have to be able to read it, as last week.

[click] Id, name, duration, count.

[click] The part in brackets is our recipe.Ingredients.Count. The database is very good at this.
-->

---
class: large-code
---

# A filter that is optional

<<< ../../src/Exercise-05-Application/steps/2/CookBook.Application/Recipes/RecipeFilter.cs#filter

The user does not have to fill in everything. How many different queries do we need?

<div v-click="1" class="callout">

**One.** A query is only written down until somebody runs it, so we can **add conditions step by step**.

</div>

<!--
Two conditions that may or may not be there make four combinations. With five conditions it is thirty-two.

[click] And here deferred execution pays off. It is not only a trap, it is the main reason why LINQ works like this.
-->

---

# Conditions step by step

<<< ../../src/Exercise-05-Application/steps/2/CookBook.Application/Recipes/RecipeService.cs#filter {all|3-4|6-7|9}

<div class="callout">
<v-switch at="1">
<template #0>A query comes in, a query goes out. <b>Nothing is sent to the database here.</b></template>
<template #1>Only when the user has written something.</template>
<template #2>The second <code>Where</code> is added by <code>AND</code>.</template>
<template #3>The caller adds sorting and pages, and only then runs it.</template>
</v-switch>
</div>

<!--
Copy this shape to the project. Look at the types: IQueryable goes in, and IQueryable goes out. With IEnumerable everything would be in memory.

[click] Do not forget to assign the result. Where does not change the query, it returns a new one.

[click] When both are filled in, there is AND in the SQL.

[click] No ToList here. As soon as it is there, the rest is done in memory.
-->

---

# Sorting by what the user has clicked

<<< ../../src/Exercise-05-Application/steps/2/CookBook.Application/Recipes/RecipeService.cs#sorting {all|5-6|7-8|11}

- **`ThenBy` by the id:** recipes with the same duration must always have the same order. Otherwise one of them can be on two pages and another one on none.
- Sort in the database too. When you sort one page in memory, it is a page of a wrong list.

<!--
The user clicks the header of a column. We get an enum and a direction, and we choose the query.

[click] By the duration, up and down.

[click] Everything else is by the name. The underscore means any value, so the list is always sorted by something.

[click] And at the end always by the id. Nobody sees it, but it keeps the order stable.
-->

---
class: large-code
---

# Pages

<<< ./assets/samples/Tests/DatabaseTests.cs#paging {all|1|4-5|6|7}

<div class="callout">
<v-switch at="1">
<template #0>Nobody reads 10 000 rows. We show one page at a time.</template>
<template #1><b>First count</b> everything, so that we can write "page 2 of 7".</template>
<template #2>Without sorting, the order is not guaranteed and pages make no sense.</template>
<template #3>Skip the previous pages. The first page has the index 0.</template>
<template #4>And take one page.</template>
</v-switch>
</div>

<!--
Two queries: one for the number, one for the page. Always two, for ten recipes and for a million.

[click] After the filter, but before Skip and Take. If you count after Take, you never get more than one page.

[click] The same sorting as on the previous slide.

[click] For the page with index one and size three it skips three.

[click] In SQL you will find LIMIT and OFFSET. Paging is not required in the project, but it costs a few lines.
-->

---
class: large-code
---

# How many queries does it send?

There are three ids in `ids`.

<<< ./assets/samples/Tests/DatabaseTests.cs#n-plus-one {all|1-3}

<div v-click="2" class="callout warning">

**Three.** One for every item, and with a hundred items a hundred of them. The problem is called **N + 1**: one query for the list, and N more for its items.

</div>

<!--
We want to check that all ingredients from the request exist. Vote: one, or three?

[click] The query is inside of the loop, and AnyAsync runs it.

[click] Each query is quick, but each has to go there and back. With a database on another server, it is a few milliseconds every time. In the output with SQL you recognise it easily: the same query again and again.
-->

---
class: large-code
---

# One question for all of them

<<< ./assets/samples/Tests/DatabaseTests.cs#one-query {all|2|3-4|6}

```sql
SELECT "i"."Id" FROM "Ingredients" AS "i" WHERE "i"."Id" IN (@ids1, @ids2, @ids3)
```

<div class="callout">
<v-switch at="1">
<template #0><b>A query inside of a loop is almost always wrong.</b> Ask for everything at once.</template>
<template #1><code>Contains</code> on a list in memory becomes <code>IN</code>.</template>
<template #2>We need only the ids.</template>
<template #3>What is in the request and not in the database? This is done in memory, on a few values.</template>
</v-switch>
</div>

<!--
The same task, one query.

[click] Read it as: give me the ingredients whose id is in my list.

[click] No names, no whole entities.

[click] Except takes away what was found, and the rest is missing. Here memory is all right, there are only as many ids as in the request.
-->

---
class: large-code
---

# Only for reading: AsNoTracking

<<< ./assets/samples/Tests/DatabaseTests.cs#tracking {all|1|2}

- The first line: the context **remembers** every loaded entity, so that it can find changes when saving. The second line: it remembers nothing.
- For a list we do not change anything, so it is work for nothing.
- When you use `Select` to a response, there is **nothing to remember** and `AsNoTracking` changes nothing. In CookBook we write it anyway: it says "this is only for reading".

<!--
Last week we have seen that the context follows every entity and compares it when saving.

[click] Five recipes, and a copy of their original values.

[click] The same recipes, but the context does not know about them. Be careful: when you change such an entity and call SaveChangesAsync, nothing is saved and nobody tells you.
-->

---
layout: section
---

# A Service

---

# What is it for

<img src="./assets/img/service.svg" alt="A screen sends a request to a service, the service asks the database; responses go back" class="max-h-48">

A **service** is a class in `Application`. **One public method = one thing the user can do**: show the list, create a recipe, delete an ingredient.

It does three things: **loads** what is needed, lets **the domain decide**, and **saves**.

<!--
Last piece: who calls all these queries? Go through the picture from the left to the right and back.

The screen does not know about the database, and it does not know the entity either. Thanks to it the same service works for MAUI, for Web API and for a test.

A service has no rules about one recipe. Those are in the domain, we have written them in exercise 3.
-->

---

# Create a recipe

<<< ../../src/Exercise-05-Application/steps/4/CookBook.Application/Recipes/RecipeService.cs#create {all|1|3-6|8-10|12-13|15}

<div class="callout">
<v-switch at="1">
<template #0>What the user has filled in goes in, the id of the new recipe or an error comes out.</template>
<template #1><b>Request</b> in, <b>Result</b> out.</template>
<template #2>A rule that needs <b>other data</b>: do the ingredients exist?</template>
<template #3>A rule of <b>one recipe</b>: the domain decides, the service only passes the error on.</template>
<template #4>One <code>SaveChangesAsync</code> at the end: all, or nothing.</template>
<template #5>Only the id, not the entity.</template>
</v-switch>
</div>

<!--
Every method that changes something looks like this. We write it in the exercise.

[click] RecipeCreateRequest has a name, a duration and a list of ingredients. Result is from lecture 3.

[click] One query for all ingredients, from the previous part.

[click] For example a recipe without ingredients. Notice there is no such condition here, it is in Recipe.Create.

[click] Add only remembers it. When something fails before this line, nothing is saved.

[click] The screen opens the detail with it, and loads what it needs by itself.
-->

---
class: dense
---

# Which rule belongs where?

| Rule | Where | Why |
|---|---|---|
| a name has at least 3 characters | value object | needs only the text |
| a recipe has at least one ingredient | aggregate `Recipe` | needs only the recipe |
| the ingredient has to exist | **service** | has to ask the database |
| a used ingredient can not be deleted | **service**, and `Restrict` in the database | has to look at recipes |
| the name of an ingredient is unique | **service**, and a unique index | has to look at others |

<div v-click="1" class="callout">

**Why also in the database?** Somebody can save a change after our question. The service gives a nice message, **the database gives certainty**.

</div>

<!--
One question decides: what does the rule need to know? If the object itself is enough, it is the domain. If it needs others, it is the service.

[click] It is a matter of milliseconds, but it happens. Then the user gets a worse message, and the data stay correct.
-->

---

# Delete an ingredient

<<< ../../src/Exercise-05-Application/steps/5/CookBook.Application/Ingredients/IngredientService.cs#delete {all|3-5|7-9|11-12}

<div class="callout">
<v-switch at="1">
<template #0>From last week: the database refuses it with an exception. That is not a message for a user.</template>
<template #1>It might have been deleted by somebody else in the meantime.</template>
<template #2>"It is used in recipes: 2." The user knows what to do.</template>
<template #3>Only now we delete it.</template>
</v-switch>
</div>

<!--
Remember the vote about deleting a lemon last week. Restrict has thrown DbUpdateException.

[click] Find it. If it is not there, it is an expected situation, so a Result and not an exception.

[click] We count only the recipes, we do not load them.

[click] And save.
-->

---

# In your project: is the item free?

The item is rented **from the 5th to the 10th**, both days count. When can somebody else have it?

<div v-click="1">

<<< ./assets/samples/Tests/RentalTests.cs#overlap {all|2|3}{at:2}

</div>

| Wanted | Taken? |
|---|---|
| 1st to 4th, 11th to 12th | no |
| 1st to 5th, 10th to 12th | **yes**, one day is common |
| 6th to 8th, 1st to 12th | **yes**, inside and around |

**Two things are left for you:** when you change a rental, it must not block itself. And an item that has not been returned in time is not free.

<!--
This is the most important rule of the project, and it needs other rentals, so it belongs to the service. Let them write the condition first, most people start with four cases and or between them.

[click] One query. It runs in the database, no rental is loaded.

[click] Each of them starts before the other one ends. Less or equal, because the assignment counts the first and the last day. A rental can take one day, with less than two people would get the same item on the same day.

[click] A question about the items of the rental. A returned item does not block anybody, even when the rental has not ended. Test the borders and the returned item. The query is not complete on purpose, the last line says what is missing: leave out the rental with the same id, and think about today.
-->

---
class: large-code
---

# Reading and changing are different

| | Reading | Changing |
|---|---|---|
| for example | a list, a detail | create, rename, delete |
| how much | many rows, few columns | one aggregate, the whole of it |
| through | `ICookBookDbContext` and `Select` | a repository |
| the domain | not needed | decides |
| returns | a response | `Result` |

<div v-click="1" class="callout">

`ICookBookDbContext` in the application is a **compromise**: the application knows EF Core, but not SQLite. In return, we write queries directly.

</div>

<!--
Go back to the two methods: the list and creating. They have nothing in common except the name of the class.

The most common error is to use a repository for a list, and then to load whole recipes.

[click] Some teams hide queries behind an interface as well. It is cleaner and there is more code. In the course we allow the context through the interface, it is written in the assignment.
-->

---
layout: section
---

# Tests of a Service

---
class: large-code
---

# A test with a real database

<<< ../../src/Exercise-05-Application/steps/5/CookBook.IntegrationTests/DeleteIngredientTests.cs#used {all|4-5|7-8}

<div class="callout">
<v-switch at="1">
<template #0>SQLite in memory from lecture 4. Each test has its own, filled with the same data.</template>
<template #1>We call the service in the same way as the screen will.</template>
<template #2>We check the answer, not how it was found.</template>
</v-switch>
</div>

Lemon is used in two recipes: lemonade and lemon cake.

<!--
You know this from lecture 4 and from exercise 4. Data is prepared in the parent class SqliteTest.

[click] CreateIngredientService puts the service together by hand. In the application the container does it.

[click] The code of the error is important for the program, the number for the user.

Why not a fake database? A fake would translate anything, and it does not check foreign keys. We want to know that the query works for real.
-->

---

# A test that watches queries

<<< ../../src/Exercise-05-Application/steps/4/CookBook.IntegrationTests/CreateRecipeTests.cs#one-query {all|4|9}

- `Commands` is a list of SQL commands. `SqliteTest` fills it in by `LogTo`.
- When somebody puts the query back into a loop, **the test fails**.

<div v-click="3" class="callout">

**What to test in phase 2:** the filter with each condition, both directions of sorting, each error of a service, and that nothing is saved after an error.

</div>

<!--
Correct results do not mean a correct query, we have seen it with IEnumerable. So we can test the number of queries too.

[click] Three ingredients in one request.

[click] There is exactly one SELECT. With a loop there would be three.

[click] Do not test that EF can save. Test what you have written.
-->

---
layout: section
---

# Commands and Queries

---
class: large-code
---

# A service grows

```csharp
public class RecipeService(
    IRecipeRepository recipeRepository,
    IIngredientRepository ingredientRepository,
    ICookBookDbContext dbContext)
{
    // GetListAsync, GetDetailAsync, CreateAsync, UpdateAsync, DeleteAsync,
    // AddReviewAsync, RemoveReviewAsync, RemoveIngredientsAsync...
}
```

- Deleting needs one repository, but it gets everything.
- Reading and changing are different, and here they are together.

<div v-click="1" class="callout">

**CQRS** (Command Query Responsibility Segregation): reading and changing do not share code. In CookBook, version `3-clean`, **every operation has its own class**.

</div>

<!--
This is how version two of CookBook looks. For ten operations it is all right, for fifty it is not.

[click] A long name for a simple thought: a query only reads, a command only changes. We have been doing it since the table on the slide about reading and changing, only in one class.
-->

---

# The same operation: a service

<<< ../_snippets/L06/delete-recipe.cs {all|3-5|7|8}

<CodeSource name="L06/delete-recipe.cs" />

<div class="callout">
<v-switch at="1">
<template #0>CookBook, version <code>2-clean-services</code>. The screen calls <code>recipeService.DeleteAsync(id)</code>.</template>
<template #1>Load it. It does not have to be there.</template>
<template #2>Delete it.</template>
<template #3>Save it. Every method has to remember this.</template>
</v-switch>
</div>

<!--
First the version we know, so that we have something to compare with.

[click] The same beginning as with the ingredient.

[click] The context has marked it.

[click] What if somebody forgets this line? Everything looks fine and nothing is saved.
-->

---

# The same operation: a command

```csharp {all|1|3-4|8-13}
public record DeleteRecipeCommand(RecipeId Id) : ICommand;

internal sealed class DeleteRecipeCommandHandler(IRepository<Recipe, RecipeId> repository)
    : ICommandHandler<DeleteRecipeCommand>
{
    public async Task<Result> Handle(DeleteRecipeCommand request, ...)
    {
        var recipe = await repository.GetByIdAsync(request.Id);
        if (recipe is null)
            return Result.Failure(RecipeErrors.RecipeNotFoundError(request.Id));

        repository.Delete(recipe);
        return Result.Success();
    }
}
```

<CodeSource name="L06/delete-command" />

<div class="callout">
<v-switch at="1">
<template #0>Version <code>3-clean</code>. The screen calls <code>mediator.Send(new DeleteRecipeCommand(id))</code>.</template>
<template #1>A <b>command</b>: what we want, and the data for it.</template>
<template #2>A <b>handler</b> takes care of it. It gets only the one thing it needs.</template>
<template #3>Where is <code>SaveChangesAsync</code>? In one place, <b>around all commands</b>. Nobody can forget it.</template>
</v-switch>
</div>

<!--
The code is shortened, the whole one is behind the link.

[click] It is only a record, a message.

[click] One class for one operation. The library MediatR finds the right handler for the command, so the screen does not know it.

[click] The same code as in the service, only without saving. It is done by a behavior, a class that MediatR calls around every command: when the result is a success, it saves.
-->

---
class: dense
---

# Which one should I choose?

| | Services | Commands and queries |
|---|---|---|
| CookBook | `2-clean-services` | `3-clean` |
| files | few | many small ones |
| saving, logging, permissions | in every method | in one place |
| to learn | simple | one more library |

- **For the project: services.** It is enough and you see what calls what.
- You may choose commands when you can explain them at the defence. Before you use MediatR, read the **conditions of its licence**.
- We continue with commands in the course **IW5**.

<!--
Both are Clean Architecture, and layers and directions of references are the same. Only the inside of the application layer is different.

Teams sometimes take commands because they are modern, and then nobody in the team knows where a call ends. If you can not explain it, do not use it.
-->

---
layout: section
---

# To the Project

---

# Phase 2 of your project

From this lecture you need:

- a **list of items** with searching, a filter and sorting, all of it **in the database**
- a service for every operation of your screens
- a **response** for every screen, no entity goes out
- the **overlap of rentals** in a service, with tests of the borders
- `Result` with an error for everything the user can do wrong
- tests of services with a real SQLite

**Before you submit it:** turn on the SQL and go through your lists. Is `WHERE` there? Is a query repeated?

**Submission: Sunday 11 April, 30 points.** The database and CI belong to this phase as well.

<!--
Filtering in the database has five points, and it is the first thing we look for. We look at the SQL, not only at the result.

Four weeks are left. Do not wait for the lectures about MAUI, this phase does not need them.
-->

---

# What to remember

- `Where` = which ones, `Select` = what from them, `OrderBy` and `ThenBy` = in what order.
- A query **waits** until somebody wants the result.
- `IQueryable` works in the database, `IEnumerable` in memory. **Watch the type.**
- For a screen: filter, count, sort, take one page, `Select` to a response.
- A query in a loop = N + 1.
- A service loads, lets the domain decide and saves.

> Load only what you show.

**Now:** exercise 5, a list and two operations for CookBook.

<!--
If they remember only one thing, it should be the quotation. Whoever keeps to it will not load the whole table.

In the exercise we write all of this over the database from the last time.
-->

---
layout: section
---

# For Self-Study

---

# Check your understanding

1. What is the difference between `Where` and `Select`? Which one changes the number of items?
2. When do you use `Single` and when `First`?
3. What does `Max` do over an empty list?
4. When does a query run? How do you recognise it?
5. What happens when you use one query twice?
6. The result is correct, but there is no `WHERE` in the SQL. What do you check?
7. Why can EF not translate your own method?
8. Why does `recipe.Ingredients.Count` in `Select` work without `Include`?
9. Why do you count before `Take`?
10. Does the rule "a user can have at most 5 rentals that are not closed" belong to the domain, or to a service?

---
class: large-code
---

# Query syntax

LINQ can also be written in a form that looks like SQL:

<<< ./assets/samples/Tests/OperatorTests.cs#query-syntax

- The compiler turns it into `Where`, `OrderBy` and `Select`. The result is exactly the same.
- `from` comes first, so that the editor knows the type and can help you with the rest.
- It is nice for joining more tables. Many operators (`Count`, `First`, `Take`) do not have it.

In the course and in CookBook we use **methods**. You will meet this form in older code and in articles.

---

# Join: two lists by the same value

The recipe knows only the id of an ingredient. Where do we get its name?

<<< ./assets/samples/Tests/DatabaseTests.cs#join-database

- For each entry it finds the ingredient with the same id. In SQL it is `INNER JOIN`.
- What has no counterpart **disappears** from the result. When you do not want that, use `LeftJoin` (from .NET 10).
- With a navigation property, for example `rental.Item.Name`, you do not need `Join`. EF writes it for you. In the exercise the entry has only the id, because an ingredient is another aggregate.

---
class: large-code
---

# Sets

<<< ./assets/samples/Tests/OperatorTests.cs#sets

- All of them remove repetitions.
- Items are compared by `Equals`. A `record` compares values, a `class` compares references, so two objects with the same data are different.
- To compare by one property, use `ExceptBy`, `IntersectBy`, `UnionBy`.

---
class: large-code
---

# When you search many times

<<< ./assets/samples/Tests/OperatorTests.cs#dictionary

- `First` in a list goes through the list every time. A dictionary finds a key at once.
- `ToDictionary` throws an exception for two equal keys. `ToLookup` keeps more values for one key.
- Both run the query immediately, like `ToList`.

Which collection to choose in general: lecture 1.

---

# Newer operators

<<< ./assets/samples/Tests/OperatorTests.cs#newer

- `MaxBy` returns the **whole item**, `Max` only the value.
- `CountBy` and `Index` are from .NET 9, the others from .NET 6.
- They are for lists. **EF does not translate all of them**, for a database use `GroupBy`, or `OrderBy` with `First`.

---

# Traps with deferred execution

**An exception comes from somewhere else.** The error is in the lambda, but it is thrown by `ToList` or `foreach`, maybe in another file. Look at the lambda, not at the line.

**The context is gone.** A method returns `IQueryable` and the context is disposed in the meantime. The query runs later and ends with `ObjectDisposedException`. **A service returns a finished result**, never `IQueryable`.

**A variable has changed.** The lambda sees the variable, not its value from the time when it was written (lecture 2). When you change it before the query runs, the query uses the new value.

**Changing a list while going through it.** `foreach` over a query of the list, and `Remove` inside: `InvalidOperationException`. First `ToList`, then remove.

---

# A library for filters

Filters, sorting and pages look the same for every list. Writing them by hand for ten screens is boring.

- **[Gridify](https://alirezanet.github.io/Gridify/)** turns a text such as `name=*lemon, duration<60` into `Where`, `OrderBy`, `Skip` and `Take` over `IQueryable`.
- You decide which properties can be used, everything else is refused.
- It is useful mainly for a **Web API**, where the filter comes as a text in the address. You will meet it in IW5.

**In the project write filters by hand.** You have to understand what the library does for you.

---
class: dense
---

# References and further reading

- Microsoft, [Language Integrated Query](https://learn.microsoft.com/dotnet/csharp/linq/), overview and examples of all operators.
- Microsoft, [Efficient querying in EF Core](https://learn.microsoft.com/ef/core/performance/efficient-querying).
- Microsoft, [Client and server evaluation](https://learn.microsoft.com/ef/core/querying/client-eval), what is translated and what is not.
- Microsoft, [Tracking and no-tracking queries](https://learn.microsoft.com/ef/core/querying/tracking).
- Microsoft, [Pagination](https://learn.microsoft.com/ef/core/querying/pagination), also a faster way than `Skip`.
- SQLite, [The LIKE operator](https://www.sqlite.org/lang_expr.html#the_like_glob_regexp_match_and_extract_operators).
- Martin Fowler, [CQRS](https://martinfowler.com/bliki/CQRS.html) and [Service Layer](https://martinfowler.com/eaaCatalog/serviceLayer.html).

This lecture is based on the previous version by Jan Pluskal, with slides prepared by Michal Orlíček.
