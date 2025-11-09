<template>
  <AppLayout>
    <div class="container py-5 menu-cards-container">
    <div class="row gy-4">
      <div 
        v-for="card in cards" 
        :key="card.title" 
        class="col-md-12 col-xl-6"
      >
        <div class="team-card text-center p-3 position-relative" @click="navigate(card.path)">
          <div class="team-thumb mb-4">
            <img :src="card.img" class="img-fluid" :alt="card.title" />
          </div>
          <h5 class="mb-1">{{ card.title }}</h5>
        </div>
      </div>
    </div>
  </div>
  </AppLayout>
</template>


<script setup>
import AppLayout from "./AppLayout.vue"
import { useRouter } from "vue-router"

import roomsImg from "../assets/room.png"
import roombookingImg from "../assets/roombooking.png"

const router = useRouter()

const cards = [
  { title: "Raumübersicht", img: roomsImg, path: "/roomoverview" },
  { title: "Raumbuchung", img: roombookingImg, path: "/roombooking" },
]

function navigate(path) {
  router.push(path)
}
</script>

<style scoped>
.team-card {
  background: #fff;
  border-radius: 10px;
  overflow: hidden;
  cursor: pointer;
  border: 2px solid transparent;
  transition: transform 0.3s ease, border-color 0.3s ease;
}

.team-card:hover {
  background: #f0f8ff;
}

.team-thumb img {
  width: 120px;
  height: 120px;
  object-fit: cover;
  margin: 0 auto;
  transition: filter 0.3s ease;
}

.team-card {
  background: #fff;
  border-radius: 10px;
  overflow: hidden;
  cursor: pointer;
  border: 2px solid transparent;
  transition: transform 0.3s ease, border-color 0.3s ease;
}

.team-card:hover {
  background: #f0f8ff;
}

.team-thumb img {
  width: 120px;
  height: 120px;
  object-fit: cover;
  margin: 0 auto;
  transition: filter 0.3s ease;
}
</style>
