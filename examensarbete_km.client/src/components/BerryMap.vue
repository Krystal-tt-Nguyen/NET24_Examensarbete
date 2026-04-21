<script setup lang="ts">
  import Map from 'ol/Map';
  import View from 'ol/View';
  import TileLayer from 'ol/layer/Tile';
  import 'ol/ol.css';
  import { fromLonLat } from 'ol/proj';
  import { OSM } from 'ol/source';
  import { computed, onMounted, ref } from 'vue';
  import VectorLayer from 'ol/layer/Vector';
  import VectorSource from 'ol/source/Vector';
  import Feature from 'ol/Feature';
  import Point from 'ol/geom/Point';
  import Polygon from 'ol/geom/Polygon';
  import Style from 'ol/style/Style';
  import Fill from 'ol/style/Fill';
  import Text from 'ol/style/Text';
  import Stroke from 'ol/style/Stroke';
  import Draw from 'ol/interaction/Draw';
  import Geometry from 'ol/geom/Geometry';

  const vectorSource = new VectorSource();

  const featureStyle = (feature: Feature) => {
    const geometry = feature.getGeometry();
    const geometryType = geometry?.getType();

    if (geometryType === 'Point') {
      const type = feature.get('type') || 'default';
      const config = { icon: '\uf3c5', color: '#e743c' };

      return new Style({
        text: new Text({
          text: config.icon,
          font: '900 20px "Font Awesome 7 Free"',
          textAlign: 'center',
          textBaseline: 'bottom',
          fill: new Fill({
            color: config.color
          })
        })
      });
    }

    if (geometryType === 'Polygon') {
      return new Style({
        fill: new Fill({
          color: 'rgba(255, 0, 0, 0.2)'
        }),
        stroke: new Stroke({
          color: 'red',
          width: 2
        })
      });
    }
  }

  const vectorLayer = new VectorLayer({
    source: vectorSource,
    style: featureStyle,
    properties: {
      title: 'Information'
    }
  });

  const map = ref(new Map({
    layers: [
      new TileLayer({
        source: new OSM()
      }),
      vectorLayer
    ],
    view: new View({
      center: fromLonLat([11.945320, 57.684540]),
      zoom: 13
    })
  }));

  const activeDraw = ref<string | null>(null);
  const drawInteraction = ref<Draw | null>(null);

  const pointButtonText = computed(() => activeDraw.value === 'Point' ? 'Avbryt' : 'Lägg till punkter');
  const polygonButtonText = computed(() => activeDraw.value === 'Polygon' ? 'Avbryt' : 'Lägg till polygon');

  function toggleDraw(type: string) {
    console.log('type: ', type)
    if (!map.value) return;

    if (activeDraw.value === type) {
      console.log('activeDraw.value: ', activeDraw.value)
      if (drawInteraction.value) {
        map.value.removeInteraction(drawInteraction.value);
        drawInteraction.value = null;
      }
      activeDraw.value = null;
      return;
    }

    if (drawInteraction.value) {
      map.value.removeInteraction(drawInteraction.value);
      drawInteraction.value = null;
    }

    activeDraw.value = type;
    console.log('activeDraw.value', activeDraw.value)

    drawInteraction.value = new Draw({
      source: vectorSource,
      type: type as any
    })

    map.value.addInteraction(drawInteraction.value);
  }

  onMounted(() => {
    map.value.setTarget('map');
  });

</script>

<template>
  <div>
    <v-btn @click="toggleDraw('Point')">{{pointButtonText}}</v-btn>
    <v-btn @click="toggleDraw('Polygon')">{{polygonButtonText}}</v-btn>
  </div>
  <div id="map" class="map"></div>
</template>

<style scoped>

  .map {
    width: 100%;
    height: 500px;
  }
</style>
