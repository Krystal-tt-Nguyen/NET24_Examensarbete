<script setup lang="ts">
  import { ref } from 'vue'
  import BerryDialog from '../components/BerryDialog.vue'
  import BerryMapList from '../components/BerryMapList.vue'

  const isBerryDialogOpen = ref(false);

</script>

<template>
  <p>Testsida för karta</p>

  <!--Dialog för att registrera bärfynd-->
  <v-btn @click="isBerryDialogOpen = true"
         prepend-icon="fa-solid fa-circle-plus"
         color="primary">
    Lägg till bärfynd
  </v-btn>
  <BerryDialog v-model="isBerryDialogOpen"/>
 
  <BerryMapList/>

</template>
