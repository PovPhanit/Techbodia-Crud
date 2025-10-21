import { createRouter, createWebHistory } from 'vue-router';
import Login from '@pages/Login.vue';
import Register from '@pages/Register.vue';
import NotesPage from '@pages/NotesPage.vue';
import { useAuthStore } from '@stores/authStore';

const routes = [
  { path: '/', redirect: '/notes' },
  { path: '/login', component: Login },
  { path: '/register', component: Register },
  {
    path: '/notes',
    component: NotesPage,
    meta: { requiresAuth: true }
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

router.beforeEach((to, from, next) => {
  const auth = useAuthStore();
  const token = auth.token;
  if (to.meta.requiresAuth && !token) {
    next('/login');
  } else {
    next();
  }
});

export default router;
