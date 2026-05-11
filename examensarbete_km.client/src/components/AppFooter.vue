<script setup lang="ts">
  import KrystalPic from '../components/icons/KrystalPic.jpg';
  import MehriPic from '../components/icons/MehriPic.jpg';

</script>


<template>

  <v-footer elevation="1" class="px-3 py-1 footer">
    <div class="d-flex w-100 align-center px-4">
      <div class="d-flex align-center ga-1">
        <!--KRYSTAL-->
        <v-tooltip text="Klicka för att ladda ner mitt CV!" location="top">
          <template #activator="{props}">
            <a href="/CVs/krystalCV.pdf" download="KrystalNguyen-CV.pdf" v-bind="props">
              <v-avatar size="50">
                <v-img :src="KrystalPic" cover class="krystalPic"></v-img>
              </v-avatar>
            </a>
          </template>
        </v-tooltip>
        <a href="https://www.linkedin.com/in/krystal-tt-nguyen" target="_blank" rel="noopener noreferrer">
          <v-btn icon
                 size="x-small"
                 variant="plain">
            <v-icon size="18">fa-brands fa-square-linkedin</v-icon>
          </v-btn>
        </a>
        <!--MEHRI-->
        <v-tooltip text="Klicka för att ladda ner mitt CV!" location="top">
          <template #activator="{props}">
            <a href="/CVs/mehriCV.pdf" download="MehriJafari-CV.pdf" v-bind="props">
              <v-avatar size="50">
                <v-img :src="MehriPic" cover class="mehriPic"></v-img>
              </v-avatar>
            </a>
          </template>
        </v-tooltip>
        <a href="https://www.linkedin.com/in/mehri-jafari-14888515a" target="_blank" rel="noopener noreferrer">
          <v-btn icon
                 size="x-small"
                 variant="plain">
            <v-icon size="18">fa-brands fa-square-linkedin</v-icon>
          </v-btn>
        </a>
      </div>
    </div>
     

      <p class="ms-auto text-body-2">Examensarbete</p>
    


  </v-footer>
</template>

<style scoped>
  .footer{
      max-height: 100px;
  }

  .mehriPic :deep(img) {
    object-position: center 20%;
  }

  .krystalPic :deep(img) {
    object-position: center 35%;
  }
</style>
