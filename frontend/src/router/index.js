import { createRouter, createWebHistory } from 'vue-router'
import QRCodePage from '../views/QRCodePage.vue'
import RegistrationPage from '../views/RegistrationPage.vue'
import DrawingPage from '../views/DrawingPage.vue'
import RemoteControlPage from '../views/RemoteControlPage.vue'

const routes = [
  { path: '/', name: 'QRCode', component: QRCodePage },
  { path: '/register', name: 'Register', component: RegistrationPage },
  { path: '/drawing', name: 'Drawing', component: DrawingPage },
  { path: '/remote', name: 'Remote', component: RemoteControlPage },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
