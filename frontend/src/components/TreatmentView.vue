<template>
  <AppLayout>
    <div class="container py-5 menu-cards-container">
    <div class="row gy-4">
      <div 
        v-for="card in cards" 
        :key="card.title" 
        class="col-md-6 col-xl-3"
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

const router = useRouter()

const cards = [
  { title: "Behandlung innerhalb eines Projekts/Versuchs", path: "/treatmentintern" },
  { title: "Behandlung außerhalb eines Projekts/Versuchs", path: "/treatmentextern" },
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
