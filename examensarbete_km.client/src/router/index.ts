import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  {
    path: '/',
    name: 'Start',
    component: () => import('../views/StartView.vue') 
  },
  {
    path: '/hem',
    name: 'Hem',
    component: () => import('../views/HomeView.vue')
  },
  {
    path: '/signup',
    name: 'Sign Up',
    component: () => import('../components/SignUp.vue')
  },
  {
    path: '/karta',
    name: 'Karta',
    component: () => import('../views/MapView.vue')
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
