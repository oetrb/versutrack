<template>
  <AppLayout>

    <PageHeaderCard
      title="Datensatz hinzufügen"
      subtitle="neue Datensätze in die Datenbank hinzufügen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Einstellungen', to: '/settings' },
        { label: 'neuen Datensatz hinzufügen' }
      ]"
    />

    <div class="container py-5 menu-cards-container">
      <div class="row gy-4">
        <div 
          v-for="card in cards" 
          :key="card.title" 
          class="col-12 col-md-4 col-xl-3"
        >
          <div 
            class="team-card text-center p-3 position-relative"
            :class="{ disabled: !card.enabled }"
            @click="card.enabled && navigate(card.path)"
          >
            <!-- <div class="team-thumb mb-4">
              <img :src="card.img" class="img-fluid" :alt="card.title" />
            </div> -->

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

const router = useRouter()

const cards = [
  { title: "Spezie hinzufügen", path: "/species", enabled: true },
  { title: "Linie hinzufügen", path: "/lines", enabled: true },
  { title: "Stamm hinzufügen", path: "/strains", enabled: true },
  { title: "Wurf hinzufügen", path: "/litters", enabled: true },
  { title: "Institut hinzufügen", path: "/facilities", enabled: true },
  { title: "Genehmigung hinzufügen", path: "/approvals", enabled: true },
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
  padding: 20px;
}

.team-card {
  background: white;
  color: #004264;
  border-radius: 12px;
  overflow: hidden;
  cursor: pointer;
  border: 2px solid #dde6ee;
  transition: transform 0.2s ease, border-color 0.2s ease;
  position: relative;
  min-height: 220px;
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
}

.team-card:hover {
  background: #f0f8ff;
  outline: 3px solid #004264;
  outline-offset: -3px;
}

.team-thumb img {
  width: 110px;
  height: 110px;
  object-fit: contain;
}


.team-card.disabled {
  pointer-events: none;
}

.team-card.disabled img {
  filter: grayscale(100%) blur(1px);
}

.coming-soon-overlay {
  position: absolute;
  inset: 0;
  background: rgba(255,255,255,0.75);
  display: flex;
  justify-content: center;
  align-items: center;
  color: #004264;
  font-size: 22px;
  font-weight: 700;
  text-transform: uppercase;
  border-radius: 10px;
  letter-spacing: 1px;
}

.team-thumb img {
  width: 120px;
  height: 120px;
  object-fit: cover;
  margin: 0 auto;
}
</style>
