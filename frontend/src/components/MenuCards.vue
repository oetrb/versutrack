<template>
  <div class="container py-5 menu-cards-container">
    <div class="row gy-4">
      <div 
        v-for="card in cards" 
        :key="card.title" 
        class="col-md-6 col-xl-3"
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
</template>

<script setup>
import { useRouter } from "vue-router"

import projectImg from "../assets/project.png"
import cageImg from "../assets/dog-cage.png"
import roomImg from "../assets/room.png"
import monitoringImg from "../assets/monitoring.png"
import animalsImg from "../assets/animals.png"
import reportImg from "../assets/report.png"
import tasksImg from "../assets/clipboard.png"
import laboratoryImg from "../assets/laboratory.png"
import treatmentsImg from "../assets/first-aid-box.png"
import breedingImg from "../assets/breeding.png"
import settingsImg from "../assets/settings.png"

const router = useRouter()

const cards = [
  { title: "Projekte/Versuche", img: projectImg, path: "/projects", enabled: true },
  { title: "Käfige", img: cageImg, path: "/cages", enabled: false },
  { title: "Räume", img: roomImg, path: "/rooms", enabled: true },
  { title: "biologische Daten", img: monitoringImg, path: "/biotracking", enabled: false },
  { title: "Tiere", img: animalsImg, path: "/animals", enabled: true },
  { title: "Dokumente", img: reportImg, path: "/documents", enabled: true },
  { title: "Aufträge", img: tasksImg, path: "/tasks", enabled: true },
  { title: "Labor", img: laboratoryImg, path: "/laboratory", enabled: false },
  { title: "Behandlungen", img: treatmentsImg, path: "/treatments", enabled: false },
  { title: "Stammbaum/Zucht/Linien", img: breedingImg, path: "/breeding", enabled: false },
  { title: "Einstellungen", img: settingsImg, path: "/settings", enabled: true }
]


function navigate(path) {
  router.push(path)
}
</script>

<style scoped>
.team-card {
  background: white;
  color: #004264;
  border-radius: 10px;
  overflow: hidden;
  cursor: pointer;
  border: 2px solid transparent;
  transition: transform 0.3s ease, border-color 0.3s ease;
}

.team-card:hover {
  background: #f0f8ff;
  outline: 3px solid #004264;
  outline-offset: -3px;
}

.team-thumb img {
  width: 120px;
  height: 120px;
  object-fit: cover;
  margin: 0 auto;
  transition: filter 0.3s ease;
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

</style>
