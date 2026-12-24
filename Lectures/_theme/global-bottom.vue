<script setup lang="ts">
import { computed } from 'vue'
import { useNav } from '@slidev/client'

const { currentLayout, currentPage, currentSlideRoute, total } = useNav()
const hidden = computed(() => ['cover', 'section'].includes(currentLayout.value))

// Cue for the lecturer from the slide frontmatter, for example `demo: open RecipeService.cs`.
const demo = computed(() => currentSlideRoute.value?.meta?.slide?.frontmatter?.demo as string | undefined)
</script>

<template>
  <footer v-if="!hidden" class="ics-footer">
    <span>{{ $slidev.configs.footer ?? $slidev.configs.title }}</span>
    <span class="ics-footer-right">
      <span v-if="demo" class="ics-demo">Demo: {{ demo }}</span>
      <span>{{ currentPage }} / {{ total }}</span>
    </span>
  </footer>
</template>
