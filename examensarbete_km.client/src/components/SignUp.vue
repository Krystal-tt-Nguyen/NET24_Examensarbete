<script setup lang="ts">
  import { ref } from 'vue';
  import { api } from '../api/api-client.ts';
  import type { ApiError } from '../api/index.ts';
  import type { UserToCreateDto } from '../api/models/UserToCreateDto.ts';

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
  const timeout = ref(3000);

  const register = async () => {
    if (!isFormValid.value) return;

    try {
      const user = await api.User.postApiUserRegister(registerForm.value);

      snackbarText.value = `Välkommen, ${user.username}!`;
      showSnackbar.value = true;
      successSnackbar.value = true;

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
  <v-sheet rounded="lg" elevation="24" class="pa-4" width="450">
    <h1 class="text-center">Skapa ett konto</h1>

    <v-form v-model="isFormValid" @submit.prevent="register">
      <v-text-field
                    label="Förnamn"
                    v-model="registerForm.firstName"
                    :rules="firstNameRules">

      </v-text-field>
      <v-text-field
                    label="Efternamn"
                    v-model="registerForm.lastName"
                    :rules="lastNameRules">

      </v-text-field>
      <v-text-field
                    label="Användarnamn"
                    v-model="registerForm.username"
                    :rules="usernameRules">
      </v-text-field>
      <v-text-field
                    label="Email"
                    v-model="registerForm.email"
                    :rules="emailRules">

      </v-text-field>
      <v-text-field
                    label="Lösenord"
                    v-model="registerForm.passwordHash"
                    :rules="passwordRules">

      </v-text-field>
      <v-btn class="mt-2"
             type="submit"
             block
             color="primary"
             :disabled="!isFormValid">Registrera dig</v-btn>
    </v-form>
  </v-sheet>
  <v-snackbar v-model="showSnackbar"
              :color="successSnackbar ? 'success' : 'error'"
              location="top end"
              :timeout="timeout"
              elevation="24"
              rounded="pill">
    {{snackbarText}}
  </v-snackbar>
</template>

<style>

</style>
