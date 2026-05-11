<script setup lang="ts">
  import { ref } from 'vue';
  import { api } from '../apiclient/api-client.ts';
  import { useRouter } from 'vue-router';
  import type { ApiError } from '../api/index.ts';
  import type { UserToCreateDto } from '../api/models/UserToCreateDto.ts';
  import signupImage from '@/components/icons/signupImage.jpg';

  const router = useRouter();

  const isFormValid = ref(false);
  const registerForm = ref<UserToCreateDto>({
    firstName: '',
    lastName: '',
    passwordHash: '',
    email: '',
    username: '',
  });

  const firstNameRules = [
    (value: string | null | undefined) => !!value || 'Förnamn är obligatoriskt.',
  ]

  const lastNameRules = [
    (value: string | null | undefined) => !!value || 'Efternamn är obligatoriskt.'
  ]

  const passwordRules = [
    (value: string | null | undefined) => !!value || 'Lösenord är obligatoriskt.',
    (value: string | null | undefined) => (value && value.length >= 6) || 'Lösenordet måste vara minst 6 tecken.'
  ]

  const emailRules = [
    (value: string | null | undefined) => !!value || 'Email är obligatoriskt.'
  ]

  const usernameRules = [
    (value: string | null | undefined) => !!value || 'Användarnamn är obligatoriskt.'
  ]

  const showSnackbar = ref(false);
  const successSnackbar = ref(false);
  const snackbarText = ref('');
  const timeout = ref(1500);

  const register = async () => {
    if (!isFormValid.value) return;

    try {
      const user = await api.User.postApiUserRegister(registerForm.value);

      snackbarText.value = 'Kontot skapat, vänligen logga in!';
      showSnackbar.value = true;
      successSnackbar.value = true;

      await new Promise(resolve => setTimeout(resolve, 1500));
      router.push('/');

    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? 'Oväntat fel vid registrering.';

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
            <v-col cols="12" md="6" class="pa-0 d-flex">
              <v-img :src="signupImage"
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

            <v-col cols="12" md="6" class="pa-5">
              <h1 class="text-center on-surface">Skapa ett konto</h1>

              <p class="login-subtitle text-muted text-center text-medium-emphasis">
                Upptäck, markera och spara dina bärfynd i skogen
              </p>

              <v-form v-model="isFormValid" @submit.prevent="register">
                <v-text-field label="Förnamn"
                              v-model="registerForm.firstName"
                              :rules="firstNameRules"
                              variant="outlined"
                              color="primary"
                              prepend-inner-icon="fa-solid fa-face-smile">

                </v-text-field>
                <v-text-field label="Efternamn"
                              v-model="registerForm.lastName"
                              :rules="lastNameRules"
                              variant="outlined"
                              color="primary"
                              prepend-inner-icon="fa-solid fa-face-smile-beam">

                </v-text-field>
                <v-text-field label="Användarnamn"
                              v-model="registerForm.username"
                              :rules="usernameRules"
                              variant="outlined"
                              color="primary"
                              prepend-inner-icon="fa-solid fa-user">
                </v-text-field>
                <v-text-field label="Email"
                              v-model="registerForm.email"
                              :rules="emailRules"
                              variant="outlined"
                              color="primary"
                              prepend-inner-icon="fas fa-envelope">

                </v-text-field>
                <v-text-field label="Lösenord"
                              v-model="registerForm.passwordHash"
                              :rules="passwordRules"
                              prepend-inner-icon="fas fa-lock"
                              variant="outlined"
                              color="primary">

                </v-text-field>
                <v-btn class="mt-2"
                       type="submit"
                       block
                       color="primary"
                       :disabled="!isFormValid">Skapa konto</v-btn>

                <p class="signup-text-caption mt-6">
                  Har du redan ett konto?
                  <router-link to="/">Logga in här</router-link>
                </p>
              </v-form>

            </v-col>
          </v-row>

        </v-card>

      </v-col>
    </v-row>

  </v-container>
  <v-snackbar v-model="showSnackbar"
              :color="successSnackbar ? 'success' : 'error'"
              location="top end"
              :timeout="timeout"
              elevation="24"
              rounded="pill">
    {{snackbarText}}
  </v-snackbar>
</template>

<style scoped>

  .login-row {
    min-height: 650px;
  }

  .login-image {
    height: 100%;
  }

  @media (min-width: 960px) {
    .login-image {
      height: 100%;
    }

    .login-row {
      max-height: 450px;
    }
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

