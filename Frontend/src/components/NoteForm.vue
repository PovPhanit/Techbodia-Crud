<template>
  <div class="bg-white p-4 rounded shadow">
    <form @submit.prevent="submit" class="space-y-3">
      <input v-model="title" placeholder="Title" class="w-full p-2 border rounded" required />
      <textarea v-model="content" rows="6" placeholder="Content (optional)" class="w-full p-2 border rounded"></textarea>
      <div class="flex justify-end gap-2">
        <button type="button" v-if="onCancel" @click="onCancel" class="px-3 py-1 border rounded">Cancel</button>
        <button type="submit" class="px-3 py-1 bg-blue-600 text-white rounded">{{ edit ? 'Update' : 'Create' }}</button>
      </div>
    </form>
  </div>
</template>

<script setup lang="ts">
import { ref, watch, defineEmits, defineProps } from 'vue';
const emit = defineEmits(['save']);
const props = defineProps<{ existing?: any; onCancel?: () => void }>();

const title = ref(props.existing?.title ?? '');
const content = ref(props.existing?.content ?? '');
const edit = !!props.existing;

watch(() => props.existing, (v) => {
  title.value = v?.title ?? '';
  content.value = v?.content ?? '';
});

function submit() {
  if (!title.value.trim()) return alert('Title is required');
  emit('save', { id: props.existing?.id, title: title.value.trim(), content: content.value });
  if (!edit) {
    title.value = '';
    content.value = '';
  }
}
</script>
