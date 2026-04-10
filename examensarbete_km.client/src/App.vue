<script setup>
  import { useTheme } from 'vuetify'
  import { onMounted, ref } from 'vue'; 

  const theme = useTheme()
  function toggleTheme() {
    theme.global.name.value = theme.global.current.value.dark
      ? 'customLightTheme'
      : 'customDarkTheme'
  }

 



</script>

<template>
  <v-app>
    <v-app-bar elevation="1">
      <v-app-bar-title>BerryGO</v-app-bar-title>

      <v-spacer></v-spacer>
      <v-btn to="/" variant="text">Testsida</v-btn>
      <v-btn to="/home" variant="text">Hem</v-btn>

      <v-btn @click="toggleTheme"
             :icon="theme.global.current.value.dark ? 'fa-solid fa-sun' : 'fa-solid fa-moon'"
             title="Växla Ljus/Mörk">
      </v-btn>
    </v-app-bar>

    <v-main>
      <v-container>
        <router-view />
      </v-container>
    </v-main>
  </v-app>
</template>


