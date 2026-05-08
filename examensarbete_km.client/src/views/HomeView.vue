<script setup lang="ts">
  import { ref, onMounted, computed } from 'vue';
  import { useUserStore } from '../stores/user.ts'

  const userStorage = useUserStore();
  const username = userStorage.username;

  const weatherIcons = ref<Record<number, string>>({
    0: 'fa-solid fa-sun',
    1: 'fa-solid fa-cloud-sun',
    2: 'fa-solid fa-cloud-sun',
    3: 'fa-solid fa-cloud',
    45: 'fa-solid fa-smog',
    48: 'fa-solid fa-smog',
    51: 'fa-solid fa-cloud-rain',
    53: 'fa-solid fa-cloud-rain',
    55: 'fa-solid fa-cloud-showers-heavy',
    61: 'fa-solid fa-cloud-rain',
    63: 'fa-solid fa-cloud-rain',
    65: 'fa-solid fa-cloud-showers-heavy',
    66: 'fa-solid fa-cloud-rain',
    67: 'fa-solid fa-cloud-showers-heavy',
    71: 'fa-solid fa-snowflake',
    73: 'fa-solid fa-snowflake',
    75: 'fa-solid fa-snowflake',
    80: 'fa-solid fa-cloud-rain',
    81: 'fa-solid fa-cloud-showers-heavy',
    82: 'fa-solid fa-cloud-showers-heavy',
    85: 'fa-solid fa-snowflake',
    86: 'fa-solid fa-snowflake',
    95: 'fa-solid fa-cloud-bolt',
  });

  const weatherDescription = ref<Record<number, string>>({
    0: 'Klart och soligt',
    1: 'Mestadels klart',
    2: 'Växlande molnighet',
    3: 'Mulet',
    45: 'Dimma',
    48: 'Dimma med rimfrost',
    51: 'Lätt duggregn',
    53: 'Duggregn',
    55: 'Kraftigt duggregn',
    61: 'Lätt regn',
    63: 'Regn',
    65: 'Kraftigt regn',
    66: 'Lätt underkylt regn',
    67: 'Kraftigt underkylt regn',
    71: 'Lätt snöfall',
    73: 'Snöfall',
    75: 'Kraftigt snöfall',
    80: 'Lätta regnskurar',
    81: 'Regnskurar',
    82: 'Kraftiga regnskurar',
    85: 'Lätta snöbyar',
    86: 'Kraftiga snöbyar',
    95: 'Risk för åska',
  });

  const weather = ref<any>(null);
  const isLoading = ref(true);

  const fetchWeather = async () => {
    try {
      const url = 'https://api.open-meteo.com/v1/forecast?latitude=57.7072&longitude=11.9668&daily=temperature_2m_min,sunrise,sunset&current=weather_code,temperature_2m';
      const response = await fetch(url);
      const data = await response.json();

      weather.value = {
        temp: data.current.temperature_2m,
        tempMin: data.daily.temperature_2m_min[0],
        sunrise: data.daily.sunrise[0].split('T')[1], 
        sunset: data.daily.sunset[0].split('T')[1],
        code: data.current.weather_code
      }
      isLoading.value = false;

    } catch (error) {
      isLoading.value = true; 
      console.log("Error fetching local weather: ", error);
    }
  }

  const randomNumber = ref(0);

  const berryTips = [
    { id: 1, text: 'Blåbär trivs bäst i gles tallskog och på lite fuktigare mark.' },
    { id: 2, text: 'Stövlar är bäst! De skyddar mot både väta och ormbett.' },
    { id: 3, text: 'Hjortronen trivs på öppna myrar. Kolla de soligaste fläckarna först.' },
    { id: 4, text: 'Grovrensa bären direkt i skogen så sparar du tid när du kommer hem.' },
    { id: 5, text: 'En bärplockare med långt handtag skonar ryggen vid långa pass.' },
    { id: 6, text: 'Kom ihåg: Inte störa, inte förstöra. Plocka bara bär som inte är fridlysta.' },
    { id: 7, text: 'Ta med dig ditt skräp hem så att skogen förblir fin för nästa plockare.' },
    { id: 8, text: 'Ska du vara ute länge? Ta med en powerbank så att du alltid har GPS-hjälp.' },
    { id: 9, text: 'Plocka i hinkar eller korgar som andas, då håller bären sig fräscha längre.' }
  ]
  
  onMounted(() => {
    fetchWeather();
    randomNumber.value = Math.floor(Math.random() * berryTips.length);

  });  

