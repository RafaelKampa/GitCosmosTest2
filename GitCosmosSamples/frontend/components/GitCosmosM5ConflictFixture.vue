<script setup lang="ts">
import { computed, ref } from 'vue';

const conflictAnchor = ref('M5_BASELINE');
const title = ref('Milestone 5 fixture');
const completed = ref(2);
const total = ref(5);
const progress = computed(() => total.value === 0 ? 0 : Math.round(completed.value / total.value * 100));

function updateTitle(value: string) {
  title.value = value.trim() || 'Milestone 5 fixture';
}
</script>

<template>
  <section class="m5-fixture">
    <h2>{{ title }}</h2>
    <p class="status">{{ conflictAnchor }}</p>
    <progress :value="completed" :max="total" />
    <output>{{ progress }}%</output>
    <button type="button" @click="updateTitle('M5 fixture edited')">Rename fixture</button>
  </section>
</template>

<style scoped>
.m5-fixture { display: grid; gap: 0.75rem; max-width: 32rem; }
.status { color: #475569; }
</style>