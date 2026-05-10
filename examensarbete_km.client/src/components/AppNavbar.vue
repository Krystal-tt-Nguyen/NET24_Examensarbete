<script setup lang="ts">
  import { useTheme } from 'vuetify'
  import { computed, onMounted, ref } from 'vue';
  import { useRouter } from 'vue-router';

  import logoLight from '@/components/icons/berrygoLight.png'
  import logoDark from '@/components/icons/berrygoDark.png'
  import { useUserStore } from '@/stores/user.ts';
  import { storeToRefs } from 'pinia';
  import { watch } from 'vue';

  const theme = useTheme();
  const isDark = computed({
    get: () => theme.global.current.value.dark,
    set: (newvalue) => {
      theme.global.name.value = newvalue ? 'customDarkTheme' : 'customLightTheme'
    }
  })

  const router = useRouter();
  const userStore = useUserStore();
  const { isLoggedIn } = storeToRefs(userStore);
  const { login, logout } = userStore;
  const logoRoute = computed(() => isLoggedIn.value ? '/hem' : '/');
  const loginoutText = computed(() => isLoggedIn.value == true ? 'Logga ut' : 'Logga in');

  const logoSrc = computed(() => {
  return theme.global.current.value.dark 
    ? logoDark 
    : logoLight
  })

</script>

<template>
  <v-app-bar elevation="1" class="px-3" :height="80">
    <v-app-bar-title class="font-weight-bold">
      <router-link :to="logoRoute">
        <v-img :src="logoSrc"
               alt="BerryGO Logo"
               max-height="80"
               max-width="80"
               contain
               class="logo-image">
        </v-img>
      </router-link>
    </v-app-bar-title>

    <v-spacer></v-spacer>

    <div class="d-flex align-center">
      <v-btn v-if="isLoggedIn" to="/hem" variant="text" class="mx-1">Hem</v-btn>
      <v-btn v-if="isLoggedIn" to="/karta" variant="text" class="mx-1">Karta</v-btn>
      <v-btn v-if="isLoggedIn" @click="logout" variant="text" class="mx-1">{{loginoutText}}</v-btn>

      <v-switch v-model="isDark"
                :true-icon="'fa-solid fa-moon'"
                :false-icon="'fa-solid fa-sun'"
                color="primary"
                inset
                hide-details
                class="mx-1">
      </v-switch>
    </div>
  </v-app-bar>
</template>

<style scoped>
  .logo-image {
    border-radius: 3px;
  }
</style>
