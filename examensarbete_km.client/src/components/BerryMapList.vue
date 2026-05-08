<script setup lang="ts">
  import { ref, onMounted } from 'vue';
  import BerryGuide from '../components/BerryGuide.vue';
  import BerryList from '../components/BerryList.vue';
  import type { BerryLocationDto } from '../api';

  const showBerryGuide = ref(false);

  const emit = defineEmits<{
    zoomTo: []
    berryLocationIdToDelete: [berryLocationId: number]
    updatedBerryLocation: [updatedBerryLocation: BerryLocationDto]
  }>()

  const prop = defineProps<{

    newBerryLocation: BerryLocationDto | null
  }>()


</script>

<template>
  <v-container>
    <!--Berry Guide-->
    <v-row no-gutters>
      <v-expand-x-transition>
        <BerryGuide v-show="showBerryGuide"
                    class="berry-legend mb-0" />
      </v-expand-x-transition>

      <v-btn @click="showBerryGuide = !showBerryGuide"
             :icon="showBerryGuide ? 'fa-solid fa-angle-right' : 'fa-solid fa-circle-question'"
             size="x-small"
             variant="text"
             color="info">
      </v-btn>
    </v-row>

    <!--Berry List-->
    <v-row>
      <v-col cols="12">
        <BerryList @zoomTo="$emit('zoomTo', $event)"
                   @berryLocationIdToDelete="emit('berryLocationIdToDelete', $event)"
                   @updatedBerryLocation="emit('updatedBerryLocation', $event)"
                   :newBerryLocation="prop.newBerryLocation" />
      </v-col>
    </v-row>
  </v-container>
</template>

<style scoped>
  .berry-legend {
    max-width: 90%;
  }
</style>
