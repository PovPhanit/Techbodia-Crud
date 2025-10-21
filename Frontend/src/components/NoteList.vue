<template>
  <div class="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
    <NoteCard
      v-for="n in notes"
      :key="n.id"
      :note="n"
      @edit="$emit('edit', $event)"
      @delete="$emit('delete', $event)"
    />
  </div>
</template>

<script setup lang="ts">
import NoteCard from '@components/NoteCard.vue';
import { defineProps } from 'vue';
defineProps<{ notes: any[] }>();
</script>
