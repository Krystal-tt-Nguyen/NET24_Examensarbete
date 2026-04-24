<script setup lang="ts">
  import { ref } from 'vue'
  import BerryDialog from '../components/BerryDialog.vue'
  import BerryMapList from '../components/BerryMapList.vue'
  import BerryMap from '../components/BerryMap.vue';

</script>

<template>
  <v-container>
    <v-row>
      <v-col cols="12" md="5">lista</v-col>
      <v-col cols="12" md="7"><BerryMap></BerryMap></v-col>
    </v-row>
    <v-row>
      <v-col cols="12" md="12">
        <BerryMapList />
      </v-col>
    </v-row>
    
  </v-container>
</template>

<style scoped>

</style>
