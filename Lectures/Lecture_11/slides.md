---
theme: ../_theme
title: .NET on more platforms, containers and deployment
footer: ICS – Lecture 11 – .NET on more platforms, containers and deployment
layout: cover
---

# .NET on More Platforms, Containers and Deployment

## From your computer to a foreign one

Jan Pluskal

<!--
110 minutes. Break before containers.

When time runs out, skip the class hidden from trimming and the choice of a base image. Do not skip the program on a clean computer, and Compose.
-->

---

# Lecture Outline

1. One code, more platforms
2. What differs between systems
3. Publishing
4. Containers
5. Docker and .NET
6. What to choose

<!--
Your application works on your computer. Today it has to work on a computer you have never seen.

We take one program and follow it: from the source code to a file for a friend, and then to a server.
-->

---
layout: section
---

# One Code, More Platforms

---

# Why more platforms

| | Development | Running |
|---|---|---|
| Who decides | you | the user, the company |
| Windows | Visual Studio, Rider | desktop applications |
| Linux | Rider, VS Code | **most servers and containers** |
| macOS | Rider, VS Code | desktop applications |
| Android, iOS | nobody | phones |

<div v-click class="callout">

You develop on Windows, the tests run on Linux in CI, and the user has a Mac. **It is one project.**

</div>

<!--
Two different questions: where do you write the code, and where does it run?

[click] You already know this situation. The tests of your project run in CI, and that is a computer with Linux. For phase 3 you change it to Windows, because of MAUI. Have you done it?
-->

---

# How one code gets to more platforms

<img src="./assets/img/platforms.svg" alt="C# code is compiled to one assembly with IL. Every system has its own .NET runtime that runs it." class="max-h-95">

<!--
From lecture 1: the compiler does not make instructions for the processor, but IL, a language between C# and the processor.

The yellow file is the same for all systems. The green box is different for each of them, and it makes real instructions when the program runs.
-->

---

# .NET and its relatives

| Name | Where | Today |
|---|---|---|
| .NET Framework 4.8.1 | Windows only | old applications, only fixes |
| Mono, Xamarin | Linux, phones | history, a part of .NET |
| .NET Core 1–3.1 | all systems | history |
| **.NET 5, 6, … 11** | all systems | **what you use** |

<v-clicks>

- A new version comes every November.
- Even versions have support for **three years**, odd ones for two.
- *.NET Framework* and *.NET* are two different things. Read carefully which one an article is about.

</v-clicks>

<!--
Why are there so many names? The first .NET was a part of Windows. Others wrote their own version for Linux, that was Mono. Then Microsoft started again, openly and for all systems.

[click] So it is easy to say how old an article is: .NET 8 is from November 2023.

[click] We use .NET 11, its support ends in November 2028. Companies often wait for the even one.

[click] In a job you will meet .NET Framework. It will not disappear, it is a part of Windows.
-->

---
class: large-code
---

# For what is a project built

```xml {all|1|2}
<TargetFramework>net11.0</TargetFramework>
<TargetFramework>net11.0-android</TargetFramework>
```

<div class="callout">
<v-switch at="1">
<template #0><b>TFM</b>, target framework moniker: a short name of the platform. It says which types the code can use.</template>
<template #1>Only what every system has. It runs on Windows, Linux and macOS.</template>
<template #2>In addition the types of one system, for example notifications of Android. <b>It runs only there.</b></template>
</v-switch>
</div>

| Name | Platform |
|---|---|
| `net11.0` | .NET 11 |
| `net11.0-windows10.0.19041.0` | .NET 11 with Windows, at least this version |
| `net481` | .NET Framework 4.8.1 |
| `netstandard2.0` | .NET Standard 2.0 |

<!--
You have it in every project file, now let us read it.

[click] Domain, application and infrastructure should have this one. They have nothing to do with a concrete system.

[click] Only the user interface needs more. This is another reason for layers.
-->

---

# .NET Standard

<img src="./assets/img/standard.svg" alt=".NET Standard 2.0 is a list of types. .NET Framework, .NET and Unity implement it, so a library built for it runs on any of them." class="max-h-85">

It is **not another .NET**. It is an interface, and the platforms implement it.

<!--
Two worlds, and an author of a library wants to support both. How?

Think of interfaces from lecture 2. The library depends on the list, not on a concrete platform.

Version 2.0 is the one that matters. There is also 2.1, but .NET Framework does not have it, and no other will come.
-->

---

# Do you need it?

| You write | Target |
|---|---|
| an application | `net11.0` |
| a library for your applications | `net11.0` |
| a library also for .NET Framework or Unity | `netstandard2.0` |
| the same, and faster on new .NET | both: `net11.0;netstandard2.0` |

<div v-click class="callout">

A project can use a library for an **older** .NET, never for a newer one. `net11.0` uses a library for `net8.0` or `netstandard2.0`.

</div>

<!--
The answer for your project is the first line. The others are for authors of packages.

[click] That is why packages from NuGet work even when their author has not touched them for years.
-->

---

# One library for two platforms

```xml
<TargetFrameworks>net11.0;netstandard2.0</TargetFrameworks>
```

