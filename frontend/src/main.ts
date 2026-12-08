import { createApp } from 'vue'
import { createPinia } from 'pinia'
import PrimeVue from 'primevue/config'
import ConfirmationService from 'primevue/confirmationservice'
import ToastService from 'primevue/toastservice'
import Tooltip from 'primevue/tooltip'
import 'primeicons/primeicons.css'
import './style.css'
import App from './App.vue'
import router from './router'
import { BlueContactsPreset } from './theme'
import { setUnauthorizedHandler } from '@/services/http'
import { useAuthStore } from '@/stores/auth'
import { useContactsStore } from '@/stores/contacts'

const app = createApp(App)
const pinia = createPinia()

app.use(pinia)
app.use(router)
setUnauthorizedHandler(() => {
  useAuthStore(pinia).clearSession()
  useContactsStore(pinia).clear()
  void router.replace('/login')
})
app.use(PrimeVue, {
  theme: {
    preset: BlueContactsPreset,
    options: {
      darkModeSelector: false,
    },
  },
})
app.use(ToastService)
app.use(ConfirmationService)
app.directive('tooltip', Tooltip)

app.mount('#app')
