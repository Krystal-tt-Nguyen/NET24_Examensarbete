<script setup lang="ts">
  import { useTheme } from 'vuetify'
  import { computed, ref } from 'vue';
  import { useRouter } from 'vue-router';

  import logoLight from '@/components/icons/berrygoLight.png'
  import logoDark from '@/components/icons/berrygoDark.png'

  const theme = useTheme();
  const isDark = computed({
    get: () => theme.global.current.value.dark,
    set: (newvalue) => {
      theme.global.name.value = newvalue ? 'customDarkTheme' : 'customLightTheme'
    }
  })

  const router = useRouter();
  const isLoggedIn = ref(false);

  const loginoutText = computed(() => isLoggedIn.value == true ? 'Logga ut' : 'Logga in');

  const loginOut = () => {
    if (isLoggedIn.value) {
      isLoggedIn.value = false
      router.push('/');
    } else {
      isLoggedIn.value = true;
      router.push('/hem');
    }
  }

  const logoSrc = computed(() => {
  return theme.global.current.value.dark 
    ? logoDark 
    : logoLight
  })

</script>

<template>
  <v-app-bar elevation="1" class="px-3" :height="80">
    <v-app-bar-title class="font-weight-bold">
      <router-link to="/">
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
      <v-btn to="/hem" variant="text" class="mx-1">Hem</v-btn>
      <v-btn to="/karta" variant="text" class="mx-1">Karta</v-btn>
      <v-btn variant="text" class="mx-1" @click="loginOut">{{loginoutText}}</v-btn>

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
