<script setup lang="ts">
  import { TestService } from '../api/services/TestService';
  import { onMounted, ref } from 'vue';

  const test = ref("");
  const fetchTest = async () => {
    try {
      const response = await TestService.getApiTestGetTestAutoGenApi();
      test.value = response;
      console.log('Data hämtad: ', response);
    } catch (error) {
      console.error('Kunde inte hämta data:', error);
    }
  }

  onMounted(() => {
    fetchTest();
  });
</script>


<template>
  <h1>Testsida</h1>
  <p>{{test}}</p>

</template>
