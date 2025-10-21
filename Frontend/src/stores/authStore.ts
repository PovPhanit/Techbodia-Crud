import { defineStore } from 'pinia';
import api from '@api/api';
import router from '@router/index';

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('token') as string | null,
    expiresAt: localStorage.getItem('expiresAt') as string | null,
    username: localStorage.getItem('username') as string | null
  }),
  actions: {
    async register(username: string, password: string) {
      const res = await api.post('/auth/register', { username, password });
      this.setAuth(res.data);
    },
    async login(username: string, password: string) {
      const res = await api.post('/auth/login', { username, password });
      console.log(res)
      this.setAuth(res.data);
    },
    logout() {
      this.token = null;
      this.expiresAt = null;
      this.username = null;
      localStorage.removeItem('token');
      localStorage.removeItem('expiresAt');
      localStorage.removeItem('username');
      router.push('/login');
    },
    setAuth(payload: { token: string; expiresAt: string; }) {
      this.token = payload.token;
      this.expiresAt = payload.expiresAt;
      localStorage.setItem('token', payload.token);
      localStorage.setItem('expiresAt', payload.expiresAt);
    }
  }
});
