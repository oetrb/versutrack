<template>
  <AppLayout>
    <PageHeaderCard
      title="Spezie"
      subtitle="Spezie hinzufügen oder entfernen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Einstellungen', to: '/settings' },
        { label: 'neuen Datensatz hinzufügen', to: '/add' },
        { label: 'Spezie' }
      ]"
    />
    <div class="container py-5 menu-cards-container">
      <p v-if="speciesStore.loading">⏳ Wird geladen...</p>

      <div v-else class="row gy-4">
        <div
          v-for="species in speciesStore.species"
          :key="species.SpeciesId"
          class="col-md-6 col-xl-3"
        >
          <div class="team-card text-center p-3 position-relative">
            <button
              class="delete-btn"
              @click.stop="deleteSpecies(species.SpeciesId)"
              title="Spezie löschen"
            >
              ✕
            </button>

            <!-- <div class="icon-wrapper">
              <img
                :src="getIconUrl(facility.Path)"
                alt="Facility Icon"
                class="facility-icon"
              />
            </div> -->

            <h5 class="mb-1 mt-2">{{ species.Name }}</h5>
          </div>
        </div>

        <div class="col-md-6 col-xl-3">
          <div
            class="team-card text-center p-3 add-card"
            @click="showAddForm = true"
          >
            <h5 class="mb-1">Neue Spezie hinzufügen</h5>
          </div>
        </div>
      </div>

      <div v-if="showAddForm" class="modal-backdrop">
        <div class="modal-card">
          <h5>Neue Spezie hinzufügen</h5>

          <label class="form-label">Name</label>
          <input
            v-model="newSpecies.SpeciesName"
            type="text"
            placeholder="z. B. Spezie ABC"
            class="form-control mb-3"
          />

          <label class="form-label">Erstellt von</label>
          <input
            v-model="newSpecies.CreatedBy"
            type="text"
            placeholder="admin oder Benutzername"
            class="form-control mb-3"
          />

          <div class="modal-actions">
            <button class="btn btn-primary" @click="createSpecies">Speichern</button>
            <button class="btn btn-secondary" @click="showAddForm = false">
              Abbrechen
            </button>
          </div>
        </div>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import { ref, onMounted } from "vue"
import { useSpeciesStore } from "../stores/speciesStore"

const speciesStore = useSpeciesStore()
const showAddForm = ref(false)

const newSpecies = ref({
  SpeciesName: "",
  CreatedBy: "admin"
})

/* function getIconUrl(path) {
  if (!path) return "/assets/default-facility.png"
  if (path.startsWith("http")) return path
} */

async function createSpecies() {
  if (!newSpecies.value.SpeciesName.trim()) {
    alert("Bitte einen Namen eingeben.")
    return
  }

  try {
    await speciesStore.addSpecies(newSpecies.value)
    alert("✅ Neue Spezie hinzugefügt!")
    showAddForm.value = false
    newSpecies.value.SpeciesName = ""
    await speciesStore.fetchSpecies()
  } catch (err) {
    console.error("❌ Fehler beim Hinzufügen:", err)
    alert("❌ Fehler beim Hinzufügen.")
  }
}

async function deleteSpecies(id) {
  if (!confirm("Möchten Sie diese Spezie wirklich löschen?")) return
  try {
    await speciesStore.deleteSpecies(id)
    alert("✅ Spezie gelöscht!")
    await speciesStore.fetchSpecies()
  } catch (err) {
    console.error("❌ Fehler beim Löschen:", err)
    alert("❌ Fehler beim Löschen der Spezie.")
  }
}

onMounted(async () => {
  await speciesStore.fetchSpecies()
  console.log("🏥 Spezien geladen:", speciesStore.species)
})
</script>

<style scoped>
.team-card {
  background: #fff;
  border-radius: 10px;
  cursor: pointer;
  border: 2px solid transparent;
  transition: transform 0.3s ease, border-color 0.3s ease;
  box-shadow: 0 2px 6px rgba(0,0,0,0.1);
  position: relative;
}
.team-card:hover {
  background: #f0f8ff;
  transform: scale(1.02);
}
.add-card {
  border: 2px dashed #004264;
  background: #f9f9f9;
}

.icon-wrapper {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 80px;
}
.facility-icon {
  width: 64px;
  height: 64px;
  object-fit: contain;
}

.delete-btn {
  position: absolute;
  top: 10px;
  right: 10px;
  background: #ffe6e6;
  border: none;
  color: #b00020;
  border-radius: 50%;
  width: 28px;
  height: 28px;
  display: flex;
  justify-content: center;
  align-items: center;
  cursor: pointer;
  transition: 0.2s ease;
  font-weight: bold;
}

.delete-btn:hover {
  background: #ff1744;
  color: #fff;
}

.modal-backdrop {
  position: fixed;
  top: 0; left: 0;
  width: 100vw; height: 100vh;
  background: rgba(0,0,0,0.4);
  display: flex;
  justify-content: center;
  align-items: center;
}
.modal-card {
  background: white;
  border-radius: 10px;
  padding: 20px;
  width: 400px;
  box-shadow: 0 4px 10px rgba(0,0,0,0.2);
}
.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}
</style>
