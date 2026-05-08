
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router';

const router = useRouter();

export const useUserStore = defineStore('user', () => {
  const username = ref(localStorage.getItem('username') || '');
  const token = ref(localStorage.getItem('user_token') || '');

  const isLoggedIn = computed(() => token.value ? true : false);

  const logout = async () => {
    username.value = '';
    token.value = '';

    localStorage.removeItem('username');
    localStorage.removeItem('user_token');

    await router.replace('/');
  }

  return { username, token, isLoggedIn, logout };
});
