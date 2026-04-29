<script setup lang="ts">
  import { ref } from 'vue'
  import BerryDialog from '../components/BerryDialog.vue'
  import BerryMapList from '../components/BerryMapList.vue'
  import BerryMap from '../components/BerryMap.vue';
  import type { BerryLocationDto } from '../api';

  const selectedLocation = ref<BerryLocationDto | null>(null);

  const handleZoom = (location: BerryLocationDto) => {
    if (selectedLocation.value?.berryTypeId === location.berryTypeId) {
      selectedLocation.value = null
    }
    else {
      selectedLocation.value = location;
    }
  }

</script>

<template>
  <v-container fluid>
    <v-row>
      <v-col cols="12" md="6">
        <BerryMap :targetZoomLocation="selectedLocation"/>
      </v-col>  
      <v-col cols="12" md="6">
        <BerryMapList @zoomTo="handleZoom" />
      </v-col>
    </v-row>    
  </v-container>
</template>

<style scoped>

</style>
