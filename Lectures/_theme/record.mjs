// Records a terminal session for the component Terminal.
//
//   npm run record -- Lectures/Lecture_01/assets/terminal/hello.session
//
// Every command really runs in a temporary folder and its output is saved to a .cast file next to the
// session. Only the typing and the pauses are artificial. Needs bash and the command script (util-linux).
//
//   # comment
//   ! command      runs, but is not recorded. $SESSION is the folder of the session file.
//   > command      is typed and runs, one step of the recording
//   @show file 5-12 What it is
//                  lists lines of a file, one step of the recording. Without the lines the whole file.
//                  The name may contain *, but only one file may match.
//   @edit file What we change
//   - old text     replaces the text, which has to be in the file exactly once, and shows the change as in an editor,
//   + new text     one step of the recording. An empty new text deletes the line. Use it instead of sed.
//   + old text\nnew line   adds a new line under the old one, \n is written as two characters
//   @only text     the next command shows only lines with this regular expression, without repetition
//   @mark 2,6,9    highlights these lines of the last listed file, after the output of the next command.
//                  The file has to be listed by the first command on a clear screen.
//   @clear         clears the screen before the next command
//   @size 80x20    columns and rows
//
// Files .cs and .csproj listed by cat or grep have the same colours of the syntax as the code on the slides.
import { spawnSync } from 'node:child_process'
import { globSync, mkdtempSync, readFileSync, realpathSync, rmSync, writeFileSync } from 'node:fs'
import { tmpdir } from 'node:os'
import path from 'node:path'
import { codeToTokens } from 'shiki'

const prompt = '\x1b[1;32m>\x1b[0m '
const languages = { '.cs': 'csharp', '.csproj': 'xml' }
// The colour of the highlighted lines on the slides, see styles/main.css.
const mark = '\x1b[48;2;255;243;196m'
const removed = '\x1b[48;2;255;220;220m'
const added = '\x1b[48;2;214;245;214m'

function color(hex) {
  const [red, green, blue] = [1, 3, 5].map(start => Number.parseInt(hex.slice(start, start + 2), 16))
  return `\x1b[38;2;${red};${green};${blue}m`
}

