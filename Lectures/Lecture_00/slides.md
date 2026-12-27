---
theme: ../_theme
title: Organisation of the course
footer: ICS – Lecture 0 – Organisation of the course
layout: cover
---

# Organisation of the course

## What you learn, how you get points and where to find things

Jan Pluskal

<!--
About ten minutes, before lecture 1. Let students install the SDK and the IDE from the slide "Install before the first exercise" in the meantime.
-->

---

# What you will be able to do

By the end of the semester you can write **a whole application in C#** in a team:

- a domain with rules that nobody can go around,
- a database with Entity Framework Core,
- a desktop application in .NET MAUI,
- tests of the domain, the services and the database, and CI that runs them.

You need the basics of programming in any language. You do not need to know C#.

<div class="callout">

**IW5** in the next year continues where ICS ends: Web API and web applications.

</div>

<!--
The goal is not the syntax of C#. The goal is an application that somebody else can read and change.
-->

---

# How a week looks

| | When | What happens |
|---|---|---|
| **Lecture** | Monday 17:00–18:50, D105 | ideas, code on slides, questions for you |
| **Exercise** | Monday 19:00–20:50, D105 | the teacher writes code and explains it, voluntary |

- Exercises are **demonstrations**. You only watch, and you can repeat them at home: every one has instructions and code after each step.
- **In the first two weeks** the lecture goes on after a break, 19:00–19:50. The exercise follows.
- There is not an exercise every week, see the plan.
- Slides, code and instructions are public. Answer the questions for self-study at the end of each lecture before the next one.

<!--
Weeks 1 and 2 have two hours of lecture and one more after the break. The third hour is not voluntary: the exercise builds on it, and so do the next lectures.

Nobody has to write down code from the slides, everything is on the web. The exercise shows how the topic of the lecture is really written.
-->

---
class: dense
---

# Plan: from the language to the database

| Date | Lecture | Exercise |
|---|---|---|
| 8 Feb | 1 – C#, Visual Studio and .NET | 1 – a command line for CookBook |
| 15 Feb | 2 – object-oriented programming | 2 – export and import of recipes |
| 22 Feb | 3 – architectures and the domain | 3 – the domain model |
| 1 Mar | 4 – tests, SOLID and CI | |
| 8 Mar | 5 – databases and Entity Framework | 4 – the database |
| **14 Mar** | **Phase 1 of the project** | |
| 15 Mar | 6 – LINQ and the application layer | 5 – queries and the application layer |

<!--
The lectures follow the project: what you need for a phase comes before its deadline. Topics can move, the current plan is in the README of the course.
-->

---
class: dense
---

# Plan: from the screen to the defence

| Date | Lecture | Exercise |
|---|---|---|
| 22 Mar | 7 – Model-View-ViewModel | |
| 29 Mar | *Easter Monday, no lecture* | |
| 5 Apr | 8 – MAUI: pages, layouts, navigation | 6 – a list and a form in MAUI |
| **11 Apr** | **Phase 2 of the project** | |
| 12 Apr | 9 – MAUI: lifetime of objects and the look | |
| 19 Apr | 10 – parallel and asynchronous programming | |
| 26 Apr | 11 – more platforms, containers, deployment | 7 – this is how you can write the project |
| 3 May | 12 – design patterns | |
| **16 May** | **Phase 3 of the project** | |
| **24–28 May** | **Defences**, repeated 7–11 June | |

<style scoped>
.slidev-layout td, .slidev-layout th { padding: 0.24rem 0.5rem; }
</style>

<!--
Exercise 7 is three weeks before the last phase. It goes through the list of things to check before you submit.
-->

---

# All points are for the project

**100 points, teams of five, no exam.** The topic is the rental of equipment: bikes, tents, tools.

| Phase | What you submit | Deadline | Points |
|---|---|---|---|
| 1 | the domain, its tests, rules and wireframes | 14 March | 20 |
| 2 | application layer, database, tests, CI | 11 April | 30 |
| 3 | the application in MAUI, and the defence | 16 May | 50 |