<<< ./assets/samples/Portable/RecipeName.cs#condition {all|3-5|6-8}

<v-switch at="1">
<template #0>The project is compiled <b>twice</b>. The result is two files, and NuGet chooses the right one.</template>
<template #1><code>NET</code> is true for .NET 5 and newer. The method for a set of characters does not exist in the old one.</template>
<template #2>The other branch is for .NET Standard. <b>In each build only one of them exists.</b></template>
</v-switch>

<!--
Notice the letter s: TargetFrameworks. One letter, and the project is built for more platforms.

[click] This is not an ordinary if. The compiler removes the other branch, so it does not mind that a method is missing.

[click] Two implementations mean two times more tests. Use it only when you need it.
-->

---

# Code for one system

<<< ./assets/samples/Portable/Notifier.cs#platform {all|4|6|10}

<v-switch at="1">
<template #0>And what is available only on Windows, although the project is for all systems?</template>
<template #1>The question while the program runs: <b>where am I?</b> There are also <code>IsLinux</code>, <code>IsMacOS</code>, <code>IsAndroid</code>.</template>
<template #2>Without the question the compiler warns: <b>CA1416</b>, supported only on Windows.</template>
<template #3>On Linux the program does something else, it does not crash.</template>
</v-switch>

<!--
Be careful, there are two questions. The hash sign asks when the code is compiled, OperatingSystem asks when it runs.

[click] The same file runs on all systems, so the compiler can not know the answer.

[click] The compiler knows from the attribute of the method where it works. It is a warning you should never switch off.

[click] And in a bigger application the condition does not belong here: write an interface with two implementations, as you know from lecture 4.
-->

---

# A user interface for more systems

| | Windows | macOS | Linux | Android, iOS |
|---|---|---|---|---|
| WPF, Windows Forms | ✓ | | | |
| **MAUI** | ✓ | ✓ | | ✓ |
| Avalonia | ✓ | ✓ | ✓ | ✓ |
| Blazor in a browser | ✓ | ✓ | ✓ | ✓ |

<v-clicks>

- MAUI uses **controls of the system**: a button looks as others on the phone.
- Avalonia **draws everything itself**: it looks the same everywhere. XAML and MVVM are the same idea.
- With MVVM the view models do not care. Only the views are different.

</v-clicks>

<!--
MAUI is from Microsoft, Avalonia from the community. For an application that has to run on Linux, choose Avalonia or the web.

[click] An advantage and a problem at the same time, because each system behaves a little differently.

[click] You would learn it in a few days, after this course you know most of it.

[click] The next course, IW5, is about the web and Blazor.
-->

---
layout: section
---

# What Differs Between Systems

---

# It works on my computer

<<< ./assets/samples/Portable/DatabaseFolder.cs#source {all|1}

**Question:** The database is stored in this folder. What happens on the computer of a friend?

<v-clicks at="2">

- `CallerFilePath` is filled in **by the compiler**: `C:\Users\Jan\source\CookBook\…`
- A friend has no such folder. The program ends with *unable to open database file*.
- A true story: **CookBook had this mistake** and nobody noticed. We always ran it where we built it.

</v-clicks>

<!--
Let them think for a moment, somebody will find it.

[click] The attribute puts the path to the source file into the parameter.

[click] The path is a text inside the assembly, for ever.

[click] It does not matter whether the friend has Windows or Linux.

[click] We found it during the preparation of this lecture. All tests passed, because the tests use their own folder. So the first rule: try the published application somewhere else.
-->

---

# Where to store data

<<< ./assets/samples/Portable/DatabaseFolder.cs#user {all|3-5|7}

| What | Where |
|---|---|
| data of the user | `LocalApplicationData`, in MAUI `FileSystem.AppDataDirectory` |
| files that came with the application | `AppContext.BaseDirectory`, only for reading |
| temporary files | `Path.GetTempPath()` |

<!--
Check the database of your project today: which folder is it in? We said it in lecture 9.

Ask the system, do not invent a path.

[click] On Windows it is AppData Local, on Linux dot local share, on Android a private folder of the application.

[click] The folder does not have to exist, CreateDirectory does not mind when it does.

An installed application often can not write to its own folder. That is why the second line says only for reading.
-->

---
class: large-code
---

# Paths and names of files

<<< ./assets/samples/Tests/DifferentSystems.cs#path {all|1|2}

<div class="callout">
<v-switch at="1">
<template #0>What is the name of the file in both cases?</template>
<template #1>On Linux a backslash is an ordinary letter. The file is called <code>images\soup.jpg</code>.</template>
<template #2><code>Path.Combine</code> uses the separator of the system. A slash works everywhere too.</template>
<template #3>And a third difference: small and capital letters.</template>
</v-switch>
</div>

<div v-click="3">

`Soup.jpg` and `soup.jpg` are **two files on Linux**, one on Windows and usually one on a Mac.

</div>

<!--
The most common reason why tests pass at home and fail in CI.

[click] No exception here. It comes later, when somebody opens the file.

[click] Path also has methods for the name, the extension and the folder. Do not cut the text yourself.

[click] And this one hurts: the picture is there, you see it, and the server says it is not.
-->

---

