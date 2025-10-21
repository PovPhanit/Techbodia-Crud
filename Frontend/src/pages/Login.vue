<template>
  <div class="min-h-screen flex items-center justify-center p-4">
    <div class="w-full max-w-md bg-white rounded shadow p-6">
      <h2 class="text-2xl font-bold mb-4">Login</h2>
      <form @submit.prevent="doLogin" class="space-y-3">
        <input v-model="username" placeholder="Username" class="w-full p-2 border rounded" required />
        <input v-model="password" type="password" placeholder="Password" class="w-full p-2 border rounded" required />
        <button class="w-full py-2 bg-blue-600 text-white rounded">Login</button>
      </form>
      <p class="mt-3 text-sm">Don't have account? <router-link to="/register" class="text-blue-600">Register</router-link></p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import { useAuthStore } from '@stores/authStore';
import { useRouter } from 'vue-router';

const username = ref('');
const password = ref('');
const auth = useAuthStore();
const router = useRouter();

async function doLogin() {
  try {
    await auth.login(username.value, password.value);
    router.push('/notes');
  } catch (err: any) {
    console.error(err);
    alert(err?.response?.data?.message ?? 'Login failed');
  }
}
</script>
