<script setup lang="ts">
  import { ref, onMounted, computed, watch } from 'vue';
  import { api } from '../api/api-client.ts';
  import type { ApiError } from '../api/index.ts';
  import type { BerryLocationDto } from '../api/models/BerryLocationDto.ts';
  import type { BerryTypeDto } from '../api/models/BerryTypeDto.ts';
  import type { BerryQuantityDto } from '../api/models/BerryQuantityDto.ts';

  const emit = defineEmits<{
    zoomTo: [location: BerryLocationDto]
    berryLocationIdToDelete: [berryLocationId: number]
    updatedBerryLocation: [updatedBeryyLocation: BerryLocationDto]
  }>()

  const prop = defineProps<{
    newBerryLocation: BerryLocationDto | null
  }>()

  watch(() => prop.newBerryLocation, (location) => {
    if (location) {
      berryLocations.value = [...(berryLocations.value ?? []), location]
    }
  })

  const berryTypes = ref<BerryTypeDto[]>([]);
  const berryLocations = ref<BerryLocationDto[] | null>(null);
  const berryQuantities = ref<BerryQuantityDto[]>([]);

  const editingId = ref<number | null>(null);
  const editDraft = ref<Partial<BerryLocationDto>>({});

  const berryTypeMap = computed(() =>
    new Map(berryTypes.value.map(bt => [bt.id, bt]))
  );

  const berryQuantityMap = computed(() =>
    new Map(berryQuantities.value.map(bt => [bt.id, bt]))
  );

  // Hämta data från api här ...
  // lägg till metoder för att: navigera till fynd, ta bort och redigera

  const deleteBerryLocation = async (berryLocation: BerryLocationDto) => {
    try {
      const response = await api.Berry.deleteApiBerryDeleteBerryLocation(berryLocation.id, berryLocation.userId);
      if (response) {
        if (berryLocation.id !== undefined) {
          emit('berryLocationIdToDelete', Number(berryLocation.id))
        }
        berryLocations.value = berryLocations.value?.filter(location => location.id !== berryLocation.id) ?? [];

      }
    }
    catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? "Kunde inte ta bort bärställe";
    }
  }

  const startEdit = (location: BerryLocationDto) => {
    editingId.value = Number(location.id) ?? null;
    editDraft.value = {
      name: location.name,
      berryTypeId: Number(location.berryTypeId),
      quantityId: Number(location.quantityId),
      description: location.description
    }
  }

  const cancelEdit = () => {
    editingId.value = null;
    editDraft.value = {};
  }

  const saveEdit = async (location: BerryLocationDto) => {
    const updated: BerryLocationDto = { ...location, ...editDraft.value}; 
    try {
      const response = await api.Berry.putApiBerryUpdateBerryLocation(updated, 1); //TODO: ändra till inloggade användarens id
      if (response) {
        berryLocations.value = berryLocations.value?.map(l =>
          l.id === updated.id ? updated : l
        ) ?? [];
        editingId.value = null;
        editDraft.value = {};
        emit('updatedBerryLocation', response)
      }
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? "Kunde inte spara ändringar";
      console.log(errorMessage)
    }
  };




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

  const zoomOnClick = (location: BerryLocationDto) => {
    emit('zoomTo', location)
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
        <v-col cols="2">Namn</v-col>
        <v-col cols="2">Typ</v-col>
        <v-col cols="2">Mängd</v-col>
        <v-col cols="3">Beskrivning</v-col>
        <v-col cols="2"></v-col>
      </v-row>
    </v-item-group>

    <!--Data bärfynd-->
    <v-list class="pa-0 berryLocationList">
      <v-list-item v-for="location in berryLocations"
                   :key="location.id"
                   class="border-b">
        <v-row align="center" no-gutters>
          <v-col cols="1">
            <v-btn icon="fa-solid fa-magnifying-glass"
                   variant="text"
                   size="x-small"
                   color="info"
                   @click="zoomOnClick(location)" />
          </v-col>

          <v-col cols="2"
                 class="text-body-medium text-on-surface">
            <v-text-field v-if="editingId === location.id"
                          v-model="editDraft.name"
                          density="compact"
                          hide-details
                          variant="outlined" />
            <span v-else>{{ location.name }}</span>
          </v-col>

          <v-col cols="2"
                 class="d-flex align-center">
            <v-select v-if="editingId === location.id"
                      v-model="editDraft.berryTypeId"
                      :items="berryTypes"
                      item-value="id"
                      item-title="name"
                      density="compact"
                      hide-details
                      variant="outlined">
              <!--Vad som visas i dropdownen-->
              <template #item="{item, props}">
                <v-list-item v-bind="props" title="">
                  <template #prepend>
                    <v-avatar size="10"
                              class="ml-3"
                              :color="item?.colorCode">
                    </v-avatar>
                  </template>
                </v-list-item>
              </template>
              <!--Vad som visas innan man öppnar dropdownen-->
              <template #selection="{item}">
                <v-avatar size="10"
                          class="ml-3"
                          :color="item?.colorCode">
                </v-avatar>
              </template>
            </v-select>
            <v-avatar v-else
                      :color="berryTypeMap.get(location.berryTypeId)?.colorCode"
                      size="10"
                      class="ml-3" />
          </v-col>

          <v-col cols="2" class="text-body-medium text-on-surface">
            <v-select v-if="editingId === location.id"
                      v-model="editDraft.quantityId"
                      :items="berryQuantities"
                      item-value="id"
                      item-title="name"
                      density="compact"
                      hide-details
                      variant="outlined"/>
            <span v-else>{{ berryQuantityMap.get(location.quantityId)?.name ?? '?' }}</span>
          </v-col>

          <v-col cols="3" class="text-body-medium text-on-surface" style="white-space: normal; word-break: break-word;">
            <v-text-field v-if="editingId === location.id"
                          v-model="editDraft.description"
                          density="compact"
                          hide-details
                          variant="outlined"/>
            <span v-else>{{ location.description }}</span>
          </v-col>

          <v-col cols="2"
                 class="text-right">
            <v-btn v-if="editingId !== location.id"
                   icon="fa-solid fa-pen-to-square"
                   variant="text"
                   size="x-small"
                   color="secondary"
                   @click="startEdit(location)" />

            <v-btn v-if="editingId === location.id"
                   icon="fa-solid fa-xmark"
                   variant="text"
                   size="x-small"
                   color="warning"
                   @click="cancelEdit"/>


            <v-btn icon="fa-solid fa-floppy-disk"
                   variant="text"
                   size="x-small"
                   color="success"
                   :disabled="editingId !== location.id"
                   @click="saveEdit(location)"/>

            <v-btn icon="fa-solid fa-trash-can"
                   variant="text"
                   size="x-small"
                   color="error"
                   @click="deleteBerryLocation(location)" />
          </v-col>

        </v-row>
      </v-list-item>
    </v-list>
  </v-card>
</template>

<style scoped>
  .berryLocationList {
    height: 300px;
    width: 100%;
    overflow-y: auto;
  }
</style>