# Numbers, dates and text

<<< ./assets/samples/Tests/DifferentSystems.cs#culture {all|1|2|4}

<v-switch at="1">
<template #0><b>Culture</b>: the rules of a language for numbers, dates and sorting. It comes from the settings of the computer.</template>
<template #1>For people: use their culture, it is the default one.</template>
<template #2>For files, a network and a database: <code>InvariantCulture</code>, always the same.</template>
<template #3>A file saved on an English computer can not be read on a Czech one.</template>
</v-switch>

<!--
Not only another system. It is enough when the server has another language.

[click] The user in Czechia expects a comma.

[click] JSON serializers do it for you. You have to think of it when you write or read a text yourself.

[click] It could be worse: with some formats you get another number and no error. One thousand instead of one.
-->

---

# Ends of lines and time

<<< ./assets/samples/Tests/DifferentSystems.cs#lines {all|3|4}

<<< ./assets/samples/Tests/DifferentSystems.cs#zone {all|all|all|1|2|4}{at:1}

<!--
Two more. Windows ends a line with two characters, the others with one.

[click] On Linux the first word has an invisible character at the end. You see soup, and the comparison says it is not soup.

[click] First make all ends the same, then split. File.ReadLines does it for you.

[click] Time. Servers usually have UTC, so DateTime.Now gives another hour than at home. Store UTC.

[click] A name of a zone that works on all systems.

[click] And convert only when you show it to a person. This is the beginning of this lecture.
-->

---

# How to find such mistakes

<v-clicks>

- **Tests in CI on another system** than yours. It is one line:

  ```yaml
  strategy: { matrix: { os: [ubuntu-latest, windows-latest, macos-latest] } }
  ```

- **Warnings of the compiler:** CA1416 for a method of another system.
- **Another culture in a test:** `CultureInfo.CurrentCulture = new("cs-CZ")`.
- **Run the published application** on a computer where you do not develop.

</v-clicks>

<!--
You can not remember everything, so let the tools watch it.

[click] The tests of this lecture contain all the examples you have just seen.

[click] They are visible at once in the editor.

[click] A test can pretend to be a Czech computer. You have seen it a moment ago with one and a half.

[click] The last point found the mistake in CookBook. And we can do it now, without another computer.
-->

---
layout: section
---

# Publishing

---

# `build` and `publish`

| | `dotnet build` | `dotnet publish` |
|---|---|---|
| For whom | for you | for somebody else |
| Configuration | Debug | **Release** |
| Result | `bin/Debug/net11.0/` | `bin/Release/net11.0/publish/` |
| Contains | code and symbols for the debugger | everything needed for running |

```text
CookBook.ConsoleApp.dll                  your code in IL
CookBook.Domain.dll                      your library
CookBook.ConsoleApp                      a small program that starts it (.exe on Windows)
CookBook.ConsoleApp.deps.json            list of libraries
CookBook.ConsoleApp.runtimeconfig.json   which .NET it needs
```

<!--
Never send the folder bin Debug. It is slower and something may be missing.

These are the files of the console CookBook from lecture 1. All of them together have less than one hundred kilobytes.

The last file says .NET 11. And where is .NET?
-->

---
clicks: 6
---

# A clean computer

<script setup>
import foreign from './assets/terminal/foreign.cast?raw'
</script>

<Terminal :cast="foreign" />

<!--
The program prints where it runs. We publish it and start it on a computer with a clean Debian. How we got such a computer in a second, you will see in the second half.

[click] A short program, it asks .NET about the system, the processor and memory.

[click] Published in the ordinary way.

[click] And the first problem of your users: you must install .NET.

[click] So we publish it again and add .NET to it.

[click] It works, and there is no .NET on that computer.

[click] The same files on another Linux, Alpine. No such file or directory, although the file is there. Alpine has other system libraries. So for Linux it is not enough to say Linux.
-->

---

# What do we send

<img src="./assets/img/publish.svg" alt="A package without .NET needs it on the computer. A self-contained one contains .NET. Native AOT is one program without IL." class="max-h-95">

<!--
Three ways, and we go through them one by one. Dashed is what you send, below it is what has to be on the computer.

The numbers are measured on the console CookBook.
-->

---

# Without .NET, or with it

| | needs .NET | self-contained |
|---|---|---|
| Command | `dotnet publish` | `dotnet publish -r win-x64 --self-contained` |
| Size of CookBook | 0.1 MB | 84 MB |
| Runs on | any system with .NET 11 | one system, **.NET is not needed** (Linux still needs a few libraries, for example ICU) |
| A security fix of .NET | an update of the computer | **you have to publish again** |
| When | your server, a container | users, a computer you do not control |

<!--
Official names are framework-dependent and self-contained.

The last but one line is often forgotten. When you put .NET into your package, you are responsible for its updates.

For phase 3 of your project: the person who grades it has .NET 11. For a friend send the right column.
-->

---

# For which computer

**RID**, runtime identifier: the system and the processor.

