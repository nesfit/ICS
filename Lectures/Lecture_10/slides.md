---
theme: ../_theme
title: Parallel and asynchronous programming
footer: ICS – Lecture 10 – Parallel and asynchronous programming
layout: cover
---

# Parallel and Asynchronous Programming

## Process, thread and task in .NET

Jan Pluskal

<!--
110 minutes. Break after shared data.

When time runs out, skip the older ways of reading the output of a process and ValueTask. Do not skip the race, and the window blocked by Result.
-->

---

# Lecture Outline

1. Waiting, or computing?
2. Process
3. Thread and the thread pool
4. Shared data
5. Computing on more processors
6. `async` and `await` in depth
7. More operations at once

<!--
You have been writing await since lecture 5 and it works. Today we look under it.

We go from the bottom up: what the operating system gives us, what .NET adds, and only then await. You know processes and threads from the IOS course. Today we see them from C#.
-->

---
layout: section
---

# Waiting, or Computing?

---

# Two reasons why a program is slow

Our example: an import of recipes. For each of them it

1. **downloads** a picture from the internet,
2. **shrinks** it to a thumbnail.

| | Downloading | Shrinking |
|---|---|---|
| What the processor does | nothing, it waits | works at 100 % |
| Who decides about the speed | network, disk, database | processor |
| It is called | I/O-bound | CPU-bound |
| What helps | <span v-click>**not to block** while waiting: asynchronous code</span> | <span v-click>**more processors**: parallel code</span> |

<!--
Before you make something faster, ask why it is slow. There are two completely different answers.

[click] The processor has nothing to do, so more threads do not help. They would only wait together.

[click] Here waiting is not the problem, so await does not help. We need more hands.

Most mistakes of today come from mixing these two.
-->

---

# Serial and parallel

<img src="./assets/img/parallel.svg" alt="Four pictures one after another on one processor, or at the same time on four processors" class="max-h-90">

<!--
Processor here means a logical core. A common laptop has eight to sixteen of them.

The amount of work is the same. It is only divided, so four processors are at most four times faster, usually less.
-->

---

# Synchronous and asynchronous

<img src="./assets/img/async.svg" alt="A thread that waits for three downloads one after another, and a thread that asks for all three and is free until the answers come" class="max-h-90">

<!--
The upper thread does nothing most of the time, but it is occupied. Nobody else can use it.

The lower one: still one thread, one processor. It asks for all three, does something else, and takes the answers when they come. Like a waiter: they do not stand in the kitchen until the soup is cooked.
-->

---

# What to choose

| Situation | Tool |
|---|---|
| waiting for a database, network, file | `async` and `await` |
| more waiting operations at once | `Task.WhenAll` |
| a long computation, the window must not freeze | `Task.Run` |
| a long computation, it has to be faster | `Parallel`, PLINQ |
| download **and** compute | both, with a queue between them |
| start another program | `Process` |

<div v-click class="callout">

**Measure first.** A computation that takes a millisecond needs none of this.

</div>

<!--
A map of the whole lecture. At the end you should be able to fill in the right column alone.

[click] Parallel code is harder to write, to read and to test. It has to be worth it.
-->

---
layout: section
---

# Process

---

# Process and thread

<img src="./assets/img/process.svg" alt="A process has its own memory shared by its threads. Every thread has its own stack. Another process can not see this memory." class="max-h-95">

<!--
Known from IOS, so only what we need today.

A process is a running program with its own memory. A thread is one line of execution in it. Every thread has its own stack, so local variables are its own, but objects on the heap are common for all.

The yellow box is the source of all trouble in the chapter about shared data.
-->

---

# What is better?

| | More processes | More threads |
|---|---|---|
| Memory | separated | **shared** |
| Exchange of data | files, pipes, network | a common object |
| Price of starting | tens of milliseconds | less than a millisecond |
| When one crashes | the others continue | **the whole process ends** |
| Example | tabs of a browser, `dotnet build` | your application |

<div v-click class="callout">

In .NET you use a process when **the program already exists**: `git`, `ffmpeg`, `dotnet`.

</div>

<!--
Shared memory is an advantage and a disadvantage at the same time: exchange is easy, and so are mistakes.

A browser gives a page its own process, so that one bad page does not close all of them.

[click] We rarely divide our own program into processes. But calling a finished tool is common.
-->

---
class: large-code
---

# Run a program

<<< ./assets/samples/Tests/Processes.cs#run {all|1|3|4}

<div class="callout">
<v-switch at="1">
<template #0>New in .NET 11: one line for the most common case.</template>
<template #1>The name of the program and a <b>list</b> of its arguments. <code>await</code> waits until it ends.</template>
<template #2><b>0</b> means success, everything else is an error. This is an agreement of all programs.</template>
<template #3>What the program would write to the terminal. The errors are in <code>StandardError</code>.</template>
</v-switch>
</div>

<!--
The class Process is in System.Diagnostics. The example runs dotnet, because each of you has it.

[click] A list and not one text with spaces: a name of a file with a space, or worse with a semicolon, can not break it.

[click] An exit code different from zero is not an exception. You have to check it.

[click] Two outputs, the same as in the shell.
-->

---

# Reading while it runs

<<< ./assets/samples/Tests/Processes.cs#lines {all|1|3-4|7|9}

<div class="callout">
<v-switch at="1">
<template #0>A build takes minutes. We want to see the lines <b>as they come</b>.</template>
<template #1><code>ProcessStartInfo</code> describes how to start the program.</template>
<template #2>Without <b>redirection</b> the program writes to our terminal and we get nothing.</template>
<template #3><code>await foreach</code>: a loop that waits for every next item.</template>
<template #4>One line, from the output or from the errors.</template>
</v-switch>
</div>

<!--
The previous slide gives the output only at the end.

[click] The working folder and environment variables are there too.

[click] Both outputs, because this method reads both of them.

[click] A new thing. An ordinary foreach would block the thread between the lines, this one does not.

[click] The property StandardError of the line says which one.
-->

---

# How it looks in older code

<<< ./assets/samples/Tests/Processes.cs#events {all|6-10|12|13|14}

The same thing with **events** from lecture 2. You will find it in most examples on the internet.

<!--
The two methods from the previous slides are new. Everything written before them looks like this.

[click] An event for every line. It comes on another thread, that is why there is something called Interlocked. We get to it.

[click] Here the program starts.

[click] And this starts reading. When you forget it, no event comes.

[click] Wait until the end. The calling thread is blocked.
-->

---
class: large-code
---

# Where is the mistake?

```csharp
using var process = Process.Start(info)!;     // redirected output

process.WaitForExit();
var text = process.StandardOutput.ReadToEnd();
```

