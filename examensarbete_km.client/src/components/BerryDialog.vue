<script setup lang="ts">
  import { ref, reactive, onMounted } from 'vue'
  import { api } from '../api/api-client.ts';
  import type { ApiError } from '../api/index.ts';
  import type { BerryTypeDto } from '../api/models/BerryTypeDto.ts';
  import type { BerryQuantityDto } from '../api/models/BerryQuantityDto.ts';

  const emit = defineEmits(
    ['update:modelValue']
  );

  const berryTypes = ref<BerryTypeDto[]>([]);
  const quantityTypes = ref<BerryQuantityDto[]>([]);

  const today = new Date().toISOString().split('T')[0];

  const isFormValid = ref(false);
  const initialInputForm = {
    geojson: null,
    name: '',
    description: null,
    quantity: null,
    dateFound: today,
    berrytype: null,
    //userId: 
  };
  const inputForm = reactive({ ...initialInputForm });

  const formRules = [
    (value: string | null | undefined) => !!value || 'Fältet är obligatoriskt',
  ];

  const resetForm = () => {
    Object.assign(inputForm, initialInputForm);
  };

  const closeDialog = () => {
    emit('update:modelValue', false)
  }

  const save = async () => {
    if (!isFormValid.value) return;

    if (!inputForm.name || inputForm.name.trim() === '') {
      const berrytype = inputForm.berrytype || 'bärställe';
      inputForm.name = `Nytt ${berrytype}ställe_${inputForm.dateFound}`;
    }

    //anropa api och spara till db

    resetForm();
    closeDialog();
  };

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

  const fetchQuantityTypes = async () => {
    try {
      const response = await api.Berry.getApiBerryGetBerryQuantityTypes();
      if (response.length > 0) {
        quantityTypes.value = response;
      }
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? 'Kunde inte hämta mängdalternativ för bärfynd.';
      console.log(errorMessage);  
    }
  };

  onMounted(() => {
    fetchBerryTypes();
    fetchQuantityTypes();
  });

</script>

<template>
  <v-dialog max-width="480"
            :fullscreen="$vuetify.display.smAndDown"
            persistent>
    <v-card color="surface"
            class="rounded-lg overflow-hidden">

      <!--Dialog header-->
      <v-card-item class="bg-surface-variant py-2">
        <div class="d-flex align-center justify-space-between">
          <v-card-title class="berry-card-title text-secondary d-flex align-center">
            <v-icon start icon="fa-brands fa-raspberry-pi" size="small"></v-icon>
            Registrera bärfynd
          </v-card-title>

          <v-btn @click="closeDialog"
                 icon="fa-solid fa-circle-xmark"
                 variant="text"
                 size="small">
          </v-btn>
        </div>
      </v-card-item>

      <!--Dialog inputform-->
      <v-form v-model="isFormValid"
              @submit.prevent="save"
              class="berry-form ma-4">

        <v-card-subtitle class="font-italic mb-6">
          Fyll i detaljerna om ditt bärfynd för att spara det på kartan
        </v-card-subtitle>

        <v-row class="ga-3">
          <v-col cols="12">
            <v-text-field v-model="inputForm.name"
                          label="Namn på fyndplats"
                          placeholder="Lämna tomt för standardnamn"
                          type="text"
                          variant="outlined"
                          color="primary" />
          </v-col>

          <v-col cols="12">
            <v-select v-model="inputForm.berrytype"
                      label="Välj bärsort *"
                      variant="outlined"
                      :items="berryTypes"
                      item-title="name"
                      item-value="id"
                      :rules="formRules"/>              
          </v-col>

          <v-col cols="12">
            <v-select v-model="inputForm.quantity"
                      label="Välj mängd *"
                      variant="outlined"
                      :items="quantityTypes"
                      item-title="name"
                      item-value="id"
                      :rules="formRules" />
          </v-col>

          <v-col cols="12">
            <v-text-field v-model="inputForm.dateFound"
                          label="Välj datum *"
                          type="date"
                          :max="today"
                          variant="outlined"
                          color="primary"                          
                          :rules="formRules" />
          </v-col>

          <v-col cols="12">
            <v-textarea v-model="inputForm.description"
                        label="Beskrivning"
                        variant="outlined"
                        rows="2" />
          </v-col>
        </v-row>

        <!--Dialog buttons-->
        <v-card-actions class="justify-end">
          <v-btn @click="closeDialog"
                 color="secondary"
                 variant="outlined"
                 prepend-icon="fa-solid fa-xmark"
                 class="font-weight-bold mx-2">
            Avbryt
          </v-btn>
          <v-btn @click="save"
                 color="primary"
                 variant="elevated"
                 :disabled="!isFormValid"
                 prepend-icon="fa-solid fa-floppy-disk"
                 class="font-weight-bold mx-2">
            Spara fynd
          </v-btn>
        </v-card-actions>
      </v-form>

    </v-card>
  </v-dialog>
</template>

<style scoped>
  .berry-card-title{
    min-height: 40px;
    opacity: 0.9;
    font-weight: 600;   
  }

  .berry-form{
    max-height: 75vh;
    overflow-y: auto;
  }

</style>
