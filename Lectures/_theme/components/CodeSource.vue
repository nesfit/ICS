<script setup lang="ts">
// Shows where a snippet comes from. The data are written by Lectures/_snippets/snippets.cs.
import { computed } from 'vue'
import lock from '../../_snippets/lock.json'

const props = defineProps<{ name: string }>()

const source = computed(() => (lock.imports as Record<string, any>)[props.name] ?? (lock.shortened as Record<string, any>)[props.name])
const file = computed(() => source.value?.path.split('/').pop())
const version = computed(() => source.value?.path.split('/')[0])
const url = computed(() => lock.linkToSource
  ? `${lock.repository}/blob/${lock.commit}/${source.value.path}#L${source.value.startLine}-L${source.value.endLine}`
  : undefined)
</script>

<template>
  <div class="code-source">
    <a v-if="source && url" :href="url" target="_blank">{{ version }} · {{ file }}:{{ source.startLine }}</a>
    <span v-else-if="source">{{ version }} · {{ file }}:{{ source.startLine }}</span>
    <strong v-else>Unknown snippet: {{ name }}</strong>
    <slot />
  </div>
</template>