// Colours a listing of a file, returns its lines. Line numbers of cat -n are grey.
async function highlight(file, output) {
  const lang = languages[path.extname(file)]
  if (!lang)
    return
  const lines = output.replace(/\r\n$/, '').split('\r\n')
    // Without colours of grep, they would be a part of the code.
    // eslint-disable-next-line no-control-regex
    .map(line => line.replace(/\x1b\[[0-9;]*[mK]/g, '').match(/^(\s*\d+\t)?(.*)$/))
  const { tokens } = await codeToTokens(lines.map(line => line[2]).join('\n'), { lang, theme: 'light-plus' })
  return lines.map((line, index) => (line[1] ? `${color('#8a94a6')}${line[1]}` : '')
    + tokens[index].map(token => color(token.color ?? '#000000') + token.content).join('') + '\x1b[39m')
}

for (const session of process.argv.slice(2).map(file => path.resolve(file))) {
  const work = realpathSync(mkdtempSync(path.join(tmpdir(), 'session-')))
  let [columns, rows] = [80, 20]
  let folder = work
  let only
  let clear = false
  let marked = []
  let listing
  let edit
  let commands = 0
  let used = 0
  let time = 0
  const events = []
  const add = (type, data, pause = 0) => {
    events.push([Number(time.toFixed(3)), type, data])
    time += pause
  }

  const run = (command) => {
    // The folder is remembered, so that cd works for the next command.
    const code = `stty cols ${columns} rows ${rows}; cd "${folder}" || exit 1; ${command}\ncode=$?; pwd > "${work}/.folder"; exit $code`
    let { stdout, status, error } = spawnSync('script', ['-qec', `bash -c '${code.replaceAll('\'', '\'\\\'\'')}'`, '/dev/null'], {
      encoding: 'utf8',
      stdio: ['ignore', 'pipe', 'inherit'],
      env: {
        ...process.env,
        SESSION: path.dirname(session),
        TERM: 'xterm-256color',
        COLORTERM: 'truecolor',
        LC_ALL: 'C.UTF-8',
        DOTNET_NOLOGO: '1',
        DOTNET_CLI_TELEMETRY_OPTOUT: '1',
        MSBUILDTERMINALLOGGER: 'off',
      },
    })
    if (error)
      throw error
    folder = readFileSync(path.join(work, '.folder'), 'utf8').trim()
    // An output without the end of the line, for example of curl, would share the line with the next prompt.
    stdout &&= stdout.replace(/([^\n])$/, '$1\r\n')
    // Without the keypad mode and byte order marks, the player does not need them. The summary of dotnet test is
    // without the name of the library, which only wraps the line.
    return { output: stdout.replaceAll(work, '~').replace(/ - \S+\.dll \(net[\d.]+\)/g, '').replace(/\S*\/sdk\/[\d.]+\//g, '').replace(/\x1b[=>]|\uFEFF|\x1b\[\?1[hl]/g, ''), status }
  }

  // One step: types the command and shows its output. A listing is an array of coloured lines.
  const play = (command, output, lines, line) => {
    add('m', command)
    if (clear) {
      add('o', `\x1b[2J\x1b[H${prompt}`, 0.2)
      commands = 0
      used = 0
      listing = undefined
    }
    // Rows of the screen: the command and its output, long lines are wrapped.
    // eslint-disable-next-line no-control-regex
    const plain = output.replace(/\x1b\[[0-9;?]*[A-Za-z]/g, '').replace(/\r\n$/, '')
    used += 1 + (plain ? plain.split('\r\n').reduce((sum, text) => sum + Math.max(1, Math.ceil(text.length / columns)), 0) : 0)
    if (lines) {
      output = `${lines.join('\r\n')}\r\n`
      if (commands === 0)
        listing = lines
    }
    commands++
    for (const character of command)
      add('o', character, 0.045)
    time += 0.3
    add('o', '\r\n', 0.6)
    add('o', output, 0.1)
    if (marked.length > 0) {
      if (!marked.every(number => listing?.[number - 1]))
        throw new Error(`No listed file with lines ${marked} for: ${line}`)
      if (used + 1 > rows)
        throw new Error(`The listing has scrolled away, ${used + 1} rows are needed for: ${line}`)
      // Saves the cursor, writes the lines again with a background and restores the cursor.
      // The listing starts on the second row, under the command.
      add('o', `\x1b7${marked.map(number => `\x1b[${number + 1};1H${mark}\x1b[2K${listing[number - 1]}`).join('')}\x1b[0m\x1b8`, 0.1)
      marked = []
    }
    add('o', prompt, 0.4)
    only = undefined
    clear = false
  }

  // Lines of a file with numbers and colours, the whole file is coloured so that the context is right.
  const list = (file, text) => highlight(file, text.replace(/^\uFEFF/, '').trimEnd().split(/\r?\n/)
    .map((content, index) => `${String(index + 1).padStart(6)}\t${content}\r\n`)
    .join(''))

  const caption = (file, text) => `# ${path.basename(file)}${text ? `: ${text}` : ''}`

  try {
    add('o', prompt, 0.5)
    for (const line of readFileSync(session, 'utf8').split('\n').map(text => text.trim())) {
      if (line === '' || line.startsWith('#')) {
        continue
      }
      else if (line.startsWith('@size ')) {
        [columns, rows] = line.slice(6).split('x').map(Number)
      }
      else if (line.startsWith('@only ')) {
        only = new RegExp(line.slice(6))
      }
      else if (line.startsWith('@mark ')) {
        marked = line.slice(6).split(',').map(Number)
      }
      else if (line === '@clear') {
        clear = true
      }
      else if (line.startsWith('! ')) {
        const { output, status } = run(line.slice(2))
        if (status !== 0)
          throw new Error(`${line}\n${output}`)
      }
      else if (line.startsWith('> ')) {
        const command = line.slice(2)
        let { output } = run(command)
        if (only)
          // eslint-disable-next-line no-control-regex
          output = [...new Map(output.split('\r\n').filter(text => only.test(text)).map(text => [text.replace(/\x1b\[[0-9;]*[A-Za-z]/g, '').trim(), text])).values()].map(text => `${text}\r\n`).join('')

        const file = /^(?:cat|grep)\s/.test(command) ? command : ''
        play(command, output, await highlight(file, output), line)
      }
      else if (line.startsWith('@show ')) {
        const [, pattern, from, to, text] = line.match(/^@show (\S+)(?: (\d+)-(\d+))?(?: (.+))?$/)
        const found = pattern.includes('*') ? globSync(pattern, { cwd: folder }) : [pattern]
        if (found.length !== 1)
          throw new Error(`${pattern} matches ${found.length} files, it has to be one`)
        const [file] = found
        const lines = await list(file, readFileSync(path.join(folder, file), 'utf8'))
        const part = from ? lines.slice(from - 1, to) : lines
        play(caption(file, text), part.join('\r\n'), part, line)
      }
      else if (line.startsWith('@edit ')) {
        const [, file, text] = line.match(/^@edit (\S+)(?: (.+))?$/)
        edit = { file, text }
      }
      else if (edit && line.startsWith('- ')) {
        edit.old = line.slice(2)
      }
      else if (edit?.old && /^\+(?: |$)/.test(line)) {
        const text = line.slice(2).replaceAll('\\n', '\n')
        const inserted = text.startsWith(`${edit.old}\n`) ? text.split('\n').length - 1 : 0
        const target = path.join(folder, edit.file)
        const before = readFileSync(target, 'utf8')
        const parts = before.split(edit.old)
        if (parts.length !== 2)
          throw new Error(`"${edit.old}" is ${parts.length - 1} times in ${edit.file}, it has to be there once`)
        const row = parts[0].split('\n').length - 1
        const after = line === '+'
          ? before.split('\n').filter((_, index) => index !== row).join('\n')
          : parts.join(text)
        writeFileSync(target, after)
        const old = await list(edit.file, before)
        const now = await list(edit.file, after)
        const sign = (content, character) => content.replace(/^((?:\x1b\[[0-9;]*m)?) (\s*\d+)/, `$1${character}$2`) // eslint-disable-line no-control-regex
        const diff = [
          ...(row > 0 ? [old[row - 1]] : []),
          ...(inserted ? [old[row]] : [`${removed}\x1b[2K${sign(old[row], '-')}\x1b[0m`]),
          ...(line === '+' ? [] : now.slice(inserted ? row + 1 : row, row + 1 + inserted).map(content => `${added}\x1b[2K${sign(content, '+')}\x1b[0m`)),
          ...(before.split('\n')[row + 1]?.trim() ? [inserted ? now[row + 1 + inserted] : old[row + 1]] : []),
        ]
        play(caption(edit.file, edit.text), diff.join('\r\n'), diff, line)
        edit = undefined
      }
      else {
        throw new Error(`Unknown line in ${session}: ${line}`)
      }
    }
  }
  finally {
    rmSync(work, { recursive: true, force: true })
  }

  const cast = session.replace(/\.session$/, '.cast')
  writeFileSync(cast, [{ version: 2, width: columns, height: rows }, ...events].map(event => `${JSON.stringify(event)}\n`).join(''))
  console.log(`${path.relative(process.cwd(), cast)}: ${events.filter(event => event[1] === 'm').length} steps, ${Math.round(time)} s`)
}