It works for `dotnet --version`. For a long output **it never ends**.

<div v-click class="callout warning">

The output goes through a small buffer. When it is full, the program **waits for us** to read it. And we **wait for the program** to end.

</div>

<div v-click>

Read first, wait later. Or use `RunAndCaptureTextAsync`, which takes care of it.

</div>

<!--
Let them think for a moment. Each line is fine on its own.

[click] I tried it with a million characters. Two sides wait for each other and nobody continues. It is called a deadlock and today we meet it three times. This is the first one.

[click] With redirected errors there is the same problem twice, that is why the new methods are so useful.
-->

---

# Writing to a program

<<< ./assets/samples/Tests/Processes.cs#input {all|3|7-8|9|11}

<div class="callout">
<v-switch at="1">
<template #0>We send lines to <code>grep</code> (<code>findstr</code> on Windows) and it returns those with <i>Lemon</i>.</template>
<template #1>The input has to be redirected too.</template>
<template #2>As if somebody typed it on the keyboard.</template>
<template #3><b>The end of the input.</b> Without it the program waits for the next line.</template>
<template #4>One line: Lemonade.</template>
</v-switch>
</div>

<!--
A pipe from the shell, only the left side is our program.

[click] The property has the same name as in the shell.

[click] StandardInput is a StreamWriter.

[click] The most common mistake with the input. Remember Ctrl+D or Ctrl+Z in the terminal.

[click] The output is short here, so there is no danger of the full buffer.
-->

---

# Stop a program

<<< ./assets/samples/Tests/Processes.cs#kill {all|3|5|6}

- `Kill` ends it by force: it saves nothing. `entireProcessTree` also ends what the program has started.
- `Close` and `Dispose` do **not** end the program, they only release our object.
- Simpler: `Process.RunAsync(info, token)` ends the program when the token is cancelled.

<!--
Another program may never end, so always have a limit.

[click] The version with a limit returns false when the time is over.

[click] By force. The program does not learn about it.

[click] Kill does not wait. After this line it is really over.

Close is a trap in the name. I tried it: after Close the program happily runs on. Tokens come later today.
-->

---
layout: section
---

# Thread and the Thread Pool

---
class: large-code
---

# Create a thread

<<< ./assets/samples/Tests/Threads.cs#thread {all|1-5|7|8|9}

<div v-click="1" v-if="$clicks < 4" class="callout">

In what order are the texts in `log`?

</div>

<div v-click="4" class="callout">

`main`, `thread`, `end`. **`Join` waits** until the thread ends.

</div>

<!--
The class Thread is the oldest way and it is directly a thread of the operating system.

[click] What the thread should do is a lambda from lecture 2. It is only prepared, nothing runs yet.

[click] Now two threads run. Let them say the order.

[click] The main thread continues at once, it does not wait for anything.

[click] Join blocks us here. Without it, end could be before thread. Strictly speaking, the order of the first two is guaranteed only by the Sleep.
-->

---
class: large-code
---

# When does the program end?

```csharp
new Thread(() => { Thread.Sleep(500); Console.WriteLine("saved"); }).Start();
Console.WriteLine("end");
```

```csharp
_ = Task.Run(() => { Thread.Sleep(500); Console.WriteLine("saved"); });
Console.WriteLine("end");
```

<div v-click>

| Thread | Does the program wait for it? | What is written |
|---|---|---|
| **foreground**: `new Thread` | yes | `end`, `saved` |
| **background**: thread pool, `IsBackground = true` | **no** | `end` |

</div>

<!--
Two nearly equal programs. The second one uses a thread from the pool, that is the next slide. Let them vote what each of them writes.

[click] The process ends when its last foreground thread ends. Background threads are cut off in the middle of their work.

So a save on the background without await may be lost when the user closes the application.
-->

---

# A thread is expensive

One thousand pieces of work that do nothing:

| | Time |
|---|---|
| `new Thread(…)` for each of them | **500 ms** |
| `Task.Run(…)` for each of them | **2 ms** |

- Every thread has its own stack, a megabyte or more.
- The system has to switch between threads, and it only takes time.
- More threads than processors do not compute faster.

<div v-click class="callout">

Therefore we create threads **once** and use them again: the **thread pool**.

</div>

<!--
Measured on my computer. The numbers will be different on yours, the ratio will not.

Memory for the stack is only reserved, it is used gradually. But it is not free.

[click] The same idea as a pool of connections to a database.
-->

---

# The thread pool

<img src="./assets/img/pool.svg" alt="Task.Run puts the work into a queue. Threads of the pool take it from there and run it on processors." class="max-h-92">

<!--
From the top: Task.Run does not create a thread. It puts the work into a queue.

There are about as many threads as processors. Each of them takes work, finishes it, and takes the next one. The number is controlled by .NET, you do not set it.

One pool for the whole process. Your code shares it with libraries, and with everything after await in a console application.
-->

---
class: large-code
---

# Work for the pool

<<< ./assets/samples/Tests/Threads.cs#pool {all|1|3|4}

<div class="callout">
<v-switch at="1">
<template #0>There are two ways. We use the second one.</template>
<template #1>The old one: we do not learn when it ended, and we get no result.</template>
<template #2><code>Task.Run</code> returns a <b>task</b>: an object that represents the running work.</template>
<template #3>We can wait for the task, and take its result or exception.</template>
</v-switch>
</div>

**You do not create `new Thread` in ordinary code.** One reason remains: work that runs as long as the program.

<!--
The pool existed long before tasks.

[click] Nice for reading history. And when an exception falls out of it, the application ends.

[click] CountLetters returns an int, so we have a Task of int. The same type you know from asynchronous methods.

[click] await works for both: for waiting and for computing.
-->

---
clicks: 2
---

# What happens when we block the pool

<script setup>
import pool from './assets/terminal/pool.cast?raw'
</script>

<Terminal :cast="pool" />

<!--
One hundred pieces of work, each of them takes a second. A recording, one click plays one command.

[click] The only difference is Sleep and Delay. Sleep keeps the thread, Delay with a task returns it. Ask them how long each line takes on eight processors.

[click] More than ten seconds against one. With Sleep the threads are occupied, and the pool adds a new one only slowly. It is called thread pool starvation. A server with this mistake stops answering, although its processor does nothing.
-->

---

# Do not block the threads of the pool

| It blocks | It does not |
|---|---|
| `Thread.Sleep(1000)` | `await Task.Delay(1000)` |
| `task.Result`, `task.Wait()` | `await task` |
| `File.ReadAllText(path)` | `await File.ReadAllTextAsync(path)` |
| `dbContext.SaveChanges()` | `await dbContext.SaveChangesAsync()` |
| `process.WaitForExit()` | `await process.WaitForExitAsync()` |

