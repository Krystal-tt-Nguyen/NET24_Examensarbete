<script setup lang="ts">
  import { onMounted } from 'vue';
  import Login from '../components/Login.vue'
  import HomeView from '../views/HomeView.vue'
  import { useUserStore } from '../stores/user.ts'

  const userStorage = useUserStore();

</script>


<template>
  <div id="app">
    <Login v-if="!userStorage.isLoggedIn"></Login>
    <HomeView v-else></HomeView>
  </div>
</template>
