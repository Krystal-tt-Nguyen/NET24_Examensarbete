<script setup lang="ts">
  import { ref } from 'vue';

  let firstName = ref('');
  let lastName = ref('');
  let password = ref('');
  let email = ref('');
  let username = ref('');


  const firstNameRules = [
    (value: string | null | undefined) => !!value || 'Förnamn är obligatoriskt.',
  ]
 
  const lastNameRules = [
    (value: string | null | undefined) => !!value || 'Efternamn är obligatoriskt.'
  ]

  const passwordRules = [
    (value: string | null | undefined) => !!value || 'Lösenord är obligatoriskt.'
  ]

  const emailRules = [
    (value: string | null | undefined) => !!value || 'Email är obligatoriskt.'
  ]

  const usernameRules = [
    (value: string | null | undefined) => !!value || 'Användarnamn är obligatoriskt.'
  ]

</script>

<template>
  <v-sheet rounded="lg" elevation="24" class="pa-4" width="450">
    <h1 class="text-center">Skapa ett konto</h1>

    <v-form>
      <v-text-field
                    label="Förnamn"
                    v-model="firstName"
                    :rules="firstNameRules">

      </v-text-field>
      <v-text-field
                    label="Efternamn"
                    v-model="lastName"
                    :rules="lastNameRules">

      </v-text-field>
      <v-text-field
                    label="Lösenord"
                    v-model="password"
                    :rules="passwordRules">

      </v-text-field>
      <v-text-field
                    label="Email"
                    v-model="email"
                    :rules="emailRules">

      </v-text-field>
      <v-text-field
                    label="Användarnamn"
                    v-model="username"
                    :rules="usernameRules">

      </v-text-field>
      <v-btn class="mt-2" type="submit" block color="primary">Registrera dig</v-btn>
    </v-form>
  </v-sheet>
</template>

<style>

</style>
