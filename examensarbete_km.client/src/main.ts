import 'vuetify/styles' 

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { createVuetify } from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'

import '@fortawesome/fontawesome-free/css/all.css'
import { aliases, fa } from 'vuetify/iconsets/fa'

import App from './App.vue'
import router from './router' 

const customLightTheme = {
  dark: false,
  colors: {
    background: '#F0F5ED',
    surface: '#FFFFFF',
    'surface-bright': '#F7FAF6',
    'surface-light': '#F0F5ED',
    'surface-variant': '#E1E9DD',
    'on-surface-variant': '#232B20',
    primary: '#2D5233',
    'primary-darken-1': '#244229',
    secondary: '#6A3D56',
    error: '#7C3E3B',
    info: '#3D547F',
    success: '#3D5B44',
    warning: '#564E2D',
    'text-muted': '#5D6B59',
    'highlight': '#FFFFFF',
    'on-background': '#232B20',
    'on-surface': '#232B20',
  },
  variables: {
    'border-color': '#8B9B87',
    'border-opacity': 1,
    'high-emphasis-opacity': 0.87,
    'medium-emphasis-opacity': 0.60,
    'disabled-opacity': 0.38,
    'idle-opacity': 0.04,
    'hover-opacity': 0.08,
    'focus-opacity': 0.12,
    'selected-opacity': 0.08,
    'activated-opacity': 0.12,
    'pressed-opacity': 0.12,
    'dragged-opacity': 0.08,
    'theme-kbd': '#232B20',
    'theme-on-kbd': '#F0F5ED',
    'theme-code': '#E1E9DD',
    'theme-on-code': '#232B20',
  }
}

const customDarkTheme = {
  dark: true,
  colors: {
    background: '#161C15',
    surface: '#212920',
    'surface-bright': '#2E382D',
    'surface-light': '#2E382D',
    'surface-variant': '#445341',
    'on-background': '#F0F5ED',
    'on-surface': '#F0F5ED',
    'on-surface-variant': '#BFC9BC',
    'text-muted': '#BFC9BC',
    'highlight': '#748371',
    primary: '#AFD4AD',
    secondary: '#D7A9C2',
    error: '#B27672',
    info: '#748AB7',
    success: '#75947D',
    warning: '#8E845B',
  },
  variables: {
    'border-color': '#5D6B59',
    'border-opacity': 1,
    'high-emphasis-opacity': 1.0,
    'medium-emphasis-opacity': 0.70,
    'disabled-opacity': 0.50,
    'idle-opacity': 0.10,
    'hover-opacity': 0.15,
    'focus-opacity': 0.20,
    'selected-opacity': 0.20,
    'activated-opacity': 0.25,
    'pressed-opacity': 0.30,
    'dragged-opacity': 0.15,
    'theme-kbd': '#2E382D',
    'theme-on-kbd': '#F0F5ED',
    'theme-code': '#161C15',
    'theme-on-code': '#BFC9BC',
  }
}

const vuetify = createVuetify({
  components,
  directives,
  icons: {
    defaultSet: 'fa',
    aliases,
    sets: {
      fa,
    },
  },
  theme: {
    defaultTheme: 'customLightTheme',
    themes: {
      customLightTheme,
      customDarkTheme
    }
  }
})

const pinia = createPinia();

const app = createApp(App)
app.use(router).use(vuetify).use(pinia).mount('#app')
