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
//   @only text     the next command shows only lines with this regular expression, without repetition
//   @mark 2,6,9    highlights these lines of the last listed file, after the output of the next command.
//                  The file has to be listed by the first command on a clear screen.
//   @clear         clears the screen before the next command
//   @size 80x20    columns and rows
//
// Files .cs and .csproj listed by cat or grep have the same colours of the syntax as the code on the slides.
import { spawnSync } from 'node:child_process'
import { mkdtempSync, readFileSync, realpathSync, rmSync, writeFileSync } from 'node:fs'
import { tmpdir } from 'node:os'
import path from 'node:path'
import { codeToTokens } from 'shiki'

const prompt = '\x1b[1;32m>\x1b[0m '
const languages = { '.cs': 'csharp', '.csproj': 'xml' }
// The colour of the highlighted lines on the slides, see styles/main.css.
const mark = '\x1b[48;2;255;243;196m'

function color(hex) {
  const [red, green, blue] = [1, 3, 5].map(start => Number.parseInt(hex.slice(start, start + 2), 16))
  return `\x1b[38;2;${red};${green};${blue}m`
}

// Colours the output of cat and grep, returns its lines. Line numbers of cat -n are grey.
async function highlight(command, output) {
  const lang = /^(?:cat|grep)\s/.test(command) && languages[path.extname(command)]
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
    const { stdout, status, error } = spawnSync('script', ['-qec', `bash -c '${code.replaceAll('\'', '\'\\\'\'')}'`, '/dev/null'], {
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
    // Without the keypad mode and byte order marks, the player does not need them.
    return { output: stdout.replaceAll(work, '~').replace(/\S*\/sdk\/[\d.]+\//g, '').replace(/\x1b[=>]|\uFEFF|\x1b\[\?1[hl]/g, ''), status }
  }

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
        const lines = await highlight(command, output)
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
