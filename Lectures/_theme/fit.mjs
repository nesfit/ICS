// Opens every slide of a built lecture in a browser and reports what does not fit or does not load.
// Used by build.mjs with --pdf, which already needs the browser.
import { createServer } from 'node:http'
import { existsSync, readFileSync, statSync } from 'node:fs'
import path from 'node:path'
import { load } from '@slidev/parser/fs'
import { chromium } from 'playwright-chromium'

const types = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.svg': 'image/svg+xml', '.webp': 'image/webp', '.png': 'image/png', '.jpg': 'image/jpeg', '.woff2': 'font/woff2' }

export async function checkFit(entry, directory, base, executablePath) {
  const server = createServer((request, response) => {
    const relative = decodeURIComponent(new URL(request.url, 'http://localhost').pathname).slice(base.length)
    const wanted = path.join(directory, relative)
    const file = existsSync(wanted) && statSync(wanted).isFile() ? wanted : path.join(directory, 'index.html')
    response.writeHead(200, { 'Content-Type': types[path.extname(file)] ?? 'application/octet-stream' })
    response.end(readFileSync(file))
  })
  await new Promise(resolve => server.listen(0, '127.0.0.1', resolve))
  const url = `http://127.0.0.1:${server.address().port}${base}`
  const browser = await chromium.launch({ executablePath })
  const problems = []

  try {
    const page = await browser.newPage({ viewport: { width: 1920, height: 1080 } })
    const slides = (await load({ userRoot: path.dirname(entry), roots: [] }, entry)).slides
    const total = slides.filter(slide => !slide.frontmatter.disabled).length
    for (let number = 1; number <= total; number++) {
      // A high number of clicks shows the last step, where the slide is usually the fullest.
      await page.goto(`${url}#/${number}?clicks=99`)
      await page.waitForSelector(`[data-slidev-no="${number}"] .slidev-layout`)
      await page.evaluate(() => document.fonts.ready)
      await page.waitForFunction(() => [...document.images].every(image => image.complete))
      // The player of a terminal recording changes its size after it loads.
      await page.waitForFunction(current => [...document.querySelectorAll(`[data-slidev-no="${current}"] .terminal`)].every((terminal) => {
        const parts = [...terminal.querySelectorAll('.ap-player, .ap-term pre, .ap-term svg')]
        return parts.length > 0 && parts.every(part => part.getBoundingClientRect().bottom <= terminal.getBoundingClientRect().bottom + 1)
      }), number, { timeout: 5000 }).catch(() => problems.push(`slide ${number}: the terminal recording did not load or does not fit`))

      const result = await page.evaluate((current) => {
        const slide = document.querySelector(`[data-slidev-no="${current}"] .slidev-layout`)
        const area = slide.getBoundingClientRect()
        const footer = document.querySelector('.ics-footer')?.getBoundingClientRect().top ?? area.bottom
        const found = []
        for (const element of slide.querySelectorAll('p, li, table, img, pre, .callout, .code-source, svg')) {
          const box = element.getBoundingClientRect()
          if (box.width === 0)
            continue
          if (box.bottom > footer + 1)
            found.push(`${element.tagName.toLowerCase()} is ${Math.round(box.bottom - footer)} px below the slide area`)
          if (box.right > area.right + 1)
            found.push(`${element.tagName.toLowerCase()} is wider than the slide`)
          if (element.tagName === 'IMG' && element.naturalWidth === 0)
            found.push(`image ${element.getAttribute('src')} did not load`)
          if (element.tagName === 'PRE' && element.scrollWidth > element.clientWidth + 1)
            found.push(`code is ${element.scrollWidth - element.clientWidth} px too wide`)
        }
        const text = slide.innerText
        if (text.includes('Unknown snippet'))
          found.push('unknown snippet')
        return { found, title: slide.querySelector('h1')?.innerText }
      }, number)

      problems.push(...new Set(result.found.map(problem => `slide ${number} "${result.title}": ${problem}`)))
    }
    console.log(`Checked ${total} slides, ${problems.length} problems.`)
  }
  finally {
    await browser.close()
    server.close()
  }
  return problems
}
