
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import router from '@/router'

interface LoginResponse {
  token: string;
  username: string;
}

export const useUserStore = defineStore('user', () => {
  const username = ref(localStorage.getItem('username') || '');
  const token = ref(localStorage.getItem('user_token') || '');

  const isLoggedIn = computed(() => token.value ? true : false);


  const login = (response: LoginResponse) => {
    localStorage.setItem('username', response.username);
    localStorage.setItem('user_token', response.token);

    username.value = response.username;
    token.value = response.token;
  }

  const logout = async () => {
    username.value = '';
    token.value = '';

    localStorage.removeItem('username');
    localStorage.removeItem('user_token');

    await router.replace('/');
  }

  return { username, token, isLoggedIn, login, logout };
});
