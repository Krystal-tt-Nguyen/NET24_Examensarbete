<script setup lang="ts">
  import { ref, onMounted, computed } from 'vue';
  import { api } from '../api/api-client.ts';
  import type { ApiError } from '../api/index.ts';
  import type { BerryLocationDto } from '../api/models/BerryLocationDto.ts';
  import type { BerryTypeDto } from '../api/models/BerryTypeDto.ts';
  import type { BerryQuantityDto } from '../api/models/BerryQuantityDto.ts';

  const testData = ref([
    { id: 1, name: 'Skogsgläntan', berryType: 'Blåbär', color: 'blue', quantity: 'mycket', description: 'test KN' },
    { id: 2, name: 'Stigen vid sjön', berryType: 'Lingon', color: 'red', quantity: 'okänd', description: 'test MJ' },
  ])

  const berryTypes = ref<BerryTypeDto[]>([]);
  const berryLocations = ref<BerryLocationDto[] | null>(null);
  const berryQuantities = ref<BerryQuantityDto[]>([]);

  const berryTypeMap = computed(() =>
    new Map(berryTypes.value.map(bt => [bt.id, bt]))
  );

  const berryQuantityMap = computed(() =>
    new Map(berryQuantities.value.map(bt => [bt.id, bt]))
  );

  // Hämta data från api här ...
  // lägg till metoder för att: navigera till fynd, ta bort och redigera

  const fetchBerryLocations = async () => {
    try {
      const response = await api.Berry.getApiBerryGetBerryLocationsForUser(1); //TODO: skicka in id för inloggad användare
      berryLocations.value = response;
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? "Oväntat fel";
    }
  }

  const fetchBerryTypes = async () => {
    try {
      const response = await api.Berry.getApiBerryGetBerryTypes();
      if (response.length > 0) {
        berryTypes.value = response;
      }
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? 'Oväntat fel uppstod vid hämtning av bärtyper.';
    }
  }

  const fetchBerryQuantities = async () => {
    try {
      const response = await api.Berry.getApiBerryGetBerryQuantityTypes();
      berryQuantities.value = response;
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? 'Oväntat fel uppstod vid hämtning av bärmängder.'
    }
  }

  onMounted(() => {
    fetchBerryTypes();
    fetchBerryQuantities();
    fetchBerryLocations();
  });



</script>

<template>
  <v-card variant="flat" class="border">
    <v-item-group class="pa-4 border-b bg-surface-variant text-on-surface-variant rounded-t-lg">

      <!--Rubrik-->
      <v-row class="text-title-medium font-weight-bold">
        <v-col cols="1"></v-col>
        <v-col cols="2">NAMN</v-col>
        <v-col cols="2">TYP</v-col>
        <v-col cols="2">MÄNGD</v-col>
        <v-col cols="3">BESKRIVNING</v-col>
        <v-col cols="2"></v-col>
      </v-row>
    </v-item-group>

    <!--Data bärfynd-->
    <v-list class="pa-0">
      <v-list-item v-for="location in berryLocations"
                   :key="location.id"
                   class="border-b">
        <v-row align="center" no-gutters>
          <v-col cols="1">
            <v-btn icon="fa-solid fa-magnifying-glass"
                   variant="text"
                   size="x-small"
                   color="info" />
          </v-col>

          <v-col cols="2"
                 class="text-body-medium text-on-surface">
            {{ location.name }}
          </v-col>

          <v-col cols="2"
                 class="d-flex align-center">
            <v-avatar :color="berryTypeMap.get(location.berryTypeId)?.colorCode"
                      size="10"
                      class="mr-2" />
            <span class="text-body-medium text-on-surface">{{ berryTypeMap.get(location.berryTypeId)?.name ?? '?' }}</span>
          </v-col>

          <v-col cols="2" class="text-body-medium text-on-surface">
            {{ berryQuantityMap.get(location.quantityId)?.name ?? '?' }}
          </v-col>

          <v-col cols="3" class="text-body-medium text-on-surface text-truncate">
            {{ location.description }}
          </v-col>

          <v-col cols="2"
                 class="text-right">
            <v-btn icon="fa-solid fa-pen-to-square"
                   variant="text"
                   size="x-small"
                   color="secondary" />

            <v-btn icon="fa-solid fa-floppy-disk"
                   variant="text"
                   size="x-small"
                   color="success" />

            <v-btn icon="fa-solid fa-trash-can"
                   variant="text"
                   size="x-small"
                   color="error" />
          </v-col>

        </v-row>
      </v-list-item>
    </v-list>
  </v-card>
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
