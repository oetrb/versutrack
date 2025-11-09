<template>
  <AppLayout>

    <PageHeaderCard
      title="Einstellungen"
      subtitle="Einstellungen konfigurieren"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Einstellungen' }
      ]"
    />

    <div class="container py-5 menu-cards-container">
      <div class="row gy-4">
        <div 
          v-for="card in cards" 
          :key="card.title" 
          class="col-md-12 col-xl-6"
        >
          <div 
            class="team-card text-center p-3 position-relative"
            :class="{ disabled: !card.enabled }"
            @click="card.enabled && navigate(card.path)"
          >
            <div class="team-thumb mb-4">
              <img :src="card.img" class="img-fluid" :alt="card.title" />
            </div>

            <h5 class="mb-1">{{ card.title }}</h5>

            <div v-if="!card.enabled" class="coming-soon-overlay">
              wird noch implementiert
            </div>
          </div>
        </div>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import { useRouter } from "vue-router"

import languageImg from "../assets/language.png"
import addImg from "../assets/add.png"
import accsettingsImg from "../assets/accsettings.png"
import groupsettingsImg from "../assets/groupsettings.png"

const router = useRouter()

const cards = [
  { title: "Sprache", img: languageImg, path: "/language", enabled: false },
  { title: "neuen Datensatz hinzufügen", img: addImg, path: "/add", enabled: true },
  { title: "Kontoeinstellungen", img: accsettingsImg, path: "/accountsettings", enabled: false },
  { title: "Nutzereinstellungen", img: groupsettingsImg, path: "/usersettings", enabled: false },
]

function navigate(path) {
  router.push(path)
}
</script>


<style scoped>
.content {
  position: relative;
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  max-width: 100%;
  width: 98%;
}

.menu-cards-container {
  display: flex;
  justify-content: center;
}

.team-card {
  background: white;
  color: #004264;
  border-radius: 10px;
  overflow: hidden;
  cursor: pointer;
  border: 2px solid transparent;
  transition: transform 0.3s ease, border-color 0.3s ease;
  position: relative;
}

.team-card:hover {
  background: #f0f8ff;
  outline: 3px solid #004264;
  outline-offset: -3px;
}

.team-card.disabled {
  position: relative;
  cursor: not-allowed;
  pointer-events: none;
}

.team-card.disabled img {
  filter: grayscale(100%) blur(10px);
}

.coming-soon-overlay {
  position: absolute;
  inset: 0;
  background: rgba(255, 255, 255, 0.75);
  color: #004264;
  font-size: 22px;
  font-weight: 700;
  display: flex;
  align-items: center;
  justify-content: center;
  letter-spacing: 1px;
  border-radius: 10px;
  pointer-events: none;
  text-transform: uppercase;
}

.team-thumb img {
  width: 120px;
  height: 120px;
  object-fit: cover;
  margin: 0 auto;
}
</style>