</script>

<template>
  <!--Rolling banner-->
  <v-banner lines="one"
            class="banner mt-3 mb-3"
            bg-color="surface"
            color="on-surface-variant">

    <div class="banner-container">
      <div class="banner-content">
        <span>🌿 Blåbären mognar i Göteborg</span>
        <span>☀️ Strålande väder för plockning</span>
        <span>🫐 Glöm inte bärplockaren!</span>
        <span>🌿 Massvis med lingon i skogen</span>
        <span>☀️ Strålande väder för plockning</span>
      </div>
    </div>
  </v-banner>

  <v-container class="pa-4">
    <!--Welcome text-->
    <v-card color="primary"
            variant="flat"
            class="mb-6 rounded-lg">

      <v-card-item>
        <template v-slot:prepend>
          <v-icon icon="fa-solid fa-circle-user" size="x-large" color="highlight"></v-icon>
        </template>

        <v-card-title class="text-highlight">
          Hej {{ username }}!
        </v-card-title>

        <v-card-subtitle class="text-white-darken-1 font-italic">
          Redo för en dag i bärskogen?
        </v-card-subtitle>
      </v-card-item>
    </v-card>

    <v-row>
      <!--Weather forecast-->
      <v-col cols="12" md="7">
        <v-card v-if="!isLoading"
                variant="flat"
                color="surface-variant"
                class="mb-4 rounded-lg">
          <v-card-text>
            <div class="text-overline mb-1 text-secondary font-weight-bold">VÄDRET JUST NU</div>

            <v-row align="center" no-gutters>
              <v-col cols="8">
                <div class="text-h4 font-weight-bold text-primary">
                  {{ Math.round(weather.temp) }}°C
                </div>

                <div class="text-body-2 text-text-muted mb-1">
                  Dagslägsta: {{ Math.round(weather.tempMin) }}°C
                </div>

                <div class="text-body-1 text-on-surface-variant font-italic">
                  {{ weatherDescription[weather.code] || 'Väderinformation saknas' }}
                </div>
              </v-col>

              <v-col cols="4" class="text-right">
                <v-icon :icon="weatherIcons[weather.code] || 'fa-solid fa-cloud'"
                        size="64"
                        color="primary">
                </v-icon>
              </v-col>
            </v-row>
          </v-card-text>
        </v-card>

        <v-divider class="my-6" style="opacity: 0.15"></v-divider>

        <!--Navigate to map-->
        <div class="text-center">
          <v-btn to="/karta"
                 size="default"
                 color="secondary"
                 prepend-icon="fa-solid fa-map-location-dot"
                 elevation="2"
                 class="mb-6 rounded-pill px-8">
            Gå till bärkartan
          </v-btn>
        </div>
      </v-col>

      <!--Daily tip-->
      <v-col cols="12" md="5">
        <v-alert icon="fa-solid fa-lightbulb"
                 color="warning"
                 variant="tonal"
                 border="start"
                 class="rounded-lg font-italic mb-3">
          <div class="text-subtitle-1 font-weight-bold text-warning">Dagens tips</div>
          <span class="text-warning">{{ berryTips[randomNumber]?.text }}</span>
        </v-alert>
      </v-col>
    </v-row>
  </v-container>
</template>

<style scoped>
  .banner{
    border-bottom: none;
  }

  .banner-container {
    width: 100%;
    overflow: hidden;
    white-space: nowrap;
  }

  .banner-content {
    max-height: 20px;
    animation: scroll-left 30s linear infinite; /* namn på animation, tid, hastighet, iteration */
  }

  .banner-content span {
    padding: 0 50px;
    letter-spacing: 1px;
    font-size: 0.8rem;
  }

  /*definiera animationen */
  @keyframes scroll-left {
    0% {
      transform: translateX(0); /* börja i sin normala position*/
    }

    100% {
      transform: translateX(-50%); /* förflytta vänster */
    }
  }

</style>
