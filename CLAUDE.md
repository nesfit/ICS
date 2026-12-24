# Working in this repository

- Write code, comments, README files, issues and pull requests in English. The main `README.md` is in Czech for students.
- Before editing a lecture, read `Lectures/README.md` and follow it. Use Slidev, never PowerPoint.
- When you change a slide with code, or the commit in `Lectures/_snippets/sources.json`:
  1. run `dotnet run Lectures/_snippets/snippets.cs -- check` and go through every slide it names;
  2. for each step, compare the highlighted lines with the title, the text shown in that step and the notes;
  3. run `accept` only after this review, and list the reviewed slides in the pull request.
- Never edit files in `Lectures/_snippets/L*/` by hand. Change the code in CookBook and run `update`.
- Before a commit, run `npm run slides -- Lecture_XX --pdf`. It fails when a slide does not fit.
