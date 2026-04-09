<script setup>
  import { useTheme } from 'vuetify'
  import { TestService } from './api/services/TestService';
  import { WeatherForecastService } from './api/services/WeatherForecastService';
  import { onMounted, ref } from 'vue'; // Om du kör Vue, annars useEffect i React

  const theme = useTheme()

  // Funktion för att växla mellan dina teman
  function toggleTheme() {
    theme.global.name.value = theme.global.current.value.dark
      ? 'customLightTheme'
      : 'customDarkTheme'
  }


  // En reaktiv variabel för att hålla datan
  const forecasts = ref([]);

  const fetchData = async () => {
    try {
      // Här anropar du den genererade koden!
      // Den sköter fetch() och typning (Types) åt dig.
      const response = await WeatherForecastService.getWeatherForecast();
      forecasts.value = response;
      console.log('Data hämtad:', response);
    } catch (error) {
      console.error('Kunde inte hämta data:', error);
    }
  };

  const test = ref("");

  const fetchTest = async () => {
    try {
      const response = await TestService.getTestAutoGenApi();
      test.value = response;
      console.log('Data hämtad: ', response);
    } catch (error) {
      console.error('Kunde inte hämta data:', error);
    }
  }

  onMounted(() => {
    fetchData();
    fetchTest();
  });

</script>

<template>
  <v-app>
    <v-main>
      <v-container class="d-flex flex-column ga-4">
        <h1 class="">BerryGO Första sida</h1>
        <div class="text-h6">Aktivt tema: {{ theme.global.name.value }}</div>

        <v-btn @click="toggleTheme" color="primary">
          Växla Ljus / Mörk
        </v-btn>

        <v-btn @click="theme.global.name.value = 'customDarkTheme'" color="secondary">
          Ändra till Dark
        </v-btn>

        <v-card variant="elevated" class="pa-4 mt-4">
          <v-card-title>Test-yta</v-card-title>
          <v-card-text color="text-muted">
            Här ser du hur "surface"-färgen ser ut mot "background"-färgen.
          </v-card-text>
        </v-card>

      </v-container>
    </v-main>
  </v-app>
</template>



