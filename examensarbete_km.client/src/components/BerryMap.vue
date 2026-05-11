<script setup lang="ts">
  //#region Imports
  import Map from 'ol/Map';
  import View from 'ol/View';

  import TileLayer from 'ol/layer/Tile';
  import VectorLayer from 'ol/layer/Vector';
  import { OSM } from 'ol/source';
  import VectorSource from 'ol/source/Vector';
  import Overlay from 'ol/Overlay';

  import Feature from 'ol/Feature';
  import type { FeatureLike } from 'ol/Feature';

  import Geometry from 'ol/geom/Geometry';
  import Point from 'ol/geom/Point';
  import Polygon from 'ol/geom/Polygon';

  import Style from 'ol/style/Style';
  import type { StyleFunction } from 'ol/style/Style';
  import Fill from 'ol/style/Fill';
  import Stroke from 'ol/style/Stroke';
  import Text from 'ol/style/Text';
  import 'ol/ol.css';

  import Draw from 'ol/interaction/Draw';
  import GeoJSON from 'ol/format/GeoJSON';
  import { fromLonLat, toLonLat } from 'ol/proj';

  import { computed, onMounted, ref, shallowRef, watch } from 'vue';
  import BerryDialog from '../components/BerryDialog.vue';
  import BerryPopup from '../components/BerryPopup.vue';

  import { api } from '../apiclient/api-client.ts';
  import type { BerryTypeDto } from '../api/models/BerryTypeDto.ts';
  import type { BerryLocationDto } from '../api/models/BerryLocationDto.ts';
  import type { ApiError } from '../api/index.ts';
  //#endregion

  const prop = defineProps<{
    targetZoomLocation: BerryLocationDto | null
    berryLocationIdToDelete: number | null
    updatedBerryLocation: BerryLocationDto | null
  }>();
 
  const emit = defineEmits<{
    addToList: [location: BerryLocationDto]
  }>()  

  const berryTypes = ref<BerryTypeDto[]>([]);
  const vectorSource = new VectorSource();
  const lastDrawnFeature = shallowRef<Feature | null>(null);

  let overlay: Overlay;
  const popupContainer = ref<HTMLElement | null>(null);
  const popupFeatures = ref<any[]>([]);

  const applyfeatureStyle: StyleFunction = (feature: FeatureLike): Style | Style[] | undefined => {
    const geometryType = feature.getGeometry()?.getType();
    const berryTypeId = feature.get('berryTypeId');

    const defaultColor = '#999999';
    const berryColor = berryTypes.value?.find(b => b.id === berryTypeId)?.colorCode ?? defaultColor;

    const pointStyle = new Style({
        text: new Text({
          text: '\uf3c5',
          font: '900 20px "Font Awesome 7 Free"',
          textAlign: 'center',
          textBaseline: 'bottom',
          fill: new Fill({
            color: berryColor
          })
        })
    });

    const polygonStyle = new Style({
        fill: new Fill({
          color: berryColor + '45'
        }),
        stroke: new Stroke({
          color: berryColor,
          width: 2
        })
    });

    const defaultStyle = new Style({
        text: new Text({
          text: '\uf059',
          font: '900 20px "Font Awesome 7 Free"',
          textAlign: 'center',
          textBaseline: 'bottom',
          fill: new Fill({
            color: defaultColor
          })
      })
    });

    if (!geometryType) return defaultStyle;

    switch (geometryType) {
      case 'Point':
        return pointStyle;
      case 'Polygon':
        return polygonStyle;
      default:
        return defaultStyle;
    }
  } 

  const vectorLayer = new VectorLayer({
    source: vectorSource,
    style: applyfeatureStyle,
    properties: {
      title: 'Information'
    }
  });

  const map = shallowRef(new Map({
    layers: [
      new TileLayer({
        source: new OSM()
      }),
      vectorLayer
    ],
    view: new View({
      center: fromLonLat([11.945320, 57.684540]),
      zoom: 12
    })
  }));

  const isBerryDialogOpen = ref(false);
  const drawnGeojson = ref<object | null>(null);

  const isDrawMode = ref(false);
  const activeDraw = ref<string | null>(null);
  const drawInteraction = shallowRef<Draw | null>(null);

  const pointButtonText = computed(() => activeDraw.value === 'Point' ? 'Avbryt' : 'Nytt bärfynd');
  const polygonButtonText = computed(() => activeDraw.value === 'Polygon' ? 'Avbryt' : 'Nytt bärområde');
  
  const showErrorSnackbar = ref(false);  

  function toggleDraw(type: string) {    
    if (!map.value) return;

    if (activeDraw.value === type) {  
      if (drawInteraction.value) {
        map.value.removeInteraction(drawInteraction.value);
        drawInteraction.value = null;
        isDrawMode.value = false;
      }
      activeDraw.value = null;
      return;
    }

    if (drawInteraction.value) {
      map.value.removeInteraction(drawInteraction.value);
      drawInteraction.value = null;
    }

    activeDraw.value = type;
    isDrawMode.value = true;

    drawInteraction.value = new Draw({
      source: vectorSource,
      type: type as any
    })    

    map.value.addInteraction(drawInteraction.value);

    drawInteraction.value.on('drawend', (event) => {
      lastDrawnFeature.value = event.feature;
      const format = new GeoJSON();
      drawnGeojson.value = format.writeFeatureObject(event.feature, {
        dataProjection: 'EPSG:4326',
        featureProjection: 'EPSG:3857'
      });   
      isBerryDialogOpen.value = true;
    });    
  }


  const fetchBerryTypes = async () => {
    try {
      const response = await api.Berry.getApiBerryGetBerryTypes();
      if (response.length > 0) {
        berryTypes.value = response;
      }
    } catch (e: any) {
      const error = e as ApiError;
      const errorMessage = error.body ?? 'Oväntat fel uppstod vid hämtning av bärtyper.';
      console.log(errorMessage);
    }
  };

  function onBerrySaved(result: BerryLocationDto) {
    if (lastDrawnFeature.value) {
      lastDrawnFeature.value.setProperties({
        id: result.id,
        dateFound: result.dateFound, 
        name: result.name,
        berryTypeId: result.berryTypeId,
      });

      lastDrawnFeature.value.changed();
      lastDrawnFeature.value = null;
    }
    vectorSource.forEachFeature(f => console.log(f))
  }

  const initialiseUserFeatures = async () => {
    const userFeatures = await api.Berry.getApiBerryFeatures();
    
    vectorSource.clear();

    const format  = new GeoJSON();
    const features = userFeatures.map(f => {
      const feature = format.readFeature(
        JSON.parse(f.geoJson),
        { featureProjection: "EPSG:3857" }
      ) as Feature;

      feature.set('id', f.id);
      feature.setId(f.id);
      feature.set('name', f.name);
      feature.set('berryTypeId', f.berryTypeId);
      feature.set('dateFound', f.dateFound ? f.dateFound.split("T")[0] : f.dateFound);

      return feature;
    })
    vectorSource.addFeatures(features);
  }

  const onCancelSaveLocation = () => {
    if (lastDrawnFeature.value) {
      vectorSource.removeFeature(lastDrawnFeature.value);
      lastDrawnFeature.value = null;
    }
  }

  watch(() => prop.targetZoomLocation, (newLocation ) => {
    if (!newLocation)
    {
      map.value.getView().animate({
        center: fromLonLat([11.945320, 57.684540]),
        zoom: 12,
        duration: 1500
      });
    }
    else {
      try {
        const format = new GeoJSON();
        const feature = format.readFeature(
           JSON.parse(newLocation.geoJSON),
           {featureProjection: "EPSG:3857"}
        ) as Feature;

        const extent = feature.getGeometry()?.getExtent();
        if (extent) {
          map.value.getView().fit(extent, {duration: 1500, padding: [50,50,50,50]});
        }

        showErrorSnackbar.value = false;

      } catch (e) {
        console.log("Kan ej zooma till det valda bärområdet.")
        showErrorSnackbar.value = true;
      }        
    }    
  });

  function onAddToList(newBerryLocation: BerryLocationDto) {
    emit('addToList', newBerryLocation)
  }

  watch(() => prop.updatedBerryLocation, (updatedBL) => {
    if (!updatedBL) return

    const feature = vectorSource.getFeatures().find(f => {
      const featureId = f.get('id');
      return String(featureId) === String(updatedBL.id);
    });

    if (feature) {
      feature.set('berryTypeId', updatedBL.berryTypeId);
      feature.set('name', updatedBL.name);
      feature.changed();
    }

    const popupIndex = popupFeatures.value.findIndex(
      f => String(f.id) === String(updatedBL.id)
    );

    if (popupIndex !== -1) {
      popupFeatures.value[popupIndex] = {
        ...popupFeatures.value[popupIndex],
        name: updatedBL.name,
        berryTypeId: updatedBL.berryTypeId
      }
    }
  })

  watch(() => prop.berryLocationIdToDelete, (idToDelete) => {
    if (idToDelete === null) return

    vectorSource.forEachFeature(f => console.log(f));

    const featureToRemove = vectorSource.getFeatures().find(f => {
      const featureId = f.get('id');
      return String(featureId) === String(idToDelete);
    });

    if (featureToRemove) {
      vectorSource.removeFeature(featureToRemove)
    }
  })

  const enablePopupOnClick = () => {    
    map.value.on('singleclick', function(evt) {
      if (isDrawMode.value === true) return;

      const existingfeatures: any[] = [];

      const feature = map.value.forEachFeatureAtPixel(evt.pixel, (feature) => {
        const props = feature.getProperties();
        existingfeatures.push({
          ...props,
          coord: toLonLat(evt.coordinate)
        });
      },
        { hitTolerance: 10 }
      );

      if (existingfeatures.length > 0) {
        popupFeatures.value = existingfeatures;
        overlay.setPosition(evt.coordinate);
      }
      else {
        popupFeatures.value = [];
        overlay.setPosition(undefined);
      }
    });
  };

  const onClosePopup = () => { overlay.setPosition(undefined); };

  onMounted(() => {
    map.value.setTarget('map');

    if (popupContainer.value) {
        overlay = new Overlay({
         element: popupContainer.value
       });

      map.value.addOverlay(overlay);
    }

    fetchBerryTypes();
    initialiseUserFeatures();
    enablePopupOnClick();
    
  });