<div class="callout">

For 49 points and more you need **at least 1 point in every phase** and a successful defence.

</div>

<!--
The deadline is always at 23:59. Reviews of phases 1 and 2 come within 14 days, so there is time to fix the remarks before the next phase.
-->

---

# What decides about the points

- **Clean Architecture as we teach it.** Another one has to be approved in advance, N-tier is not allowed.
- **The history in Git** shows the work of the whole team during the semester, not one commit before the deadline.
- **You fix the remarks** from the previous phase. If you do not, it costs up to 10 points.
- **Code from the internet or from AI is allowed**, when you give the source, follow its licence and can explain it. Code of other teams is not. **The domain of the rental has to be your own design.**
- An automatic check with AI prepares the evaluation. **A teacher goes through all of it and decides.**

<!--
AI is a tool here as everywhere else. The defence finds out quickly who does not understand the code they submitted.
-->

---

# The defence

1. You show the application: does it do what the assignment says?
2. We ask about the code. **A random member of the team answers.**
3. We sum up the evaluation.

- All members have to be there. An absence has to be excused by the study rules.
- If it is necessary, some members can join online. At least one is in the room and the team is responsible for the connection.
- Without the basic functions the defence is for 0 points.

<div class="callout">

Do not divide the work by layers. **Everybody takes one feature through all of them**, so everybody can answer.

</div>

<!--
You do not have to come in a suit. Somebody who wrote only the screens can not answer a question about the domain, and that is the most frequent problem.
-->

---

# Start this week

1. **Find a team of five.**
2. The leader creates an organisation in [Azure DevOps](https://dev.azure.com) **with the VUT login**, not with a private Microsoft account.
3. Add the members and the teacher as the assignment says.
4. **Ask for free CI at once**, the approval can take several days.
5. Read the [assignment](https://github.com/nesfit/ICS/blob/master/Project/README.md) and write down what you do not understand.

<div class="callout">

Phase 1 is due in **five weeks**. It needs no database and no UI code: the domain with its tests, `docs/rules.md`, and wireframes of the screens.

</div>

<!--
We can not get to an organisation under a private account, so the team would have to create it again.
-->

---
class: large-code
---

# Install before the first exercise

.NET 11 and one IDE are enough. On Windows:

```sh
winget install Git.Git
winget install Microsoft.DotNet.SDK.11
winget install JetBrains.Toolbox        # Rider and ReSharper
```

- **[Visual Studio 2026](https://visualstudio.microsoft.com/vs/)**, the Community edition is enough. Choose two workloads: *.NET desktop development* and *.NET Multi-platform App UI development*.
- **Rider** runs on Windows, macOS and Linux, with a [free licence for students](https://www.jetbrains.com/student/).

**The project has to run on Windows**, and somebody in the team needs it. On a Mac you run the version for macOS. On Linux you can write everything except the screens. Tell us now when nobody in the team has Windows, not in May.

<!--
Lecture 1 compares the IDEs. A team does not have to use the same one.
-->

---

# Where to find things

| | |
|---|---|
| [github.com/nesfit/ICS](https://github.com/nesfit/ICS) | the plan, lectures, exercises, assignment |
| [CookBook](https://github.com/nesfit/ICS_IW5_CookBook) | the sample application; **`2-clean-services` is the model for your project** |
| [Questions and answers](https://github.com/nesfit/ICS/wiki) | recordings, streams and other organisation |
| IS VUT | points and dates of defences |

Questions that others may have too: ask at the lecture. Everything else: by e-mail from your student account.

<div class="callout">

Only information from **official channels** is valid: this repository, the web of the faculty and e-mail. A chat of students is not one of them.

</div>

<!--
CookBook grows with the lectures: from one project to Clean Architecture. Do not start with the folder 3-clean, it is voluntary.
-->