| RID | Computer |
|---|---|
| `win-x64`, `win-arm64` | Windows with an ordinary processor, or with ARM |
| `linux-x64`, `linux-arm64` | Debian, Ubuntu, Fedora and others, Raspberry Pi |
| `linux-musl-x64` | Alpine, it has another system library (musl) |
| `osx-arm64`, `osx-x64` | Mac with Apple Silicon, or an older one with Intel |

<div v-click class="callout">

You can publish **for another system** than yours: from Windows for Linux and a Mac.

</div>

<!--
This is the answer to the last error in the recording. For Alpine we should have used the third line.

Do not mix it with the TFM. The TFM says which types I can use, the RID says for which computer the files are.

[click] The packages with .NET are downloaded from NuGet, so no Mac is needed. An exception will come in a moment.
-->

---
class: large-code
---

# One file

```sh
dotnet publish -r win-x64 --self-contained -p:PublishSingleFile=true
```

or in the project:

```xml
<PublishSingleFile>true</PublishSingleFile>
<SelfContained>true</SelfContained>
<RuntimeIdentifier>win-x64</RuntimeIdentifier>
```

78 MB, but **one file** instead of two hundred.

<div v-click class="callout warning">

`Assembly.Location` is empty then. Use `AppContext.BaseDirectory`.

</div>

<!--
Two hundred files are not nice for a user. Everything can be packed into one.

It is not smaller and not faster, only more comfortable. Settings in the project are better than long commands, nobody has to remember them.

[click] The libraries are not on the disk, so they have no path.
-->

---
class: large-code
---

# Trimming

```xml
<PublishTrimmed>true</PublishTrimmed>
```

84 MB → **21 MB**: the compiler removes everything that nobody calls.

<div v-click class="callout warning">

It sees only what is **written in the code**. It does not see what the program finds out **while running**: reflection.

</div>

<v-click>

**Reflection:** the program asks about types by their name, creates them and reads their properties.

</v-click>

<!--
CookBook does not need XML, a web client and most of .NET. So why send it?

[click] A question for them: how can a program use a class that nobody calls?

[click] It is used by Entity Framework, serializers and bindings in XAML. So exactly by what you use.
-->

---
clicks: 5
---

# A class that disappeared

<script setup>
import trimming from './assets/terminal/trimming.cast?raw'
</script>

<Terminal :cast="trimming" />

<!--
The program gets the name of a class and creates it.

[click] Nobody writes new TextExporter here. The name comes from the outside.

[click] First without trimming.

[click] It works.

[click] Now with trimming. Look, the compiler warns: I do not know which type it will be.

[click] And the class is gone. The warnings of trimming are not a detail, they say what will break. And you find it out only in the published application, not in a debugger.
-->

---

# Native AOT

**Ahead of time:** instructions for the processor are made when you publish, not when the program runs.

| CookBook in the console | Size | Start |
|---|---|---|
| self-contained | 84 MB | 22 ms |
| Native AOT | **1.5 MB** | **2 ms** |

<v-clicks>

- Always trimmed, so reflection has the same limits, and even more of them.
- It has to be published **on the same system** as it runs on.
- Good for command line tools and small services. Entity Framework: not ready yet.

</v-clicks>

<!--
Ordinarily .NET compiles IL while the program runs, this is the JIT from lecture 1. AOT does it in advance. The result is a program as from C.

[click] No code can be created while running, because there is no compiler there.

[click] This is the exception I promised. It needs a linker of the target system.

[click] Do not switch it on for your project. But dotnet itself does it since version 11, that is why the command line is faster.
-->

---

# A MAUI application

```yaml {all|2-4|6-8|all}
- run: dotnet workload install maui-windows
- run: >
    dotnet publish src/CookBook.Presentation.MauiApplication
    --runtime win-x64 --self-contained -p:WindowsAppSDKSelfContained=true

- run: dotnet workload install maui-android
- run: dotnet build $project -t:InstallAndroidDependencies $options
- run: dotnet publish $project -p:BuildAndroid=true $options
```

<v-switch at="1">
<template #0>CookBook for Windows and Android, <b>built by CI</b>.</template>
<template #1>Windows: a folder with <code>.exe</code>. It contains .NET and also the libraries of Windows for the user interface.</template>
<template #2>Android: a file <code>.apk</code>, you copy it to a phone. The tools have 4 GB, <b>but only in CI</b>.</template>
<template #3>No Visual Studio, no emulator. The complete file is <code>.github/workflows/packages.yml</code> in CookBook.</template>
</v-switch>

<!--
And what about the application you write in your project? The same command, only more parameters.

[click] Without the last parameter the user would have to install the Windows App SDK.

[click] Everybody who has installed the Android tools knows why we do not want them on our computer. In CI they are installed, used and thrown away.

[click] CI from lecture 4 did tests. Now it also makes the files for users. This is called continuous delivery.
-->

---

# One code, three systems

<div class="flex gap-5 items-start">
<div>

**Windows**

<img src="./assets/img/cookbook-windows.webp" class="h-49 max-w-none" alt="CookBook on Windows with a list of recipes and the menu File in the title.">

</div>
<div>

**Android**

<img src="./assets/img/cookbook-android.webp" class="h-49 max-w-none" alt="The same list of recipes on an Android tablet, without the menu File.">

</div>
<div>

**iOS**

