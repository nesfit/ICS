<script setup lang="ts">
// Plays a recording of the terminal made by Lectures/_theme/record.mjs. One click of the slide plays one command.
// The slide needs `clicks: <number of commands>`. The PDF contains the whole session as text.
import { onSlideEnter, onSlideLeave, useNav, useSlideContext } from '@slidev/client'
import { computed, onUnmounted, ref, watch } from 'vue'
import 'asciinema-player/dist/bundle/asciinema-player.css'

const props = defineProps<{ cast: string }>()

const { isPrintMode } = useNav()
const { $clicks } = useSlideContext()
const element = ref<HTMLElement>()
let player: any
let active = false

const transcript = computed(() => props.cast.trim().split('\n').slice(1)
  .map(line => JSON.parse(line))
  .filter(event => event[1] === 'o')
  .map(event => event[2])
  .join('')
  // Highlighted lines are written for the second time, between saving and restoring the cursor.
  .replace(/\x1B7.*?\x1B8/gs, '')
  .replace(/\x1B\[1;32m>\x1B\[0m \x1B\[2J\x1B\[H/g, '')
  .replace(/\x1B\[[0-9;?]*[A-Za-ln-z]/g, '')
  .replace(/\r/g, '')
  .replace(/\n\x1B\[1;32m>\x1B\[0m $/, ''))

const plain = computed(() => transcript.value.replace(/\x1B\[[0-9;]*m/g, ''))

// The transcript keeps only the colours of the text.
const parts = computed(() => {
  let style: Record<string, string> = {}
  return transcript.value.split(/(\x1B\[[0-9;]*m)/).flatMap((text) => {
    const code = text.match(/^\x1B\[([0-9;]*)m$/)?.[1]
    if (code === undefined)
      return text ? [{ text, style }] : []
    const rgb = code.match(/38;2;(\d+);(\d+);(\d+)/)
    const basic = code.match(/(?:^|;)[39]([0-7])(?:;1)?$/)
    if (rgb)
      style = { color: `rgb(${rgb.slice(1).join(',')})` }
    else if (basic)
      style = { color: `var(--term-color-${basic[1]})` }
    else if (['', '0', '39', '39;49'].includes(code))
      style = {}
    return []
  })
})

// A long session gets smaller letters, so that it fits on the page. A page has about 115 characters in a line.
const fontSize = computed(() => {
  const lines = plain.value.split('\n').reduce((sum, line) => sum + Math.max(1, Math.ceil(line.length / 115)), 0)
  return `${Math.min(12, 345 / lines / 1.25)}px`
})

async function show(step: number) {
  if (!player)
    return
  await player.pause()
  if (step === 0)
    return player.seek(0.3)
  await player.seek({ marker: step - 1 })
  return player.play()
}

async function open() {
  active = true
  if (isPrintMode.value || player || !element.value)
    return
  const { create } = await import('asciinema-player')
  // The player measures the letters when it is created.
  await document.fonts.load('16px "JetBrains Mono Variable"')
  // The slide could be left, or entered again, in the meantime.
  if (!active || player || !element.value)
    return
  const { width, height } = JSON.parse(props.cast.slice(0, props.cast.indexOf('\n')))
  const created = player = create({ data: props.cast }, element.value, {
    // Without the size the player first draws itself for 80x24.
    cols: width,
    rows: height,
    controls: true,
    fit: 'both',
    pauseOnMarkers: true,
    poster: 'npt:0.1',
    preload: true,
    theme: 'ics',
    terminalFontFamily: '"JetBrains Mono Variable", monospace',
  })
  // The player loses the first output when it only seeks forward, so the prompt would be missing. Going back restores it.
  await created.seek('100%')
  await created.seek(0.3)
  if (player === created && $clicks.value > 0)
    await show($clicks.value)
}

// The player draws every line separately, so the browser would copy them without line ends and with padding.
// The prompt is left out, so that a command can be pasted directly.
function copy(event: ClipboardEvent) {
  const selection = getSelection()
  if (!selection?.rangeCount || selection.isCollapsed)
    return
  const selected = selection.getRangeAt(0)
  const lines = [...element.value!.querySelectorAll('.ap-row')].filter(row => selected.intersectsNode(row)).map((row) => {
    const part = document.createRange()
    part.selectNodeContents(row)
    if (selected.compareBoundaryPoints(Range.START_TO_START, part) > 0)
      part.setStart(selected.startContainer, selected.startOffset)
    if (selected.compareBoundaryPoints(Range.END_TO_END, part) < 0)
      part.setEnd(selected.endContainer, selected.endOffset)
    return part.toString().trimEnd().replace(/^> ?/, '')
  })
  event.clipboardData?.setData('text/plain', lines.join('\n').trimEnd())
  event.preventDefault()
}

// After the mouse is used in the player, the keys have to control the slides again.
function returnKeys() {
  setTimeout(() => {
    if (!document.fullscreenElement && element.value?.contains(document.activeElement))
      (document.activeElement as HTMLElement).blur()
  })
}

function close() {
  active = false
  player?.dispose()
  player = undefined
}

// The player rejects a running command when the slide is left.
function ignoreAfterClose(error: unknown) {
  if (active)
    throw error
}

onSlideEnter(() => open().catch(ignoreAfterClose))
onSlideLeave(close)
onUnmounted(close)
watch($clicks, step => show(step).catch(ignoreAfterClose))
</script>

<template>
  <pre v-if="isPrintMode" class="terminal-transcript asciinema-player-theme-ics" :style="{ fontSize }"><span v-for="(part, index) in parts" :key="index" :style="part.style">{{ part.text }}</span></pre>
  <div v-else ref="element" class="terminal" @copy="copy" @pointerup="returnKeys" @click="returnKeys" />
</template>
