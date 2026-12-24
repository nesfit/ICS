<script setup lang="ts">
defineProps({
  kicker: { type: String, default: '' },
})
</script>

<template>
  <div class="slidev-layout section ics-section">
    <div>
      <div v-if="kicker" class="ics-kicker">{{ kicker }}</div>
      <slot />
    </div>
  </div>
</template>
