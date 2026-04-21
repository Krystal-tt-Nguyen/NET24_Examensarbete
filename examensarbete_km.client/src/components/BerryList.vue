<script setup lang="ts">
  import { ref } from 'vue';

  const testData = ref([
    { id: 1, name: 'Skogsgläntan', berryType: 'Blåbär', color:'blue', quantity: 'mycket', description: 'test KN' },
    { id: 2, name: 'Stigen vid sjön', berryType: 'Lingon', color:'red', quantity: 'okänd', description: 'test MJ' },
  ])

  // Hämta data från api här ...

</script>

<template>
  <v-card>
    <v-item-group class="pa-4 border-b bg-grey-lighten-4 rounded-t-lg">
      <v-row class="text-subtitle-2 font-weight-bold">
        <v-col cols="1"></v-col> <!--förstoringsglaset-->
        <v-col cols="2">NAMN</v-col>
        <v-col cols="2">TYP</v-col>
        <v-col cols="2">MÄNGD</v-col>
        <v-col cols="3">BESKRIVNING</v-col>
        <v-col cols="2"></v-col> <!--redigera/ta bort-->
      </v-row>
    </v-item-group>

    <v-list class="pa-0">
      <v-list-item v-for="test in testData" :key="test.id" class="border-b">
        <v-row align="center" no-gutters>
          <v-col cols="1">
            <v-btn icon="fa-solid fa-map-location-dot" variant="text" size="x-small" color="primary"></v-btn>
          </v-col>

          <v-col cols="2" class="font-weight-medium">
            {{ test.name }}
          </v-col>

          <v-col cols="2" class="d-flex align-center">
            <v-avatar size="10" :color="test.color" class="mr-2" />
            <span class="text-body-2">{{ test.berryType }}</span>
          </v-col>

          <v-col cols="2" class="text-body-2">
            {{ test.quantity }}
          </v-col>

          <v-col cols="3" class="text-body-2 text-truncate">
            {{ test.description }}
          </v-col>

          <v-col cols="2">
            <v-btn icon="fa-solid fa-pen-to-square" variant="text" size="small" color="grey-darken-1"></v-btn>
            <v-btn icon="fa-solid fa-trash-can" variant="text" size="small" color="error"></v-btn>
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