<img src="./assets/img/cookbook-ipad.webp" class="h-49 max-w-none" alt="The same list on an iPad in portrait. The search field is cut and the numbers of pages are missing.">

</div>
</div>

<v-clicks>

- Android: the menu *File* is missing, there is **no menu bar**.
- iPad: the search field is **cut**, and where are the numbers of pages?
- **One code does not mean one test.** Look at every system you promise.

</v-clicks>

<!--
All pictures were made in CI. The code is the same, the controls belong to the system: look at the switches and at the fields for time.

[click] So on the tablet nobody can get to the ingredients. An application for phones needs another navigation, for example tabs at the bottom.

[click] We asked for landscape, but the iPad did not listen. A page for a wide window needs another layout for a narrow one.

[click] The iOS application is only for a simulator. It is built on a Mac, CI has one, and a real iPhone wants an application signed by a paid account.
-->

---
layout: section
---

# Containers

---

# It still does not work

The application is published with .NET. What else can be different on the server?

<v-clicks>

- a missing system library or a font
- another version of PostgreSQL
- a port used by another application
- settings that somebody changed by hand two years ago

</v-clicks>

<div v-click class="callout">

What if we send **the whole environment** together with the application?

</div>

<!--
So far we have sent the application. Let us look at what is around it.

[click] .NET on Linux needs a library for languages, for example. Without it the program ends as soon as it needs a culture, for example to print a decimal number.

[click] Your tests ran with version 18, the server has 14.

[click] Two applications want 8080.

[click] Nobody knows about them and nobody can do it again.

[click] That is the idea of containers.
-->

---

# A virtual machine and a container

<img src="./assets/img/containers.svg" alt="Every virtual machine has its own operating system. Containers share the kernel of one system and contain only the application and libraries." class="max-h-95">

<!--
You know virtual machines from other courses. A program pretends to be a whole computer, so inside there is a whole system.

The container on the right has no system of its own. It shares the kernel, the core of the operating system, and brings only files.
-->

---

# What is the difference

| | Virtual machine | Container |
|---|---|---|
| Start | tens of seconds | **0.2 s** |
| Size | gigabytes | tens to hundreds of megabytes |
| System inside | any | the same kernel as the computer |
| Isolation | **strong**, by hardware | weaker, by the kernel |
| When | another system, foreign code | your applications and services |

<div v-click class="callout">

A Linux container needs a **Linux kernel**. On Windows and a Mac, Docker runs one hidden virtual machine with Linux.

</div>

<!--
I measured the start on this computer: a small Alpine, from the command to its end.

They do not compete. In a cloud, containers usually run inside virtual machines.

[click] That is why Docker on Windows wants WSL.
-->

---
clicks: 5
---

# A container is a process

<script setup>
import isolation from './assets/terminal/isolation.cast?raw'
</script>

<Terminal :cast="isolation" />

<!--
The most important thing about containers. Remember processes from the last lecture.

[click] A container with one program that sleeps.

[click] What does it see? Only itself, and it has number one. It thinks it is alone on the computer.

[click] And what do I see from the outside? The same program is an ordinary process with an ordinary number.

[click] The version of the kernel inside.

[click] And outside. The same one, because there is only one kernel.
-->

---

# How the kernel does it

| Tool of the kernel | What it does |
|---|---|
| **namespaces** | what a process **sees**: its own processes, network, files, name of the computer |
| **cgroups** | how much it **may use**: processor, memory |
| **layered file system** | files from an image, changes are stored separately |

<v-clicks>

- Nothing new in the processor and no special programs. It is **an ordinary process with blinkers on**.
- A mistake in the kernel endangers all containers, so do not run foreign code in them without thinking.

</v-clicks>

<!--
Three things that were in Linux before Docker. Docker made them easy to use.

[click] Namespaces hide things, cgroups give limits.

[click] That is the weaker isolation from the table.
-->

---

# An image and a container

| | Image | Container |
|---|---|---|
| What it is | files and a command to start | a running process |
| Similar to | a class | an object |
| Changes | **never** | yes, but they disappear with it |
| How many | one | as many as you want |

<div v-click class="callout warning">

**Data do not belong into a container.** A new version means a new container, and the old one is deleted with everything in it.

</div>

<!--
Two words that are often mixed. You know this relation from the second lecture.

[click] So where do we put a database? Wait for the volume.
-->

---

# Layers

<img src="./assets/img/layers.svg" alt="Layers of an image: the system, .NET, the application. Two applications share the lower layers. A container adds only its own changes." class="max-h-95">

<!--
An image is not one big file. It is a pile of layers, and each of them says which files were added.

Two applications share the lower ones. They are on the disk only once, and they are downloaded only once.

So a new version of the application means eight megabytes, not two hundred and sixty.
-->

---
layout: section
---

# Docker and .NET

---

# From code to a server

<img src="./assets/img/workflow.svg" alt="Docker build makes an image from a Dockerfile, push sends it to a registry, pull downloads it anywhere and run starts a container." class="max-h-100">

<!--
Docker is a set of tools around it. There are others, for example Podman, with the same commands and the same images, because the format is a standard: OCI.

