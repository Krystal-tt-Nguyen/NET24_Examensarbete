<script setup lang="ts">
  import { ref, onMounted } from 'vue'
  import { api } from '../api/api-client.ts';
  import type { ApiError } from '../api/index.ts';
  import type { BerryTypeDto } from '../api/models/BerryTypeDto.ts';

  const berryTypes = ref<BerryTypeDto[]>([]);

  const fetchBerryTypes = async () => {
    try {
      const response = await api.Berry.getApiBerryGetBerryTypes();
      if (response.length > 0) {
        berryTypes.value = response;
      }
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? 'Oväntat fel uppstod vid hämtning av bärtyper.';
      console.log(errorMessage);
    }
  };

  onMounted(() => {
    fetchBerryTypes();
  });
</script>

<template>
  <v-card color="surface"
          class="rounded-lg overflow-hidden">

    <v-card-title class="text-secondary legend-title">Legend</v-card-title>

    <v-list lines="one">
      <v-row no-gutters>
        <v-col v-for="berry in berryTypes"
               :key="berry.name"
               cols="6">

          <v-list-item>
            <template #prepend>
              <v-avatar size="12" :color="berry.colorCode" class="mr-2"></v-avatar>
            </template>

            <v-list-item-title class="text-title-small">
              {{ berry.name }}
            </v-list-item-title>
          </v-list-item>
        </v-col>
      </v-row>
    </v-list>

  </v-card>
</template>

<style>
  .legend-title {
    min-height: 40px;
    opacity: 0.9;
    font-weight: 600;
  }
</style>
