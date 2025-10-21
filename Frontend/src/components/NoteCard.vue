<template>
  <div class="bg-white p-4 rounded shadow">
    <div class="flex justify-between items-start gap-4">
      <div>
        <h3 class="font-semibold text-lg">{{ note.title }}</h3>
        <p class="text-sm text-gray-500">Created: {{ format(note.createdAt) }}</p>
        <p v-if="note.updatedAt" class="text-sm text-gray-400">Updated: {{ format(note.updatedAt) }}</p>
      </div>
      <div class="flex flex-col gap-2">
        <button @click="$emit('edit', note)" class="px-3 py-1 border rounded text-sm">Edit</button>
        <button @click="$emit('delete', note.id)" class="px-3 py-1 border rounded text-sm text-red-600">Delete</button>
      </div>
    </div>
    <div class="mt-3 text-gray-700" v-if="note.content">{{ note.content }}</div>
  </div>
</template>

<script setup lang="ts">
import { defineProps } from 'vue';
const props = defineProps<{ note: any }>();
const format = (d: string) => new Date(d).toLocaleString();
</script>
