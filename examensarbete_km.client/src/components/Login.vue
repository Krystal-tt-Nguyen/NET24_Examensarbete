<script setup lang="ts">
  import { ref } from 'vue'
  import { api } from '../api/api-client.ts';
  import { useRouter } from 'vue-router';
  import { useUserStore } from '../stores/user.ts'

  import type { ApiError } from '../api/index.ts';
  import type { LoginDto } from '../api/models/LoginDto.ts';
  import loginImage from '@/components/icons/forrestSunlight.jpg'


  const router = useRouter();
  const userStorage = useUserStore();

  // Login
  const isFormValid = ref(false)
  const loginForm = ref<LoginDto>({
    email: '',
    password: ''
  });
 
  const emailRules = [
    (value: string | null | undefined) => !!value || 'Ange din e-postadress',
    (value: string | null | undefined) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value ?? '') || 'Ange en giltig e-postadress'
  ]

  const passwordRules = [
    (value: string | null | undefined) => !!value || 'Skriv in ett lösenord',
    (value: string | null | undefined) => (value && value.length >= 6) || 'Lösenordet måste vara minst 6 tecken'
  ]

  // Snackbar
  const showSnackbar = ref(false)
  const successSnackbar = ref(false)
  const snackbarText = ref('')
  const timeout = ref(1500)


  const handleLogin = async () => {    
    if (!isFormValid.value) return;

    try {
      const response = await api.User.postApiUserLogin(loginForm.value);

      if (response.token) {
        localStorage.setItem('username', response.username);
        localStorage.setItem('user_token', response.token);

        userStorage.$patch({
          username: response.username,
          token: response.token,
        });

        snackbarText.value = `${response.username}`
        showSnackbar.value = true;
        successSnackbar.value = true

        await new Promise(resolve => setTimeout(resolve, 1500));
        router.push('/hem');
      }
    } catch (e: any) {
      const error = e as ApiError;      
      const errorMessage = error.body ?? 'Oväntat fel vid inloggning.';
      
      snackbarText.value = errorMessage;
      showSnackbar.value = true;
      successSnackbar.value = false;
    }
  }

</script>

<template>
  <v-container class="fill-height">
    <v-row class="fill-height"
           align="center"
           justify="center">

      <v-col cols="12" md="9" lg="8">
        <v-card class="overflow-hidden rounded-lg"
                elevation="12"
                hover>
          <v-row no-gutters class="login-row">

            <!--Login image-->
            <v-col cols="12" md="6" class="pa-0 d-flex">
              <v-img :src="loginImage"
                     class="login-image flex-grow-1"
                     min-height="180"
                     gradient="to bottom, rgba(0,0,0,0.2), rgba(0,0,0,0.6)"
                     cover>

                <div class="fill-height d-md-none d-flex align-end pa-4">
                  <p class="login-hero-text text-white">
                    Glöm aldrig ett bärställe igen
                  </p>
                </div>
              </v-img>
            </v-col>

            <!--Login inputform-->
            <v-col cols="12" md="6" class="pa-5">
              <h1 class="text-center on-surface">Logga in</h1>
              <p class="login-subtitle text-muted text-center text-medium-emphasis">
                Upptäck, markera och spara dina bärfynd i skogen
              </p>

              <v-form v-model="isFormValid" @submit.prevent="handleLogin">
                <v-text-field v-model="loginForm.email"
                              label="Email"
                              type="email"
                              :rules="emailRules"
                              variant="outlined"
                              color="primary"
                              prepend-inner-icon="fas fa-envelope"
                              class="mb-3" />

                <v-text-field v-model="loginForm.password"
                              label="Password"
                              type="password"
                              :rules="passwordRules"
                              color="primary"
                              prepend-inner-icon="fas fa-lock"
                              variant="outlined" />

                <v-btn type="submit"
                       color="primary"
                       block
                       :disabled="!isFormValid"
                       class="text-none font-weight-bold mt-4"
                       >
                  Logga in
                </v-btn>

                <p class="signup-text-caption mt-6">
                  Ny här?
                  <router-link to="/signup">Skapa ett konto</router-link>
                </p>
              </v-form>
            </v-col>

          </v-row>
        </v-card>
      </v-col>
    </v-row>

    <v-snackbar v-model="showSnackbar"
                :color="successSnackbar ? 'success' : 'error'"
                location="top end"
                :prepend-icon="successSnackbar ? 'fa-solid fa-circle-check' : 'fa-solid fa-circle-exclamation'"
                :timeout="timeout"
                :title="successSnackbar ? 'Välkommen tillbaka!': 'Inloggning misslyckades!'"
                elevation="24"
                rounded="pill">
      {{ snackbarText }}
    </v-snackbar>

  </v-container>
</template>

<style scoped>  
  .login-row {
    min-height: 300px;
  }

  .login-image {
    height: 180px;
  }

  @media (min-width: 960px) {
    .login-image {
      height: 100%;
    }
    .login-row {
      max-height: 450px;
    }
  }

  h1 {
    font-weight: 700;
    letter-spacing: -0.5px;
  }

  .login-hero-text {
    font-size: x-large;
    font-style: oblique;
  }

  .login-subtitle {
    font-size: small;
    font-style: oblique;
  }

  .signup-text-caption {
    font-size: small;
    font-weight: 400;
  }
</style>
