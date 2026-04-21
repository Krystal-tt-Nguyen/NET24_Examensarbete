<script setup lang="ts">
  import { ref } from 'vue'
  import BerryDialog from '../components/BerryDialog.vue'
  import BerryMap from '../components/BerryMap.vue';

/*  const isBerryDialogOpen = ref(false);*/

</script>

<template>
  <p>Testsida för karta</p>

  <!--Dialog för att registrera bärfynd-->
  <!--<v-btn @click="isBerryDialogOpen = true"
         prepend-icon="fa-solid fa-circle-plus"
         color="primary">
    Lägg till bärfynd
  </v-btn>-->
  <!--<BerryDialog v-model="isBerryDialogOpen"/>-->

  <v-container class="bg-surface-variant">
    <v-row>
      <v-col cols="12" md="5">lista</v-col>
      <v-col cols="12" md="7"><BerryMap></BerryMap></v-col>
    </v-row>
  </v-container>
</template>

<style scoped>

</style>