<div class="callout">

**A thread should compute, or be free.** It should never wait.

</div>

<!--
The left column waits on a thread, the right column returns it.

In a console program for yourself the left side is fine. In an application with a window, or on a server, use the right one.

One sentence for the whole chapter is at the bottom.
-->

---
layout: section
---

# Shared Data

---
class: large-code
---

# A counter

<<< ./assets/samples/Tests/Counters.cs#counter {all|5-8}

<<< ./assets/samples/Tests/SharedData.cs#race {all|all|3}{at:1}

<div v-click="2" class="callout">

`Parallel.For` runs the lambda a million times on more threads. **What is in `Count` at the end?**

</div>

<!--
The most ordinary class from lecture 2. It counts, for example, processed pictures.

[click] One line. What could be wrong with it?

[click] A for loop that divides its steps among the threads. We come back to it. Let them vote: a million, less, more, an exception?
-->

---
clicks: 5
---

# Let us try it

<script setup>
import race from './assets/terminal/race.cast?raw'
</script>

<Terminal :cast="race" />

<!--
The same class, one million increments.

[click] The lock is prepared on line 9, for now nobody uses it.

[click] More than eight hundred thousand increments are lost. No exception, no warning.

[click] And every time a different number. Sometimes it can even be exactly a million, and that is the worst thing about it: a test passes by luck.

[click] We let only one thread at a time to the counter. Lock is explained in a moment.

[click] Now it is exactly a million.
-->

---
class: dense
---

# Why are they lost?

`Count++` looks like one operation. There are **three**: read, add, write.

| Thread 1 | Thread 2 | `Count` |
|---|---|---|
| reads 5 | | 5 |
| | reads 5 | 5 |
| adds one: 6 | adds one: 6 | 5 |
| writes 6 | | 6 |
| | writes 6 | **6**, and it should be 7 |

<div v-click class="callout">

**Race condition:** the result depends on who is faster. It appears when more threads use the same data and **at least one of them writes**.

</div>

<!--
Go through the table row by row. Nobody made a mistake, they only met.

Two increments, but the number grew by one.

[click] Reading alone is safe. That is why objects that can not be changed, like records from lecture 2, are so pleasant here.
-->

---
class: large-code
---

# `lock`

<<< ./assets/samples/Tests/Counters.cs#locked {all|3|9|11|10-12}

<div class="callout">
<v-switch at="1">
<template #0>Only <b>one thread at a time</b> gets into the block.</template>
<template #1>A lock is an object. Older code uses <code>object</code>, since .NET 9 there is the type <code>Lock</code>.</template>
<template #2>When somebody is inside, the thread <b>waits here</b>.</template>
<template #3>Read, add and write now belong together.</template>
<template #4>The end of the block opens the lock, <b>also after an exception</b>.</template>
</v-switch>
</div>

<!--
A key from a toilet at a petrol station: there is one key and the others wait.

[click] One lock for the data it protects, so it is a private field next to them.

[click] It takes about twenty nanoseconds when nobody is inside.

[click] This part is called the critical section.

[click] The compiler makes try and finally of it.

Reading Count does not use the lock here. It is all right only because we read it after all threads have ended.
-->

---

# Rules for `lock`

- **Everybody who uses the data has to use the lock**, also those who only read.
- One lock for the data that belong together.
- The lock is `private readonly`. Never lock `this` or a text: somebody else can lock it too.
- As short as possible. No reading from a disk inside.

<div v-click class="callout warning">

`await` inside `lock` **does not compile**. After `await` another thread may continue, and it does not have the lock. For this there is `SemaphoreSlim`.

</div>

<!--
The first rule is broken most often. A lock does not protect the data, it is only an agreement. Whoever does not ask, does not wait.

A text is a trap: two equal texts in a program are the same object.

[click] The compiler helps us here. In a moment we see what to do.
-->

---
class: dense
---

# `Interlocked`

<<< ./assets/samples/Tests/Counters.cs#interlocked {all|7}

One number does not need a lock. The processor can do it as **one operation**.

| Way | One increment |
|---|---|
| `Interlocked.Increment` | about 5 ns |
| `lock` | about 20 ns |

There is also `Add`, `Exchange` and `CompareExchange`. For two values that belong together you still need a lock.

<!--
Counters are so common that they have their own way.

[click] ref means that we give the variable itself and not its value.

Both are fast. Prefer the one that is easier to read.
-->

---
class: large-code
---

# And what about a list?

```csharp
var results = new List<int>();

Parallel.For(0, 100_000, i => results.Add(i));
```

<div v-click class="callout warning">

**16 411 items** instead of 100 000. Sometimes an exception. A `List` or a `Dictionary` is not made for more threads.

</div>

<div v-click>

<<< ./assets/samples/Tests/SharedData.cs#concurrent {1-2}

</div>

<!--
Let them guess. Add writes an item and moves the count: the same story as with the counter.

[click] Measured. On the same computer the next run is different.

[click] Collections for more threads are in System.Collections.Concurrent. A bag has no order, the dictionary below counts letters. AddOrUpdate says what to put there when the key is missing, and how to change the old value.
-->

---

# Collections for more threads

| Collection | What it is for |
|---|---|
| `ConcurrentDictionary<K, V>` | common values by a key, a cache |
| `ConcurrentQueue<T>`, `ConcurrentStack<T>` | the first in, or the last in, is taken first |
| `ConcurrentBag<T>` | results, their order does not matter |
| `Channel<T>` | handing work over, it can be awaited |
| `ImmutableList<T>`, `FrozenDictionary<K, V>` | they do not change, so everybody may read |

`BlockingCollection<T>` is the older brother of `Channel<T>`: it blocks a thread while waiting.

<!--
The dictionary is the one you will meet most often. The last but one row has its own slide at the end.
-->

---

# A safe collection is not enough

<<< ./assets/samples/Tests/SharedData.cs#get-or-add {all|2-3|6}

<div class="callout">
<v-switch at="1">
<template #0>Every method of <code>ConcurrentDictionary</code> is safe. <b>Two of them in a row are not.</b></template>
<template #1>First check, then act: between the lines another thread can do the same.</template>
<template #2>One question instead of two. This is why it has methods like <code>GetOrAdd</code> and <code>TryRemove</code>.</template>
</v-switch>
</div>

<!--
The same race in a new coat.

[click] Two threads find that lemon is missing, and both load the price. You know it from a database too: check whether the name is free, then insert. That is why there is a unique index.

[click] The function may still run twice when two threads meet, but only one result is saved and both get it.
-->

---

# `SemaphoreSlim`: a lock you can await

