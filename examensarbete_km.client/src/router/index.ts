import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  {
    path: '/',
    name: 'Start',
    component: () => import('../views/StartView.vue') 
  },
  {
    path: '/home',
    name: 'Home',
    component: () => import('../views/HomeView.vue')
  }  
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
