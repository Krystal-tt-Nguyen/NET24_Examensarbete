<script setup lang="ts">
  import { ref, nextTick } from 'vue'
  import BerryDialog from '../components/BerryDialog.vue'
  import BerryMapList from '../components/BerryMapList.vue'
  import BerryMap from '../components/BerryMap.vue';
  import type { BerryLocationDto } from '../api';

  const selectedLocation = ref<BerryLocationDto | null>(null);
  const berryLocationIdToDelete = ref<number | null>(null);
  const newBerryLocation = ref<BerryLocationDto | null>(null);
  const updatedBerryLocation = ref<BerryLocationDto | null>(null)

  const handleUpdateBerryLocation = (updatedBL: BerryLocationDto) => {
    updatedBerryLocation.value = updatedBL;
  }

  const handleAddToList = (location: BerryLocationDto) => {
    newBerryLocation.value = location;
  }

  const handleZoom = (location: BerryLocationDto) => {
    if (selectedLocation.value?.berryTypeId === location.berryTypeId) {
      selectedLocation.value = null
    }
    else {
      selectedLocation.value = location;
    }
  }

  const handleDelete = (id: number) => {
    berryLocationIdToDelete.value = id;
    setTimeout(() => {
      berryLocationIdToDelete.value = null;
    }, 100);
  }

</script>

<template>
  <v-container fluid>
    <v-row>
      <v-col cols="12" md="6">
        <BerryMap :targetZoomLocation="selectedLocation"
                  :berryLocationIdToDelete="berryLocationIdToDelete"
                  :updatedBerryLocation="updatedBerryLocation"
                  @addToList="handleAddToList"/>
      </v-col>
      <v-col cols="12" md="6">
        <BerryMapList @zoomTo="handleZoom"
                      @berryLocationIdToDelete="handleDelete"
                      @updatedBerryLocation="handleUpdateBerryLocation"
                      :newBerryLocation="newBerryLocation"/>
      </v-col>
    </v-row>
  </v-container>
</template>

<style scoped>
</style>