<<< ./assets/samples/Tests/SharedData.cs#semaphore {all|1|5|6,10|8|12}

<!--
A semaphore is a counter of free places.

[click] One place, so it works like a lock. With four there may be four of them inside, we use it at the end.

[click] Waiting without blocking the thread. This is why we need it, lock can not do it.

[click] There is no block that would open it for us, so try and finally. Look at the order: WaitAsync is before try. If it were inside and waiting were cancelled, finally would return a place we never took.

[click] Asynchronous work inside, for example writing to a file.

[click] Return the place, whatever happened.
-->

---
class: dense
---

# Other ways to wait for each other

| | Who gets in | `await` | Between processes | Price |
|---|---|---|---|---|
| `Interlocked` | one operation | – | no | 5 ns |
| `lock`, `Lock` | one thread | no | no | 20 ns |
| `SemaphoreSlim` | up to N | **yes** | no | 40 ns |
| `ReaderWriterLockSlim` | more readers, or one writer | no | no | 40 ns |
| `Mutex` | one thread | no | **yes** | hundreds of ns |
| `Semaphore` | up to N | no | on Windows | hundreds of ns |

<div v-click class="callout">

**`lock` for ordinary code, `SemaphoreSlim` for asynchronous code.**

</div>

<!--
Prices are approximate and without waiting, only so that you see the differences.

The last two are objects of the operating system, that is why they are slower and why they can work between processes.

[click] This is what you should remember. The table is for looking up.
-->

---
class: large-code
---

# `Mutex`: only one running application

<<< ./assets/samples/Tests/SharedData.cs#mutex {all|1|3-4}

The operating system knows the mutex **by its name**, so every process of the same user sees it.

<!--
Where do you need a lock between processes? For example when the user starts the application twice and both would write to the same file.

[click] The first one creates it. The others get the existing one, and isFirst is false.

[click] The second application ends, or shows the window of the first one.
-->

---

# Deadlock

<img src="./assets/img/deadlock.svg" alt="The cook holds the fridge and waits for the stove, the helper holds the stove and waits for the fridge" class="max-h-65">

```csharp
lock (fridge) { lock (stove) { Cook(); } }      // cook
lock (stove) { lock (fridge) { Clean(); } }     // helper
```

<!--
The second meeting with a deadlock today. Each of them holds what the other one needs. Nobody lets go.

No exception and no work of the processor. The application only stands. And it happens once in a thousand runs, usually at a customer.

In Visual Studio, pause the program and open Parallel Stacks: you see two threads standing on lock.
-->

---

# How to avoid it

1. **Always in the same order**: first the fridge, then the stove, in the whole program.
2. One lock instead of two.
3. Do not call foreign code inside a lock: no events, no lambdas from outside.
4. A limit for waiting: `TryEnter(TimeSpan)`, and return an error.

<div v-click class="callout">

**The best protection is not to share.** Give every thread its own data and put the results together at the end.

</div>

<!--
The first rule solves the previous slide completely.

The third one: you do not know what the other code locks.

[click] When there is nothing shared, there is nothing to lock. We see it on the next slides, with Parallel.For and an array.

Break.
-->

---
layout: section
---

# Computing on More Processors

---
class: large-code
---

# `Parallel.ForEach`

<<< ./assets/samples/Tests/Tpl.cs#foreach {all|3|1,5|3-6}

<div class="callout">
<v-switch at="1">
<template #0>Task Parallel Library: tools for dividing a computation.</template>
<template #1>Like <code>foreach</code>, only the items are divided among the threads of the pool.</template>
<template #2>More threads write the results, so the collection has to be a safe one.</template>
<template #3>It continues <b>when everything is done</b>. The calling thread works as well.</template>
</v-switch>
</div>

<!--
Back to our pictures: they are downloaded, now shrink them.

[click] It does not start one hundred threads. It divides the items into parts, for about as many threads as there are processors.

[click] Remember the list with sixteen thousand items.

[click] So it blocks. In a window you have to put it into Task.Run.
-->

---
class: large-code
---

# Without shared data

<<< ./assets/samples/Tests/Tpl.cs#for {all|1|5}

Everybody writes **to their own place**, so there is nothing to lock. And the results stay in order.

<!--
The same work, without a special collection.

[click] The array has its size from the beginning, it does not grow.

[click] Two threads never have the same i. This is the best protection from the end of the last chapter.
-->

---
class: large-code
---

# PLINQ

<<< ./assets/samples/Tests/Tpl.cs#plinq {all|2|3-4|5}

- `AsParallel` turns LINQ from lecture 6 into a parallel query. **Nothing else changes.**
- The results come **in any order**. `AsOrdered` keeps the original one, for a price.

<div v-click="4" class="callout warning">

It is for collections **in memory**. It does not make a query to a database faster.

</div>

<!--
The shortest way when you already have a query.

[click] One word.

[click] Each thread filters and converts its own part.

[click] Here the parts are put together.

[click] A query to the database runs in the database. AsParallel would first load the whole table.
-->

---
clicks: 2
---

# How much does it help?

<script setup>
import speed from './assets/terminal/speed.cast?raw'
</script>

<Terminal :cast="speed" />

<!--
Two computations. Twice only multiplies a number by two.

[click] Shrink computes one hundred thousand square roots, there are two thousand pictures. Then one thousand numbers. Ask them for a guess about all four lines on eight processors.

[click] Pictures are about seven times faster. Not eight times: the processors share memory and they slow down when all of them work. The numbers are about ten times slower in parallel, because dividing the work takes longer than the work.
-->

---

# When it pays off

| Yes | No |
|---|---|
| thousands of items, or long work on each | a few short operations |
| items do not depend on each other | the next step needs the previous one |
| the processor computes | the thread waits for a disk or network |
| results can be put together at the end | everybody writes to one place under a lock |

<div v-click class="callout">

