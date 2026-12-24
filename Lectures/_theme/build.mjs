// Builds the Slidev lectures into out/, with the same addresses as on GitHub Pages.
//
//   npm run slides                    all lectures
//   npm run slides -- Lecture_03      only this one
//   npm run slides -- --pdf           also creates slides.pdf and checks that every slide fits
//
// SLIDES_BASE is the address of the web, by default /ICS/.
// The PDF needs a browser: `npx playwright install chromium`, or set SLIDES_CHROMIUM to an installed one.
import { spawnSync } from 'node:child_process'
import { existsSync, readdirSync } from 'node:fs'
import path from 'node:path'
import { checkFit } from './fit.mjs'

const root = path.resolve(import.meta.dirname, '../..')
const args = process.argv.slice(2)
const pdf = args.includes('--pdf')
const selected = args.filter(arg => arg !== '--pdf')

const lectures = readdirSync(path.join(root, 'Lectures'))
  .filter(name => existsSync(path.join(root, 'Lectures', name, 'slides.md')))
const unknown = selected.filter(name => !lectures.includes(name))
if (unknown.length > 0) {
  console.error(`No slides.md in: ${unknown.join(', ')}. Available: ${lectures.join(', ')}`)
  process.exit(2)
}

const cli = path.join(root, 'node_modules/@slidev/cli/bin/slidev.mjs')

function slidev(...params) {
  const { status } = spawnSync(process.execPath, [cli, ...params], { cwd: root, stdio: 'inherit' })
  if (status !== 0)
    process.exit(status ?? 1)
}

let failed = false
for (const name of selected.length > 0 ? selected : lectures) {
  const slides = path.join(root, 'Lectures', name, 'slides.md')
  const out = path.join(root, 'out/Lectures', name, '_site')

  // Notes are for the lecturer, students get the slides without them.
  // GitHub Pages can not serve an address of one slide, unless it is after #.
  const base = `${process.env.SLIDES_BASE ?? '/ICS/'}Lectures/${name}/_site/`
  slidev('build', slides, '--base', base, '--out', out, '--without-notes', '--router-mode', 'hash')
  if (pdf) {
    const browser = process.env.SLIDES_CHROMIUM ? ['--executable-path', process.env.SLIDES_CHROMIUM] : []
    slidev('export', slides, '--output', path.join(out, 'slides.pdf'), '--timeout', '60000', ...browser)

    const problems = await checkFit(slides, out, base, process.env.SLIDES_CHROMIUM)
    problems.forEach(problem => console.error(`${name}, ${problem}`))
    failed ||= problems.length > 0
  }
}

process.exitCode = failed ? 1 : 0
