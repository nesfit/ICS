# Lectures

The lectures use [Slidev](https://sli.dev): the slides are Markdown in `Lecture_XX/slides.md`. Lecture 3 is the model to follow. Do not add presentations in PowerPoint.

## Run the slides

Install [Node.js](https://nodejs.org) 24, or use `nix develop`. Then in the root of the repository:

```sh
npm ci
npm run dev -- Lectures/Lecture_03/slides.md     # http://localhost:3030, changes show up immediately
npm run slides -- Lecture_03                     # static site in out/
npm run slides -- Lecture_03 --pdf               # also the PDF and a check that every slide fits
```

The PDF needs a browser: run `npx playwright install chromium` once, or set `SLIDES_CHROMIUM` to the path of Chrome or Chromium. `nix develop` on Linux sets it for you.

The dots in the footer show the clicks of the slide: when all are full, the next click goes to the next slide. The view for the lecturer is at `/presenter`, on the web at `#/presenter`: it shows the current step, a preview of the next one and the notes.

Notes are a comment at the end of a slide, and they are **public**. Write what to say, not what is already on the slide. The first paragraph is for the slide before any click, every other one starts with `[click]`. Their number must be the same as the number of clicks.

| Folder | Content |
|---|---|
| `Lecture_XX/slides.md`, `assets/` | one lecture |
| `_theme/` | common appearance, layouts and the build script |
| `_snippets/` | code from CookBook used on the slides |

`out/` is generated and does not belong to git. CI publishes `master` to <https://nesfit.github.io/ICS/> and the integration branch as a preview to <https://nesfit.github.io/ICS/next/>.

## Code on the slides

### Where the code comes from

| Code | How to write it |
|---|---|
| Exact code from [CookBook](https://github.com/nesfit/ICS_IW5_CookBook) | `imports` in `_snippets/sources.json`, on the slide `<<< ../_snippets/L03/update-name.cs {all\|1}` |
| Code from CookBook shortened by hand | written on the slide, the original is in `shortened` in `_snippets/sources.json` |
| Samples and exercises in this repository | `<<< ../../src/File.cs#region-name {all\|3-4}` |
| Illustration that does not exist anywhere | written on the slide |

Prefer exact code. Below code from CookBook add `<CodeSource name="L03/update-name.cs" />`, it shows the file and line.

A source is a file and members, for example `2-clean-services/src/CookBook.Domain/Recipes/Recipe.cs#Recipe.Create`. Use `Recipe..ctor` for a constructor, `Recipe` for the whole type, and a comma between several members.

### How the slides stay consistent

- **A change in CookBook does not change the slides.** `sources.json` contains the commit the code comes from. The code is copied to this repository, so old lectures stay correct too.
- **Highlighted lines are remembered.** `lock.json` contains the text of every highlighted line. When the code or the line numbers change, CI fails and names the slide.
- **Shortened code is watched.** When its original in CookBook changes, CI fails until someone checks the slide.
- **CI also refuses** lines outside of the code, steps with only brackets or empty lines, a missing file or region, code edited by hand, and slides that do not fit.

The tool finds out that something has changed. Whether the highlighted lines still match what the slide says has to be decided by a person.

### Changing the code or the highlighted lines

1. After editing only the slides, run `check`. To move to a newer CookBook, change `commit` in `sources.json` and run `update` with a path to a clone of CookBook:

   ```sh
   dotnet run Lectures/_snippets/snippets.cs -- check
   dotnet run Lectures/_snippets/snippets.cs -- update --cookbook ../ICS_IW5_CookBook
   ```

2. Go through every slide in the output. Click through all steps and compare the highlighted lines with the title, the text for that step and the notes. Fix what does not match.
3. Confirm the review and commit `lock.json` together with the slides:

   ```sh
   dotnet run Lectures/_snippets/snippets.cs -- accept
   ```

4. In the pull request, read the difference of `lock.json`: it shows the highlighted lines as text.

**Never run `accept` only to make CI pass.**

### Highlighting

- The first step is `all`, so students see the whole code before the details.
- One step is one idea: usually 1–4 lines that belong together.
- Say on the slide what the step shows. Use `<v-switch at="1">` with one text for each step, or notes.
- At most 15 lines of code on a slide. Split longer code, or shorten it.
- For code with short lines use `class: large-code`, for slides with a lot of text `class: dense`.
- To show how code changes, use [magic-move](https://sli.dev/features/shiki-magic-move).

## Programs that run in the browser

A short program can be opened in [.NET Lab](https://lab.razor.fyi), where students run it and change it without installing anything:

1. Write a complete program to `assets/online/name.cs`, with all `using` lines. The first line is a comment: .NET Lab opens the tab *C#*, so tell students to choose *Run*, and give them a task. CI runs every program.
2. Import it on the slide and add the link. On a slide with a question show it together with the answer, by `v-click`:

   ```html
   <script setup>
   import program from './assets/online/name.cs?raw'
   </script>

   <RunOnline :code="program" />
   ```

The whole program is in the address of the link. New threads (`new Thread`) and files do not work there, `async` and NuGet packages (`#:package`) do.

## Recordings of the terminal

A recording is played on the slide by [asciinema-player](https://github.com/asciinema/asciinema-player): one click plays one command, it can be paused and its text can be copied. The PDF contains the whole session as text.

1. Write the commands to `assets/terminal/name.session`. The format is described in `_theme/record.mjs`. Listed `.cs` files get the colours of the syntax, `@mark 2,6` highlights lines you talk about. Students have to understand every step: show a part of a file with `@show` and a change with `@edit` (the old line is red, the new one green), never with `sed` or options of `grep`.
2. Record it: `npm run record -- Lectures/Lecture_XX/assets/terminal/name.session`. The commands really run in a temporary folder. It works on Linux.
3. Add it to a slide with `clicks: <number of commands>`:

   ```html
   <script setup>
   import session from './assets/terminal/name.cast?raw'
   </script>

   <Terminal :cast="session" />
   ```

## Images

- Diagrams are SVG with their source next to them, or Mermaid on the slide.
- Photos and generated pictures are WebP with quality about 90. Screenshots are lossless WebP or optimised PNG.
- At most 3840 × 2160 px for an image over the whole slide, proportionally less for a smaller one. Never upscale.
- Aim for 300 kB, more than 1 MB needs a reason. No animated GIF: for a terminal use a recording (below), otherwise a short video.
- Every image has a known author or source and may be used in a public repository.