When a part of the program can not be divided, more processors do not help it. **If it is a half, you never get more than twice the speed.** (Amdahl's law)

</div>

<!--
The last row of the right column: when everybody waits for one lock, it is a serial program with a more complicated text.

[click] A half can not be divided. Even if the other half took zero time, the whole takes a half. So look for what takes the most time first.

Measure in Release and more than once. For precise numbers there is BenchmarkDotNet, a link is at the end.
-->

---

# When something goes wrong

<<< ./assets/samples/Tests/Tpl.cs#aggregate {all|4-5|1|8}

More threads can fail **at once**, so the exceptions come in one package: `AggregateException`.

<!--
One picture is damaged.

[click] An exception in one item. Items that already run are finished, new ones do not start.

[click] We do not get the original type, but a package.

[click] In InnerExceptions there are all of them. A catch for InvalidDataException would not catch it here. await behaves differently, we see it soon.
-->

---
layout: section
---

# `async` and `await` in Depth

---

# How we got here

| | Year | How the end is announced |
|---|---|---|
| **APM** | 2002 | a pair of methods, `BeginRead` and `EndRead`, and a function that is called at the end |
| **EAP** | 2005 | an event, `DownloadCompleted` |
| **TAP** | 2010 | the method returns a **`Task`** |
| `async`, `await` | 2012 | the compiler writes the rest for you |

```csharp
client.DownloadStringCompleted += (sender, e) => Show(e.Result);    // EAP
client.DownloadStringAsync(address);

Show(await client.GetStringAsync(address));                         // today
```

<!--
You do not write the first two anymore, but you find them in older libraries. Process with its events is a cousin of EAP.

In both of them the code after the operation is somewhere else than the code before it. Try to write a loop with it, or a try and catch.

await came with C# 5 and JavaScript, Python and others took it over.
-->

---

# A task

`Task` is a **promise of a result**, whoever works on it: a thread, a disk or a network.

| `Status` | What `await task` does | `task.Result` |
|---|---|---|
| still runs | returns the thread, continues later | **blocks the thread** |
| `RanToCompletion` | gives the result at once | gives the result |
| `Faulted` | throws the original exception | throws `AggregateException` |
| `Canceled` | throws `OperationCanceledException` | throws `AggregateException` |

<div v-click class="callout warning">

`.Result` is not a question "is it done?". It **waits**. For the question there is `IsCompleted`.

</div>

<!--
One type for two different things: a computation in the pool from Task.Run, and an operation where nobody computes.

A finished task can be created too: Task.FromResult, Task.CompletedTask. You know them from tests.

[click] The name Result looks innocent, like a property. The next slides are about what it can do.
-->

---
class: large-code
---

# In what order?

<<< ./assets/samples/Tests/Async.cs#order {all|8|9|3|4|10}

<div v-click="1" v-if="$clicks < 5" class="callout">

`network.Task` is finished later. **What is in `log` now?**

</div>

<div v-click="5" class="callout">

`A B D`. **An asynchronous method runs like any other until the first `await` that has to wait.**

</div>

<!--
A task that ends when we say so. It stands for a slow network.

[click] We start with A.

[click] A call of an asynchronous method. Does it start a new thread?

[click] No. We simply go in, on the same thread. B.

[click] The answer is not here yet. The method returns a promise, and we are back.

[click] D. And C is written when the network finishes. So async alone moves nothing to another thread. A long computation before the first await blocks the caller.
-->

---

# Where is the thread meanwhile?

<img src="./assets/img/await.svg" alt="The thread of the window runs the code before await, then it is free, and the rest of the method runs after the download. No thread waits for the network." class="max-h-78">

**No thread waits.** The network card tells the system, the system tells .NET.

<!--
The question everybody asks: and who waits, then? Nobody.

The method remembers where it stopped and its local variables. The thread goes for other work. When the data come, the card interrupts the processor, and .NET puts the rest of the method into a queue.

A server can thus have ten thousand open requests with twenty threads.
-->

---
class: dense
---

# What the compiler makes of it

<div class="grid grid-cols-2 gap-6">
<div>

You write:

```csharp {all|3|4|5}
async Task<int> ImportAsync()
{
    var page = await LoadAsync();
    var pictures = await FindAsync(page);
    return pictures.Count;
}
```

</div>
<div>

The compiler makes a class that remembers the step:

```csharp {all|3-4|5-6|7}{at:1}
switch (step)
{
    case 0: task1 = LoadAsync();
            step = 1; return;
    case 1: task2 = FindAsync(task1.Result);
            step = 2; return;
    case 2: SetResult(task2.Result.Count);
}
```

</div>
</div>

- Local variables become **fields of the class**, so that they survive.
- `Result` is safe here: the task is finished.
- It is called a **state machine**. .NET 11 can also do it without the class, inside the runtime.

<!--
Simplified, the real code is longer. You can see it in sharplab.io or in ILSpy.

[click] Start the operation, remember where to continue, and leave.

[click] Somebody called us again. We take the page and start the next operation.

[click] And the end: the result goes into the promise.

The new way is called runtime async and it is switched on in the project file. The code you write is the same.
-->

---

# Who continues after `await`?

| Where you are | Who continues |
|---|---|
| **window** (MAUI, WPF) | the **same thread**, the thread of the window |
| console, web server, tests | any thread of the pool |

```csharp
Status = "Downloading…";
var count = await pictures.DownloadAsync();
Status = $"Downloaded {count} pictures";        // safe in a window
```

The thread of the window has a `SynchronizationContext`: an object that puts work **into its queue**. `await` remembers it.

<!--
In lecture 7 I said: after await you are back on the UI thread, believe me. This is why.

It is an ordinary class with one important method, Post: put this into the queue of the window. In the self-study part you find a short one, the tests of this lecture use it.

In a console there is no such object, so the pool continues.
-->

---

# A window for experiments

<div class="grid grid-cols-2 gap-6 items-center">
<img src="./assets/img/window-await.webp" alt="A window with a running clock and buttons Download: Result, Download: await, Shrink: in the window, Shrink: Task.Run and Cancel" class="max-h-85">
<div>

- The clock is drawn **by the thread of the window**, ten times in a second.
- When the thread is blocked, the clock **stands**.
- On the left the wrong way, on the right the correct one.

</div>
</div>

<!--
A small MAUI application, you find it in the folder of this lecture. Try it at home on Windows or a Mac.

Now it is downloading with await and the clock runs. What happens with the left buttons?
-->

---

# `Result` in a window

<div class="grid grid-cols-[3fr_2fr] gap-6 items-start">
<div>

<<< ./assets/samples/App/Import/ImportViewModel.cs#result {all|4}

The download takes three seconds. **How long does the clock stand?**

</div>
<div>
<img v-if="$clicks < 2" src="./assets/img/window-await.webp" alt="The window before the click" class="max-h-80">
<img v-click="2" src="./assets/img/window-result.webp" alt="The same window eleven seconds after the click, its clock stands" class="max-h-80">
<div v-click="2">

Eleven seconds after the click: **still 10:19:29.9**.

</div>
</div>
</div>

<!--
The left button. The text "Downloaded 8 pictures" in the second picture is from an earlier download, look at the clock. Let them vote: three seconds, zero, or something else?

[click] It waits for the result on the thread of the window.

[click] Forever. The picture is real: it was taken eleven seconds after the click, and the clock still shows the moment of the click. No button works, the only help is to kill the application.
-->

---

# Why forever?

| Thread of the window | Download |
|---|---|
| calls `DownloadAsync` | starts |
| `.Result`: **I wait until the method ends** | still running |
| waits | <span v-click>data are here, the rest of the method goes to the queue of the window</span> |
| waits | <span v-click>**the rest waits until the thread is free**</span> |

<div v-click class="callout warning">

A deadlock for the third time. The thread waits for the method, the method waits for the thread. `.Wait()` and `.GetAwaiter().GetResult()` do **the same**.

</div>

<!--
Here comes the answer to "never write Result" from lecture 2.

[click] await inside DownloadAsync remembered the thread of the window, and it wants to go back to it.

[click] But that thread stands on Result.

[click] On the internet you find advice to use GetAwaiter and GetResult. It only changes the type of the exception, it blocks in the same way.

In a console it works, because there is no thread to return to. That is why such code passes tests and freezes in the application.
-->

---

# The correct way

<<< ./assets/samples/App/Import/ImportViewModel.cs#await {all|2|7|8}

**`async` all the way:** when you call an asynchronous method, you are asynchronous as well, up to the command.

<!--
The right button. The clock runs all the time.

[click] A command that returns Task, from lecture 7. The token and catch come in a while.

[click] The window is free here.

[click] We are back on its thread and we may change the text.

When you can not use await somewhere, for example in a constructor, move the loading elsewhere, like OnAppearing. Do not look for a way to block.
-->

---
class: large-code
---

# `ConfigureAwait(false)`

```csharp
var data = await stream.ReadAsync(buffer).ConfigureAwait(false);
```

It says: **I do not need to go back** to the original thread, any thread may continue.

| Where | |
|---|---|
| view models, pages | **no**: after `await` you change the window |
| your services in the project | not needed |
| a library for others | yes, for every `await` |

<!--
You will see it in older code and in advice of tools. So that you know what it is.

A library does not know who calls it. When it does not return to the window, a bad caller with Result does not freeze. And it saves a trip through the queue.

In your own application it only makes the code longer. EF Core and other libraries have it inside.
-->

---

# A computation in a window

<<< ./assets/samples/App/Import/ImportViewModel.cs#compute {all|4|8-14|12}

<div class="callout">
<v-switch at="1">
<template #0>Shrinking does not wait for anything. There is nothing to <code>await</code>.</template>
<template #1>The window stands until everything is computed.</template>
<template #2>The word <code>async</code> alone would not help.</template>
<template #3><code>Task.Run</code> <b>moves the computation to the pool</b>, and we can await it.</template>
</v-switch>
</div>

<!--
The second pair of buttons.

[click] A few seconds without a redraw. It ends, unlike Result, but the user does not know it.

[click] Async does not create a thread, remember A, B, D.

[click] The window is free. Inside of Task.Run you must not touch controls. Compute there, and show the result after await.

Use it only for computing. Wrapping a database query into Task.Run only occupies one more thread. The exception is SQLite, we talked about it in lecture 7.
-->

---

# Exceptions

<<< ./assets/samples/Tests/Async.cs#exception {all|1|5|7}

| What you write | Where the exception ends |
|---|---|
| `await LoadAsync();` | in your `catch` |
| `LoadAsync();` without `await` | **nowhere, nobody learns about it** |
| `async void` | the application ends (lecture 7) |

<!--
An exception behaves as you expect. But you have to await.

[click] The method failed, and nothing happened here. The exception waits in the task.

[click] Here it is thrown, with the original type and the original place.

[click] An ordinary catch.

The second row of the table is the dangerous one: the save failed, and the user sees that it is saved. The compiler warns you, CS4014. Do not ignore it.
-->

---
class: large-code
---

# Cancellation

<<< ./assets/samples/Tests/Async.cs#source {all|1|3|4|6}

<div class="callout">
<v-switch at="1">
<template #0>The user closed the window or changed their mind. Why continue?</template>
<template #1>The <b>source</b> belongs to the one who can cancel. It has the button.</template>
<template #2>The <b>token</b> goes to the one who works. It is only a lamp.</template>
<template #3>The button is pressed, the lamp is on.</template>
<template #4>The operation ends with <code>OperationCanceledException</code>. It is <b>not an error</b>.</template>
</v-switch>
</div>

<!--
You have seen a CancellationToken in SaveChangesAsync, now we see what it is for.

[click] Two objects, so that the worker can not cancel the others.

[click] One token can go to many operations, all of them stop.

[click] Nothing is killed. The operation has to look at the lamp.

[click] Catch it separately, and do not show the user an error message. They wanted it.
-->

---

# The token goes through all layers

<<< ./assets/samples/Tests/Async.cs#token {all|1|5|6}

`RecipeListViewModel` → `RecipeService` → repository → Entity Framework: everybody **should pass it on**. In our samples it was left out, to keep them short.

<!--
The other side: how to write an operation that can be cancelled.

[click] By a convention it is the last parameter.

[click] Give it to everything that takes it: HttpClient, Entity Framework, Delay. They end in the middle of waiting.

[click] Before a longer computation look at it yourself. Nobody can stop a running computation from outside.

Do not cancel in the middle of two changes that belong together. SaveChangesAsync is one transaction, that is fine.
-->

---

# A time limit

<<< ./assets/samples/Tests/Async.cs#limit {all|1|5|7}

<div class="callout">
<v-switch at="1">
<template #0>What if the server never answers?</template>
<template #1>A source that <b>cancels itself</b> after a time.</template>
<template #2>Nothing new for the operation, it is the same token.</template>
<template #3><code>when</code> makes sure that it was the limit and not the user.</template>
</v-switch>
</div>

`task.WaitAsync(limit)` only **stops waiting**. The operation runs on.

<!--
Everything that goes over a network needs a limit. HttpClient has its own, one hundred seconds.

[click] After fifty milliseconds here, in reality seconds.

[click] The operation does not know why it was cancelled.

[click] The filter of exceptions from lecture 2. When you have a token from the user as well, connect them by CreateLinkedTokenSource.

WaitAsync is for operations that do not take a token.
-->

---

# Searching while the user types

<img src="./assets/img/search.svg" alt="The search for L takes longer than the search for Le, so its old answer replaces the new one" class="max-h-68">

Every letter starts a new search. **Which answer comes last?**

<!--
A real problem of every search box. Nobody uses a lock here, there is one thread, and still there is a race.

The user typed L and then e. The first search has more results, so it takes longer. It comes last and it rewrites the correct answer.

The user sees recipes with L, and in the box there is Le.
-->

---

# The new search cancels the old one

<<< ./assets/samples/App/Search/RecipeSearch.cs#search {all|5|6|9|10|11|14}

<!--
A few lines, and they solve two problems.

[click] Cancel the previous search, if there is any.

[click] A new source for this one. We keep it in the field, so that the next letter can cancel it.

[click] Wait a moment, for example 300 milliseconds. Who types quickly cancels it here, and the database is not asked at all.

[click] The token goes on.

[click] The search may finish before it looks at the token, so we check once more. After this line nobody can be newer.

[click] Cancelling is a part of the plan, no error message.

CookBook does it in the same way for the lists of recipes and ingredients, in ViewModelWithPager.
-->

---

# `ValueTask`

<<< ./assets/samples/Tests/Async.cs#value-task {all|5-6|8}

A method that **usually has the result at once** does not have to create an object `Task` for it.

- It may be awaited **only once**, and not by more people.
- In your code return `Task`. Use `ValueTask` when an interface wants it, for example `DisposeAsync`.

<!--
You will meet it in libraries: channels, streams, DisposeAsync.

[click] A name from the cache. A Task would be a new object on the heap for nothing.

[click] Otherwise it behaves as usual.

It saves tens of bytes. It matters when somebody calls it a million times in a second. Measure before you use it.
-->

---
layout: section
---

# More Operations at Once

---
class: large-code
---

# `Task.WhenAll`

<<< ./assets/samples/Tests/MoreOperations.cs#when-all {all|1-3|5}

<div class="callout">
<v-switch at="1">
<template #0>Three pictures that do not depend on each other.</template>
<template #1>No <code>await</code> here: all three are <b>started</b>, and we have three promises.</template>
<template #2>Wait for all of them. The results are in the same order as the tasks.</template>
<template #3>Wait for all of them. The results are in the same order as the tasks.</template>
</v-switch>
</div>

<div v-click="3" class="callout warning">

Not over one `DbContext`: it can do **only one operation at a time** (lecture 5). Give each of them its own scope.

</div>

<!--
Asynchronous code is still one after another when you write await on each line.

[click] The moment of the call is the start.

[click] Continue when the last one is done.

[click] The exception "a second operation was started" comes from here.
-->

---
clicks: 2
---

# How much does it help?

<script setup>
import downloads from './assets/terminal/downloads.cast?raw'
</script>

<Terminal :cast="downloads" />

<!--
Six downloads, each of them takes half a second.

[click] Three ways: a loop, all of them at once, and at most three at once. No processor is busy here, it only waits. Let them count.

[click] Three seconds, a half, and one second. Why would anybody want the third one? Next slide.
-->

---

# Too many at once

`WhenAll` for ten thousand pictures means **ten thousand requests in one moment**. The server refuses you, or it falls.

<<< ./assets/samples/Tests/MoreOperations.cs#for-each-async {all|3|7|9}

`Parallel.ForEachAsync` starts the next one when one of them ends.

<!--
Unlimited parallelism is a mistake that shows only with real data. With ten pictures in a test everything is fine.

[click] How many at once. For downloading four to ten, it does not depend on the number of processors.

[click] The name is similar to Parallel.ForEach, but it is asynchronous. It does not block and it takes an async lambda.

[click] The token from the loop: when one fails, the others are cancelled.

Never give an async lambda to the ordinary Parallel.ForEach. It is async void, and nobody waits for it.
-->

---

# When some of them fail

<<< ./assets/samples/Tests/MoreOperations.cs#failures {all|1|5|7|9-10}

`await Task.WhenAll` waits for **all** of them, also for the good ones. Then it throws **the first** exception.

<!--
Two of three pictures do not exist.

[click] We keep the tasks in a variable, it will be useful.

[click] The first one failed soon, but we wait until all of them end.

[click] One exception with its original type, not a package as from Parallel.ForEach.

[click] The others are in the tasks. When you throw it away here, you never learn about the tea.
-->

---

# One failure must not destroy the rest

<<< ./assets/samples/Tests/MoreOperations.cs#aggregator {all|1|7|9|11}

<<< ./assets/samples/Tests/MoreOperations.cs#aggregate {all|all|all|all|all|1|3|5}{at:1}

<!--
A demo of putting several answers together: some pictures come, some do not, and the user gets what there is.

[click] An answer has a picture, or an error. The same idea as Result from lecture 3.

[click] When it works, the picture.

[click] Only errors we expect. A mistake in our code should still fall out.

[click] An error becomes a value, so WhenAll never throws.

[click] One limit for all of them together.

[click] All at once, everybody gets the same token.

[click] And we show what came. For more items add the limit from the previous slides.
-->

---

# Producer and consumer

<img src="./assets/img/channel.svg" alt="One producer puts pictures into a channel with a limited size, three consumers take them" class="max-h-85">

<!--
The whole import now: downloading waits, shrinking computes. Each of them needs a different number of workers, so we put a queue between them.

You know it from IOS with semaphores. In .NET it is called Channel and you do not have to write any semaphore.

The limit is important. Without it a fast producer fills the memory with pictures nobody has time to process. That the producer is slowed down is called backpressure.
-->

---
class: dense
---

# `Channel<T>`

<<< ./assets/samples/Tests/MoreOperations.cs#channel {all|1|8|10|13|15|18}

<!--
The previous picture in code.

[click] Ten pictures at most.

[click] When it is full, WriteAsync waits, without a thread.

[click] The producer says: nothing more will come. It is in finally, because a download can fail. Without it the consumers wait forever, and nobody sees the exception.

[click] Four consumers. Shrinking computes, so about as many as processors.

[click] It ends when the channel is completed and empty. Every picture goes to exactly one of them.

[click] Wait for both sides, otherwise an exception disappears. When a consumer fails, the producer could wait forever, so in a real application add a token.
-->

---
clicks: 2
---

# The import in one picture

<script setup>
import pipeline from './assets/terminal/import.cast?raw'
</script>

<Terminal :cast="pipeline" />

<!--
One producer, one consumer, room for two pictures.

[click] The upper half waits for the network, the lower half computes.

[click] The first three are downloaded quickly, one after another. Then the channel is full: number 4 is stored only when the first one is shrunk. From then on the slower side decides about the speed. More consumers would help here.
-->

---
class: dense
---

# Common mistakes

| Mistake | What happens | Correct |
|---|---|---|
| `.Result`, `.Wait()` | a frozen window | `await` |
| a forgotten `await` | a lost exception | `await`, see warning CS4014 |
| `async void` | the application ends | `async Task` |
| `Task.Run` around `await` | a thread for nothing | only `await` |
| `async` in `Parallel.ForEach` | nobody waits | `Parallel.ForEachAsync` |
| unlimited `WhenAll` | an overloaded server | a limit |
| a shared list or counter | lost data, sometimes | own data, or `lock` |

<!--
A summary for a review of code. Go through it and ask why, they should know every row now.

Most of them have one thing in common: the code works on your computer, with a few items, and fails later. No test catches them by accident, so you have to know them.
-->

---

# How to find out that something is wrong

| Question | Tool |
|---|---|
| Where do the threads stand? | debugger: *Parallel Stacks*, *Tasks*, or `dotnet-stack` |
| How many threads and waiting work? | `dotnet-counters monitor` |
| Which one is faster? | BenchmarkDotNet, in Release |

**In tests:**

- A test does not prove that there is no race. **Our counter lost nothing** on a server of GitHub, even with a million steps.
- Make the threads **meet on purpose**: `Barrier`, `TaskCompletionSource`. Never `Thread.Sleep`.
- Test cancellation and the time limit too.

<!--
When an application stands, pause it in the debugger and look at the stacks. A deadlock is visible at first sight.

A true story: a test for this lecture expected that a million increments without a lock lose something. On my computer it was always so, on a server with a few processors the result was exactly a million.

So the sample has another test: both threads read, wait for each other, and only then write. It loses one change every time. TaskCompletionSource is a promise that you keep yourself. The test of searching uses it: first the newer answer, then the older one.
-->

---

# What to remember

- **Waiting:** `await`. **Computing:** `Task.Run`, `Parallel`, PLINQ. Measure before and after.
- A thread should compute or be free, it should never wait.
- `async` does not create a thread. After `await` in a window you are back on its thread.
- Never `.Result` and `.Wait()`: in a window it is a deadlock.
- Data shared by threads need `lock`, `Interlocked` or a concurrent collection. The best is not to share them.
- Pass `CancellationToken` on. A cancelled operation is not an error.
- More operations at once: `WhenAll`, and `Parallel.ForEachAsync` when there are many of them.

**Next time:** .NET on more platforms, containers and deployment.

<!--
If you remember only one thing: ask whether the program waits or computes. The rest follows from it.

The questions and the samples for home are on the next slides.
-->

---
layout: section
---

# For Self-Study

---
class: dense
---

# Check your understanding

1. A program downloads one hundred files. Does `Parallel.ForEach` help it? What is better?
2. What do two threads of one process share, and what does each of them have on its own?
3. Why can `WaitForExit` before `ReadToEnd` never end?
4. Why does `Task.Run` not start a new thread every time?
5. One hundred times `Thread.Sleep(1000)` in the pool took more than 10 seconds. Why not 1, and why not 100?
6. `Count++` is one line. Why does it need a lock?
7. Why must `WaitAsync` of a semaphore be before `try`?
8. Which three deadlocks were in the lecture? Who waits for whom?
9. On which thread runs an `async` method before its first `await`?
10. Why does `.Result` work in a console and freeze a window?
11. What is the difference between a cancelled operation and `WaitAsync` with a limit?
12. Three tasks in `WhenAll` failed. How many exceptions does `catch` get, and where are the others?
13. What happens when the producer does not call `Complete`?

---

# Run the samples

The folder [`Lectures/Lecture_10/assets`](https://github.com/nesfit/ICS/tree/master/Lectures/Lecture_10/assets) contains the tests, the window and the programs from the recordings.

```sh
dotnet test samples/Lecture10.slnx        # all code from the slides
# the window, on macOS use net11.0-maccatalyst
dotnet run --project samples/App --framework net11.0-windows10.0.19041.0
dotnet run terminal/race.cs               # programs from the recordings
```

1. Run `race.cs` with 10, 1 000 and 100 000 increments. From what number do they get lost?
2. Change `Shrink` in `speed.cs` so that it is shorter. When does the parallel version stop paying off?
3. Add a second consumer to `import.cs`. How does the total time change?
4. Delete `ThrowIfCancellationRequested` in `RecipeSearch`. Which test fails?
5. Move `WaitAsync` in `SafeFile` into `try`, and cancel the waiting. What does `Release` do?

---
class: large-code
---

# How a test replaces a window

<<< ./assets/samples/Tests/UiThread.cs#ui-thread

A loop takes the work from the queue, one after another. This is how the tests check **what happens in a window**, without a window.

---
class: dense
---

# Open a document

```csharp
Process.Start(new ProcessStartInfo("recipe.pdf") { UseShellExecute = true });
Process.Start(new ProcessStartInfo("https://fit.vut.cz") { UseShellExecute = true });
```

The same as a double click: the system finds **the right program for the file**.

<div class="callout warning">

Never open an address that came from a user without a check. It can be any program on the computer.

</div>

---

# A limit with a semaphore

<<< ./assets/samples/Tests/MoreOperations.cs#gate

The same as `Parallel.ForEachAsync` with a limit. You need it when the operations do not start in one loop, for example when all requests of an application share **one limit**.

---
class: large-code
---

# Results as they come

<<< ./assets/samples/Tests/MoreOperations.cs#when-each

`WhenAll` gives everything at the end, `WhenEach` in the order of finishing. The user sees the first picture at once.

You can write such a sequence too, with `IAsyncEnumerable<T>` and `yield return`:

```csharp
async IAsyncEnumerable<Picture> DownloadAllAsync(IEnumerable<string> names)
{
    foreach (var name in names)
        yield return await DownloadAsync(name);
}
```

---

# Something every minute

```csharp
using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

while (await timer.WaitForNextTickAsync(cancellationToken))
{
    await SynchronizeAsync(cancellationToken);
}
```

- It does not block a thread, and it does not start a new run until the previous one ends.
- In an application with a host (web server) put it into a `BackgroundService`. The version `3-clean` of CookBook sends messages from the outbox in this way.
- For the clock in a window there is `Dispatcher.StartTimer`: it runs on the thread of the window.

---
class: dense
---

# References and further reading

- Microsoft, [Asynchronous programming](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/) and [Task-based asynchronous pattern](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap).
- Microsoft, [Parallel programming in .NET](https://learn.microsoft.com/dotnet/standard/parallel-programming/) and [Managed threading](https://learn.microsoft.com/dotnet/standard/threading/managed-threading-best-practices).
- Microsoft, [Channels](https://learn.microsoft.com/dotnet/core/extensions/channels) and [Cancellation](https://learn.microsoft.com/dotnet/standard/threading/cancellation-in-managed-threads).
- Stephen Toub, [How async/await really works in C#](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/) and [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/).
- Stephen Toub, [Understanding the whys, whats, and whens of ValueTask](https://devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/).
- Stephen Cleary, [There is no thread](https://blog.stephencleary.com/2013/11/there-is-no-thread.html).
- [APM](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/asynchronous-programming-model-apm) and [EAP](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/event-based-asynchronous-pattern-eap), when you meet older code.
- [BenchmarkDotNet](https://benchmarkdotnet.org) and [dotnet-counters](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-counters).
