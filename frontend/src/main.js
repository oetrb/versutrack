import { createApp } from 'vue';
import App from './App.vue';
import { createPinia } from "pinia"
import 'bootstrap/dist/css/bootstrap.css'
import 'bootstrap-vue-next/dist/bootstrap-vue-next.css'
import 'bootstrap/dist/css/bootstrap.min.css';
import router from './router/router'
import axios from 'axios';
import { i18n } from './i18n';


axios.defaults.baseURL = import.meta.env.VITE_API_BASE_URL
axios.defaults.headers.common["Accept"] = "application/json"

const token = localStorage.getItem("access_token")
if (token) {
  axios.defaults.headers.common["Authorization"] = `Bearer ${token}`
}

const app = createApp(App)
const pinia = createPinia()

app.use(router)
app.use(pinia)
app.use(i18n)
app.mount("#app")
