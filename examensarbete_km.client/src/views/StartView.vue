<script setup lang="ts">
  import { api } from '../api/api-client.ts';
  import { onMounted, ref } from 'vue';

  const test = ref("");
  const test2 = ref("");
  const fetchTest = async () => {
    try {
      const response = await api.tests.getApiTestGetTestAutoGenApi();
      const respons2 = await api.tests.getApiTestFinalTest();
      test.value = response;
      test2.value = respons2;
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
  <p>{{test2}}</p>

</template>