</script>

<template>
  <div id="buttonDiv">
    <v-btn @click="toggleDraw('Point')"
           rounded="xl"
           color="primary"
           id="buttonStyle"
           prepend-icon="fa-solid fa-location-dot"
           size="small">
      {{pointButtonText}}
    </v-btn>
    <v-btn @click="toggleDraw('Polygon')"
           rounded="xl"
           color="primary"
           prepend-icon="fa-solid fa-draw-polygon"
           size="small">
      {{polygonButtonText}}
    </v-btn>
  </div>

  <div id="map" class="map"></div>

  <BerryDialog v-model="isBerryDialogOpen"
               :geojson="drawnGeojson"
               @saved="onBerrySaved"
               @cancelSave="onCancelSaveLocation"
               @addToList="onAddToList">
  </BerryDialog>

  <v-snackbar v-model="showErrorSnackbar"
              color="error"
              location="top end"
              prepend-icon="fa-solid fa-circle-exclamation"
              timeout="2000"
              elevation="24"
              rounded="pill">
    Det gick inte att zooma till det valda bärområdet.
  </v-snackbar>

  <div ref="popupContainer" class="popup">
    <BerryPopup :popupFeatures="popupFeatures"
                @closePopup="onClosePopup">
    </BerryPopup>
  </div>

</template>

<style scoped>
  .map {
    width: 100%;
    height: 400px;
  }

  .popup {
      z-index: 99;
  }

  #buttonStyle {
      margin-right: 10px;
  }

  #buttonDiv {
      margin-bottom:10px;
  }
</style>
