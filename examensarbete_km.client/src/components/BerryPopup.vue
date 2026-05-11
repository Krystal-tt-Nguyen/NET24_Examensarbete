<script setup lang="ts">
  import { onMounted, ref, defineProps, defineEmits, computed } from 'vue';
  import { api } from '../apiclient/api-client.ts';
  import type { ApiError } from '../api/index.ts';
  import type { BerryTypeDto } from '../api/models/BerryTypeDto.ts';

  const prop = defineProps<{
    popupFeatures: {
      id: number | string,
      name: string,
      berryTypeId: number | string,
      dateFound: string,
      coord?: number[]
    }[]
  }>();

  const emit = defineEmits([
    'closePopup'
  ]);

  const berryTypes = ref<BerryTypeDto[]>([]);
  const berryTypeMap = computed(() => new Map(berryTypes.value.map(bt => [bt.id, bt])));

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

  const currentPage = ref(1);
  const itemsPerPage = 1;

  const paginatedFeatures = computed(() => {
    const startIndex = (currentPage.value - 1) * itemsPerPage; // -1 för att översätta sidnr till array index
    const endIndex = startIndex + itemsPerPage;

    return prop.popupFeatures.slice(startIndex, endIndex); // [0, n]
  });

  const prevPage = () => {currentPage.value > 1 ? currentPage.value-- : currentPage.value };
  const nextPage = () => { currentPage.value < prop.popupFeatures.length ? currentPage.value++ : currentPage.value };
  const totalPages = computed(() => prop.popupFeatures.length);

  const closePopup = () => { emit('closePopup')}

  onMounted(() => {
    fetchBerryTypes();
  })

</script>

<template>
  <v-card v-for="f in paginatedFeatures"
          :key="f.id"
          class="popup">

    <v-card-item class="popup-bar">
      <div class="d-flex align-center justify-space-between w-100">
        <div v-show="prop.popupFeatures.length > 1" class="d-flex align-center">
          <v-btn icon="fa-solid fa-angle-left"
                 variant="text"
                 size="x-small"
                 color="text-muted"
                 @click="prevPage"
                 :disabled="currentPage <= 1"></v-btn>

          <span class="mx-1 totalpages text-muted">
            {{ currentPage }} / {{ totalPages }}
          </span>

          <v-btn icon="fa-solid fa-angle-right"
                 variant="text"
                 size="x-small"
                 color="text-muted"
                 @click="nextPage"
                 :disabled="currentPage >= totalPages"></v-btn>
        </div>

        <v-btn class="ml-auto"
               icon="fa-solid fa-xmark"
               variant="text"
               size="x-small"
               @click="closePopup"></v-btn>
      </div>
    </v-card-item>

    <v-card-item>        
      <v-card-title class="font-weight-bold popup-title pt-1">
        <v-icon start icon="fa-solid fa-map-pin" size="x-small" color="primary"></v-icon>
        {{ f.name }}
      </v-card-title>    
    </v-card-item>

    <v-card-text>
      <v-list-item v-for="(value, label) in {
                       'Bärtyp': berryTypeMap.get(f.berryTypeId)?.name,
                       'Hittad': f.dateFound ? f.dateFound.substring(0, 10) : 'Inget datum',
                       'Position': `${f.coord[0]}, ${f.coord[1]}`
                       }"
                   :key="label"
                   class="pa-0">

        <v-row no-gutters align="center" class="popup-text">
          <v-col cols="5" class="text-caption font-weight-bold"> {{ label }}</v-col>
          <v-col cols="7" class="text-body-2">{{ value }}</v-col>
        </v-row>
      </v-list-item>
    </v-card-text>
  </v-card>
</template>

<style scoped>
  .popup {
    max-width: auto;
  }

  .popup-bar {
    max-height: 30px;
  }

  .popup-title {
    font-size: 12px;
  }

  .popup-text, .totalpages {
    font-size: 10px;
  }

</style>
