<script setup lang="ts">
  import { ref, onMounted } from 'vue';
  import BerryGuide from '../components/BerryGuide.vue';
  //import BerryList from '../components/BerryList.vue';

</script>

<template>
  <v-container>
    <v-card variant="outlined"
            class="mb-6 pa-4">
      <h2 class="berry-title text-secondary">Mina bärfynd</h2>

      <BerryGuide class="berry-legend mt-2 mb-4" />

      <!--<BerryList/>-->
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
