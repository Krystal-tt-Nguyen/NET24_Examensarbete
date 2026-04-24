<script setup lang="ts">
  import { ref } from 'vue';
  import { api } from '../api/api-client.ts';
  import type { ApiError } from '../api/index.ts';
  import type {BerryLocationDto} from '../api/models/BerryLocationDto.ts';

  const testData = ref([
    { id: 1, name: 'Skogsgläntan', berryType: 'Blåbär', color:'blue', quantity: 'mycket', description: 'test KN' },
    { id: 2, name: 'Stigen vid sjön', berryType: 'Lingon', color:'red', quantity: 'okänd', description: 'test MJ' },
  ])

  const berryLocations = ref<BerryLocationDto[] | null>(null);

  const fetchBerryLocations = async () => {
    try {
      const response = await api.Berry.getApiBerryGetBerryLocationsForUser(1); //TODO: skicka in id för inloggad användare
      berryLocations.value = response;
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? "Oväntat fel";
    }
  }


  // Hämta data från api här ...
  // lägg till metoder för att: navigera till fynd, ta bort och redigera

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
      <v-list-item v-for="test in testData"
                   :key="id"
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
            {{ test.name }}
          </v-col>

          <v-col cols="2"
                 class="d-flex align-center">
            <v-avatar :color="test.color"
                      size="10"
                      class="mr-2" />
            <span class="text-body-medium text-on-surface">{{ test.berryType }}</span>
          </v-col>

          <v-col cols="2" class="text-body-medium text-on-surface">
            {{ test.quantity }}
          </v-col>

          <v-col cols="3" class="text-body-medium text-on-surface text-truncate">
            {{ test.description }}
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
