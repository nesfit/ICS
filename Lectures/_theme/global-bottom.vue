<script setup lang="ts">
import { computed } from 'vue'
import { useNav } from '@slidev/client'

const { clicks, clicksTotal, currentLayout, currentPage, currentSlideRoute, isPrintMode, total } = useNav()
const hidden = computed(() => ['cover', 'section'].includes(currentLayout.value))

// Cue for the lecturer from the slide frontmatter, for example `demo: open RecipeService.cs`.
const demo = computed(() => currentSlideRoute.value?.meta?.slide?.frontmatter?.demo as string | undefined)

// One dot for every click on this slide. All dots full: the next click leaves the slide.
const showClicks = computed(() => !isPrintMode.value && clicksTotal.value > 0)
</script>

<template>
  <footer v-if="!hidden" class="ics-footer">
    <span>{{ $slidev.configs.footer ?? $slidev.configs.title }}</span>
    <span class="ics-footer-right">
      <span v-if="demo" class="ics-demo">Demo: {{ demo }}</span>
      <span v-if="showClicks" class="ics-clicks" :title="`Click ${clicks} of ${clicksTotal}`">
        <i v-for="n in clicksTotal" :key="n" :class="{ done: n <= clicks }" />
      </span>
      <span>{{ currentPage }} / {{ total }}</span>
    </span>
  </footer>
</template>
