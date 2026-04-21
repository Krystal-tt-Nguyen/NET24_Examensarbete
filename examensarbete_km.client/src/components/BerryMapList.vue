<script setup lang="ts">
  import { ref, onMounted } from 'vue';
  import BerryGuide from '../components/BerryGuide.vue';
  import BerryList from '../components/BerryList.vue';

  const showBerryGuide = ref(false);

</script>

<template>
  <v-container>
    <v-card variant="outlined"
            class="bg-surface-bright mb-6 pa-4">
      <h2 class="berry-title text-secondary">Mina bärfynd</h2>

      <!--Berry Guide-->
      <v-row class="justify-end">
        <v-expand-transition>
          <BerryGuide v-show="showBerryGuide"
                      class="berry-legend mb-2" />
        </v-expand-transition>

        <v-btn @click="showBerryGuide = !showBerryGuide"
               :icon="showBerryGuide ? 'fa-solid fa-angle-up' : 'fa-solid fa-circle-question'"
               size="small"
               variant="text"
               color="info">
        </v-btn>
      </v-row>

      <!--Berry List-->
      <v-row>
        <v-col cols="12">
          <BerryList />
        </v-col>
      </v-row>

    </v-card>
  </v-container>
</template>

<style scoped>
  .berry-title {
    min-height: 40px;
    opacity: 0.9;
    font-weight: 600;
  }

  .berry-legend {
    max-width: 420px;
  }
</style>