A registry is a store of images, as NuGet is for packages. The biggest one is Docker Hub, GitHub has its own.

The important thing is that the image is built once. CI tests exactly the same files that then run on the server.
-->

---
clicks: 4
---

# An image without a Dockerfile

<script setup>
import image from './assets/terminal/image.cast?raw'
</script>

<Terminal :cast="image" />

<!--
.NET can do it alone. The same program as before the break.

[click] One command. It took an image with .NET from Microsoft and added a layer with our program.

[click] And it is here. On Windows or a Mac the SDK can choose another tool than Docker, then add -p:LocalRegistry=Docker.

[click] It runs in Ubuntu, although we did not choose it. It is in the image from Microsoft.

[click] And now with a limit of 200 megabytes. Look at the last line: .NET knows about the limit and takes three quarters of it. So the garbage collector cleans up more often.
-->

---

# What a Dockerfile says

<<< ./assets/docker/2-cache/Dockerfile {all|1-2|3-4|5-6|8-10|11|12}

<v-switch at="1">
<template #0>A recipe for an image. Every line makes a layer, or adds information.</template>
<template #1>We start from a ready image with the <b>SDK</b>. The folder for the following commands.</template>
<template #2>First only the project file, and packages for it.</template>
<template #3>Then the rest of the code, and publishing.</template>
<template #4>A <b>new image</b>, only with .NET for running. We take only the published files from the first one.</template>
<template #5>An ordinary user, not the administrator of the container.</template>
<template #6>What to start.</template>
</v-switch>

<!--
Sometimes you need more than the SDK can do: a system library, another program. Then you write a Dockerfile.

[click] AS build gives a name to this part.

[click] Why do we not copy everything at once? You will see in a moment.

[click] The same command as in the first half.

[click] It is called a multi-stage build. The SDK stays on the building site: 862 megabytes against 266.

[click] When somebody breaks into the application, they do not have rights for everything. The images from Microsoft have this user prepared.

[click] As a list, not as one text. Then the program gets the signal to end and can finish its work.
-->

---
clicks: 3
---

# Why in this order

<script setup>
import cache from './assets/terminal/cache.cast?raw'
</script>

<Terminal :cast="cache" />

<!--
Building takes time, so Docker remembers layers.

[click] Lines 3 and 4 first, the code is on line 5.

[click] We change only the code.

[click] The project file is the same, so restore is CACHED. Only the code is copied again and published. If the code was copied first, every small change would download all packages again.

The rule: what changes rarely goes first.
-->

---

# Which image to start from

| Image `mcr.microsoft.com/dotnet/…` | Size | For what |
|---|---|---|
| `sdk:11.0` | 862 MB | building and tests, **not for running** |
| `aspnet:11.0` | 258 MB | web applications |
| `runtime:11.0` | 231 MB | console applications |
| `aspnet:11.0-alpine` | 129 MB | the same, on small Alpine |
| `aspnet:11.0-resolute-chiseled` | 129 MB | Ubuntu without a shell and tools |

<v-clicks>

- Write a version: `:11.0`, never `:latest`. Otherwise tomorrow you build something else.
- `:11.0` gets security fixes. So **build again** from time to time, although your code is the same.

</v-clicks>

<!--
The size is not only about the disk. What is not in the image can not have a mistake.

The last one has not even a shell. An attacker has no tools there, but neither have you when you look for a problem. Neither of the two small images has data about languages, so cultures do not work there without more settings.

[click] Latest is not a version, it is a name that moves.

[click] The same responsibility as with the self-contained application.
-->

---

# Settings from the outside

The image is the same everywhere, only settings differ. They come from **environment variables**:

```sh
docker run -p 8083:8080 -e ConnectionStrings__Recipes="Host=db;…" recipes
```

<<< ./assets/docker/3-compose/Program.cs#database

<v-clicks>

- `-p 8083:8080`: port 8083 of the computer leads to port 8080 of the container.
- `ConnectionStrings__Recipes` is `ConnectionStrings:Recipes` from `appsettings.json`. **The variable wins.**
- **A password never belongs into an image** or into git. Everybody who has the image can read it.

</v-clicks>

<!--
One image for tests and for the server. So what is different can not be inside.

[click] Always the outside first. Without it nobody gets into the container.

[click] Two underscores instead of a colon. The configuration of .NET does it for you, your code reads it as always.

[click] Even if you delete the file in the next line of the Dockerfile. The layer with it is still there.
-->

---

# More containers: Compose

```yaml {all|2-7|5-6|7|9-14|13-14}
services:
  app:
    build: .
    ports: ["8083:8080"]
    environment:
      ConnectionStrings__Recipes: Host=db;Database=recipes;Username=app;Password=${DB_PASSWORD:-soup}
    depends_on: { db: { condition: service_healthy } }

  db:
    image: postgres:18-alpine
    environment: { POSTGRES_DB: recipes, POSTGRES_USER: app, POSTGRES_PASSWORD: "${DB_PASSWORD:-soup}" }
    healthcheck: { test: ["CMD", "pg_isready", "--host=127.0.0.1", "--username=app"], interval: 2s }
    volumes:
      - data:/var/lib/postgresql
volumes: { data: }
```

