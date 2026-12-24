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
//   @clear         clears the screen before the next command
//   @size 80x20    columns and rows
import { spawnSync } from 'node:child_process'
import { mkdtempSync, readFileSync, realpathSync, rmSync, writeFileSync } from 'node:fs'
import { tmpdir } from 'node:os'
import path from 'node:path'

const prompt = '\x1b[1;32m>\x1b[0m '

for (const session of process.argv.slice(2).map(file => path.resolve(file))) {
  const work = realpathSync(mkdtempSync(path.join(tmpdir(), 'session-')))
  let [columns, rows] = [80, 20]
  let folder = work
  let only
  let clear = false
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
    return { output: stdout.replaceAll(work, '~').replace(/\x1b[=>]|\uFEFF|\x1b\[\?1[hl]/g, ''), status }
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
          output = [...new Set(output.split('\r\n').filter(text => only.test(text)))].map(text => `${text}\r\n`).join('')

        add('m', command)
        if (clear)
          add('o', `\x1b[2J\x1b[H${prompt}`, 0.2)
        for (const character of command)
          add('o', character, 0.045)
        time += 0.3
        add('o', '\r\n', 0.6)
        add('o', output, 0.1)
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
