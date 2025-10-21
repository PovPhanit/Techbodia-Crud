<template>
  <div class="max-w-6xl mx-auto p-4">
    <div class="flex flex-col sm:flex-row justify-between sm:items-center gap-3 mb-4">
      <h1 class="text-2xl font-bold text-center sm:text-left">My Notes</h1>

      <div class="flex flex-wrap justify-center sm:justify-end items-center gap-2">
        <input 
          v-model="store.search" 
          @keyup="store.fetch" 
          placeholder="Search..."
          class="p-2 border rounded w-full sm:w-auto sm:min-w-[150px]"
        />

        <select 
          v-model="store.sortBy" 
          @change="store.fetch" 
          class="p-2 border rounded w-full sm:w-auto"
        >
          <option value="createdAt">Created</option>
          <option value="updatedAt">Updated</option>
          <option value="title">Title</option>
        </select>

        <button 
          @click="store.toggleDesc" 
          class="px-3 py-1 border rounded w-full sm:w-auto"
        >
          {{ store.desc ? 'Desc' : 'Asc' }}
        </button>

        <button 
          @click="openNew" 
          class="px-3 py-1 bg-blue-600 text-white rounded w-full sm:w-auto"
        >
          New
        </button>

        <button 
          @click="logout" 
          class="px-3 py-1 border rounded w-full sm:w-auto"
        >
          Logout
        </button>
      </div>
    </div>

    <div class="mb-4">
      <NoteForm v-if="!editing" @save="createNote" />
      <div v-else class="bg-gray-50 p-3 rounded-lg">
        <h2 class="mb-2 font-semibold text-lg">Edit Note</h2>
        <NoteForm :existing="editing" :onCancel="cancelEdit" @save="saveEdit" />
      </div>
    </div>


    <div v-if="store.loading" class="text-center py-8 text-gray-500">Loading...</div>


    <NoteList :notes="store.notes" @edit="startEdit" @delete="confirmDelete" />


    <div class="flex flex-col sm:flex-row justify-between items-center gap-3 mt-6 text-sm sm:text-base">
      <div class="text-center sm:text-left">
        Showing <span class="font-semibold">{{ store.notes.length }}</span> of 
        <span class="font-semibold">{{ store.total }}</span> notes
      </div>

      <div class="flex gap-2">
        <button 
          @click="store.prevPage" 
          :disabled="store.page === 0"
          class="px-3 py-1 border rounded disabled:opacity-50"
        >
          Prev
        </button>
        <button 
          @click="store.nextPage" 
          :disabled="(store.page + 1) * store.pageSize >= store.total"
          class="px-3 py-1 border rounded disabled:opacity-50"
        >
          Next
        </button>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useNotesStore } from '@stores/noteStore';
import { useAuthStore } from '@stores/authStore';
import NoteForm from '@components/NoteForm.vue';
import NoteList from '@components/NoteList.vue';

const store = useNotesStore();
const auth = useAuthStore();
const editing = ref<any | null>(null);

onMounted(() => store.fetch());

function openNew() {
  editing.value = null;
}

async function createNote(payload: any) {
  await store.create(payload);
}

function startEdit(note: any) {
  editing.value = note;
}

function cancelEdit() {
  editing.value = null;
}

async function saveEdit(payload: any) {
  if (!editing.value) return;
  await store.update(editing.value.id, payload);
  editing.value = null;
}

async function confirmDelete(id: string) {
  if (!confirm('Delete this note?')) return;
  await store.remove(id);
}

function logout() {
  auth.logout();
}
</script>