<v-switch at="1">
<template #0>An application and its database in one file.</template>
<template #1>Our application, the image is built from the Dockerfile in this folder.</template>
<template #2>The name of the computer with the database is <code>db</code>, <b>the name of the service</b>.</template>
<template #3>Start when the database is ready, not only running.</template>
<template #4>The database: a ready image, nothing to install.</template>
<template #5><b>Volume</b>: a folder outside of the container. Data stay when the container is deleted.</template>
</v-switch>

<!--
Nobody wants to write long commands for every container. Compose writes them into a file, and the file belongs to git.

[click] The same settings as in docker run.

[click] Containers of one file have their own network and find each other by names. The password comes from a variable, soup is only for your computer.

[click] A database needs a moment after the start. The health check on line 12 asks every two seconds. The host is important: at the first start a temporary server creates the database, and it answers only without the network.

[click] Think of the time you needed to install a database server by hand.

[click] The answer to the question where the data are.
-->

---

# What Compose builds

<img src="./assets/img/compose.svg" alt="The browser goes to port 8083 of the computer, which leads to the application. The application finds the database by its name. The database stores data in a volume." class="max-h-95">

<!--
From the top: the browser uses the port of the computer. Only the application is visible from the outside.

The database has no port open to the computer, so nobody from the outside can get to it.
-->

---
clicks: 6
---

# The data survive

<script setup>
import compose from './assets/terminal/compose.cast?raw'
</script>

<Terminal :cast="compose" />

<!--
Let us try it, including a disaster.

[click] One command, two containers. First the database is healthy, then the application starts.

[click] We add a recipe.

[click] It is there.

[click] And now we delete everything: both containers and the network.

[click] New containers.

[click] And the soup is still here, because it was in the volume. To delete the data too, there is a parameter volumes.
-->

---

# From SQLite to PostgreSQL

```csharp
options.UseSqlite("Data Source=cookbook.db");       // a file, lecture 5
options.UseNpgsql(connection);                      // a server
```

| Changes | Stays the same |
|---|---|
| a package and one line in the infrastructure | domain, application, user interface |
| migrations, they have to be created again | queries in LINQ |
| comparing of text, for example `Contains` | tests of the domain |

<div v-click class="callout">

This is what the **layers** are for: a change of the database is a change of one project.

</div>

<!--
Why another database? SQLite is a file, so it is good for one application on one computer. A server is needed when more applications write at the same time.

Migrations contain commands for a concrete database.

[click] When a change like this goes through the whole solution, something is in a wrong layer.
-->

---

# Where containers help you

<v-clicks>

