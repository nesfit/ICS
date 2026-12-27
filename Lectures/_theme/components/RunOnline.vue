<script setup lang="ts">
// A link that opens a small program in .NET Lab (https://lab.razor.fyi), where students can run and change it.
// .NET Lab keeps the whole program in the address: a protobuf message, compressed by deflate, in base64url.
import { computed } from 'vue'

const props = defineProps<{ code: string }>()

const utf8 = (text: string) => [...new TextEncoder().encode(text)]

function field(number: number, content: number[]) {
  const length = []
  for (let rest = content.length; ; rest >>= 7) {
    length.push(rest > 127 ? (rest & 127) | 128 : rest)
    if (rest <= 127)
      break
  }
  return [(number << 3) | 2, ...length, ...content]
}

// One block without compression. The programs are short, so we do not need a library.
function deflate(data: number[]) {
  const size = [data.length & 255, data.length >> 8]
  return [1, ...size, ...size.map(part => part ^ 255), ...data]
}

const url = computed(() => {
  const file = [...field(1, utf8('Program.cs')), ...field(2, utf8(props.code))]
  const state = [...field(1, file), ...field(9, utf8('run'))]
  const base64 = btoa(String.fromCharCode(...deflate(state)))
  return `https://lab.razor.fyi/#${base64.replaceAll('+', '-').replaceAll('/', '_').replaceAll('=', '')}`
})
</script>

<template>
  <a :href="url" target="_blank" class="run-online">▶ Run it in the browser</a>
</template>