- **Development:** a database, a queue or a mail server in one command, and gone without a trace.
- **Tests:** a real PostgreSQL for each run, the library [Testcontainers](https://dotnet.testcontainers.org).
- **CI:** every job starts in a clean environment.
- **Servers:** many copies on many computers, controlled by **Kubernetes**.

</v-clicks>

<div v-click class="callout warning">

A desktop application such as MAUI does not belong into a container. **Its database or Web API does.**

</div>

<!--
You do not have to publish anything to use containers.

[click] Try it in your next project instead of an installation.

[click] SQLite in memory is quick. But when the application uses PostgreSQL, only PostgreSQL shows its mistakes.

[click] In GitHub Actions you write one line, container.

[click] Compose is for one computer. Kubernetes starts them again after a crash and adds more of them. That is a topic for a whole course.

[click] A container has no screen. The Web API of CookBook version 3 can live in it, and MAUI runs on the computer of the user.
-->

---
layout: section
---

# What to Choose

---
class: dense
---

# How to deliver an application

| Situation | How |
|---|---|
| a script or a tool for programmers | source code, or `dotnet tool` |
| your server with .NET | `dotnet publish` |
| a desktop application for users | self-contained, for each system |
| a command line tool, quick start | Native AOT |
| a web application, more services | **image of a container** |
| a phone | `.apk`, later a store |

<div v-click class="callout">

Start with **the simplest one that works**. A container for a program of one user is only more work.

</div>

<!--
Read it from the left, the situation decides, not a technology you like.

[click] And whatever you choose, let CI do it. What you publish by hand, you will do differently next time.
-->

---

# Common mistakes

| Mistake | What happens | Correct |
|---|---|---|
| a path from your computer | it works only for you | a folder from the system |
| the folder `bin/Debug` for users | slow, something is missing | `dotnet publish` |
| a wrong RID | *no such file or directory* | `linux-musl-x64` for Alpine |
| ignored warnings of trimming | a class is missing | no trimming |
| `COPY . .` as the first line | packages again and again | the project file first |
| data in a container | they disappear | a volume |
| a password in an image | everybody can read it | an environment variable |

<!--
All of them were in the lecture. Go through the left column and let them say the right one.
-->

---

# What to remember

- IL is the same for all systems, **.NET runtime is different**.
- The TFM says **which types** you can use, the RID **for which computer** the files are.
- Paths, letters, cultures and time differ. **Test on another system in CI.**
- Self-contained: no .NET to install, but you are responsible for updates of .NET.
- Trimming and AOT do not see **reflection**.
- A container is **an isolated process**, an image is a pile of layers.
- An image is the same everywhere. **Settings come from the outside, data go to a volume.**

**Next time:** design patterns.

<!--
Phase 3 of the project is in three weeks. Before you hand it in, try the simplest test of today: publish it, copy the published files to a computer of a colleague, and run them there. Cloning the repository shows another mistake: a file you forgot to add to Git.
-->

---
layout: section
---

# For Self-Study

---
class: dense
---

# Check your understanding

1. Why does the same `.dll` run on Windows and on Linux, and the same `.exe` does not?
2. What is the difference between `net11.0` and `linux-x64`?
3. When does a library need `netstandard2.0`?
4. What is the difference between `#if NET` and `OperatingSystem.IsWindows()`?
5. A picture is found on Windows and not on Linux. What are the two most probable reasons?
6. Who has to install a security fix of .NET when the application is self-contained?
7. Why can trimming break an application that uses reflection? How do you find it out?
8. Why can you see a process from a container outside of it, but not the other way round?
9. What is the difference between an image and a container?
10. Why does a Dockerfile copy the project file before the rest of the code?
11. Why does the application use the name `db`, and not `localhost`?
12. What remains after `docker compose down`? And with `--volumes`?

---

# Run the samples

The folder [`Lectures/Lecture_11/assets`](https://github.com/nesfit/ICS/tree/master/Lectures/Lecture_11/assets) contains the code from the slides.

```sh
dotnet test samples/Lecture11.slnx         # what differs between systems
dotnet run --project samples/Where         # where the program runs
docker compose up --build                  # in docker/3-compose, needs Docker or Podman
```

1. Publish `Where` for your system in all three ways. Compare the sizes.
2. Move `COPY . ./` in `docker/2-cache` above `dotnet restore` and change the code. What is repeated?
3. Stop `db` in `docker/3-compose` and ask for the recipes. What does the application answer?
4. Give `Where` a limit of 50 MB of memory. How much does .NET take?
5. Publish your project and run it on the computer of a colleague.

---

# The versions of .NET Standard

| .NET Standard | .NET Framework | .NET | Unity |
|---|---|---|---|
| 1.0 – 1.6 | 4.5 – 4.6.1 | all | all |
| **2.0** | 4.6.1, better 4.7.2 | .NET Core 2.0 | 2018.1 |
| 2.1 | **no** | .NET Core 3.0 | 2021.2 |

- A higher version has more types and runs in fewer places.
- **No other version will come.** Since .NET 5 there is one platform, so nobody needs a common list.
- A complete table: [.NET Standard](https://learn.microsoft.com/dotnet/standard/net-standard).

---

# Look into an image

```sh
docker history recipes                       # layers, their size and the command that made them
docker image inspect recipes                 # settings, the user, the command to start
docker run --rm -it --entrypoint sh recipes   # a shell inside, to look around
docker logs --follow recipes-app-1           # what the application prints
docker system df                             # how much space Docker takes
docker system prune                          # deletes what nobody uses
```

- An image is a list of layers and one file with settings. Each layer is an archive, its name is a **hash of the content**.
- That is why the same layer is stored only once, and nobody can change it without being noticed.

---

# Your images in a registry

```yaml
permissions: { contents: read, packages: write }
steps:
  - uses: actions/checkout@v4
  - uses: actions/setup-dotnet@v4
    with: { dotnet-version: 11.0.x }
  - uses: docker/login-action@v3
    with: { registry: ghcr.io, username: "${{ github.actor }}", password: "${{ github.token }}" }
  - run: >
      dotnet publish -t:PublishContainer
      -p:ContainerRegistry=ghcr.io
      -p:ContainerRepository=${{ github.repository }}
      -p:ContainerImageTag=${{ github.sha }}
```

- A registry of GitHub, free for public repositories.
- The tag is the id of the commit, so you know which code runs on the server.

---

# References and further reading

- Microsoft, [Target frameworks](https://learn.microsoft.com/dotnet/standard/frameworks) and [RID catalog](https://learn.microsoft.com/dotnet/core/rid-catalog).
- Microsoft, [.NET Standard](https://learn.microsoft.com/dotnet/standard/net-standard) and [the end of its development](https://devblogs.microsoft.com/dotnet/the-future-of-net-standard/).
- Microsoft, [Publishing overview](https://learn.microsoft.com/dotnet/core/deploying/), [trimming](https://learn.microsoft.com/dotnet/core/deploying/trimming/trim-self-contained) and [Native AOT](https://learn.microsoft.com/dotnet/core/deploying/native-aot/).
- Microsoft, [Publish a .NET application as a container](https://learn.microsoft.com/dotnet/core/containers/overview).
- Microsoft, [Support policy of .NET](https://dotnet.microsoft.com/platform/support/policy/dotnet-core).
- Docker, [Get started](https://docs.docker.com/get-started/), [best practices for a Dockerfile](https://docs.docker.com/build/building/best-practices/) and [Compose](https://docs.docker.com/compose/).
- [Podman](https://podman.io), [Avalonia](https://avaloniaui.net), [Testcontainers](https://dotnet.testcontainers.org).
- The first version of the part about containers was prepared by Michal Koutenský.
