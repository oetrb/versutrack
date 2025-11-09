<template>
  <AppLayout>
    <PageHeaderCard
      title="Wurf"
      subtitle="Wurf hinzufügen oder entfernen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Einstellungen', to: '/settings' },
        { label: 'neuen Datensatz hinzufügen', to: '/add' },
        { label: 'Wurf' }
      ]"
    />

    <div class="container py-5 menu-cards-container">
      <p v-if="litterStore.loading">⏳ Wird geladen...</p>

      <div v-else class="row gy-4">
        <div
          v-for="litter in litterStore.litters"
          :key="litter.LitterId"
          class="col-md-6 col-xl-3"
        >
          <div class="team-card">
            <button
              class="delete-btn"
              @click.stop="deleteLitter(litter.LitterId)"
              title="Wurf löschen"
            >
              ✕
            </button>

            <h5>Wurf Nummer #{{ litter.LitterId }}</h5>

            <div class="info-row">
              <span class="info-label">Vater-Tiernummer:</span>
              <span class="info-value">{{ litter.Father?.AnimalNumber || "-" }}</span>
            </div>

            <div class="info-row">
              <span class="info-label">Mutter-Tiernummer:</span>
              <span class="info-value">{{ litter.Mother?.AnimalNumber || "-" }}</span>
            </div>

            <div class="info-row">
              <span class="info-label">Männliche Jünglinge:</span>
              <span class="info-value">{{ litter.MaleCount || "-" }}</span>
            </div>

            <div class="info-row">
              <span class="info-label">Weibliche Jünglinge:</span>
              <span class="info-value">{{ litter.FemaleCount || "-" }}</span>
            </div>
          </div>
        </div>

        <div class="col-md-6 col-xl-3">
          <div class="team-card add-card" @click="showAddForm = true">
            <h5>➕ Neuen Wurf hinzufügen</h5>
          </div>
        </div>
      </div>

      <div v-if="showAddForm" class="modal-backdrop">
        <div class="modal-card">
          <h5>Neuen Wurf hinzufügen</h5>

          <label class="form-label">Vater (männlich) <span class="required">*</span></label>
          <select v-model="newLitter.FatherId" class="form-control mb-3" required>
            <option disabled value="">Bitte wählen...</option>
            <option
              v-for="animal in maleAnimals"
              :key="animal.AnimalId"
              :value="animal.AnimalId"
            >
              {{ animal.AnimalNumber }} — {{ animal.Name || 'Unbekannt' }}
            </option>
          </select>

          <label class="form-label">Mutter (weiblich) <span class="required">*</span></label>
          <select v-model="newLitter.MotherId" class="form-control mb-3" required>
            <option disabled value="">Bitte wählen...</option>
            <option
              v-for="animal in femaleAnimals"
              :key="animal.AnimalId"
              :value="animal.AnimalId"
            >
              {{ animal.AnimalNumber }} — {{ animal.Name || 'Unbekannt' }}
            </option>
          </select>

          <label class="form-label">Anzahl männlicher Jünglinge</label>
          <input
            v-model="newLitter.MaleCount"
            type="number"
            class="form-control mb-3"
          />

          <label class="form-label">Anzahl weiblicher Jünglinge</label>
          <input
            v-model="newLitter.FemaleCount"
            type="number"
            class="form-control mb-3"
          />

          <label class="form-label">Erstellt von</label>
          <input
            v-model="newLitter.CreatedBy"
            type="text"
            class="form-control mb-3"
          />

          <div class="modal-actions">
            <button class="btn btn-secondary" @click="showAddForm = false">Abbrechen</button>
            <button class="btn btn-primary" @click="createLitter">Speichern</button>
          </div>
        </div>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted, computed } from "vue"

import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"

import { useLitterStore } from "../stores/litterStore"
import { useAnimalStore } from "../stores/animalStore"

const showAddForm = ref(false)

const litterStore = useLitterStore()
const animalStore = useAnimalStore()

const maleAnimals = computed(() =>
  animalStore.animals.filter(a => a.Sex === 1)
)

const femaleAnimals = computed(() =>
  animalStore.animals.filter(a => a.Sex === 2)
)

const newLitter = ref({
  FatherId: "",
  MotherId: "",
  FemaleCount: 0,
  MaleCount: 0,
  CreatedBy: "admin"
})

async function createLitter() {
  try {
    await litterStore.addLitter({
      FatherId: newLitter.value.FatherId,
      MotherId: newLitter.value.MotherId,
      FemaleCount: newLitter.value.FemaleCount,
      MaleCount: newLitter.value.MaleCount,
      CreatedBy: newLitter.value.CreatedBy
    })
    alert("✅ Neuer Wurf hinzugefügt!")
    showAddForm.value = false
    newLitter.value = {
      FatherId: "",
      MotherId: "",
      FemaleCount: 0,
      MaleCount: 0,
      CreatedBy: "admin"
    }
    await litterStore.fetchLitters()
  } catch (err) {
    console.error("❌ Fehler beim Hinzufügen:", err)
    alert("❌ Fehler beim Hinzufügen.")
  }
}

async function deleteLitter(id) {
  if (!confirm("Möchten Sie diesen Wurf wirklich löschen?")) return
  try {
    await litterStore.deleteLitter(id)
    alert("✅ Wurf gelöscht!")
    await litterStore.fetchLitters()
  } catch (err) {
    console.error("❌ Fehler:", err)
    alert("❌ Fehler beim Löschen des Wurfs.")
  }
}

onMounted(async () => {
  await litterStore.fetchLitters()
  await animalStore.fetchAnimals()
})
</script>

<style scoped>
.team-card {
  background: #ffffff;
  border-radius: 16px;
  padding: 24px 20px;
  border: 1px solid #dce4ec;
  box-shadow: 0 6px 14px rgba(0,0,0,0.06);
  transition: 0.25s ease;
  cursor: pointer;
  position: relative;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.team-card:hover {
  background: #f0f8ff;
  outline: 3px solid #004264;
  outline-offset: -3px;
}

.team-card h5 {
  font-size: 18px;
  font-weight: 700;
  color: #004264;
  text-align: center;
  margin-bottom: 6px;
}

.info-row {
  font-size: 15px;
  display: flex;
  justify-content: space-between;
  padding: 6px 10px;
  background: #f5f8fa;
  border-radius: 8px;
  border: 1px solid #e4e8eb;
}

.info-label {
  color: #004264;
  font-weight: 600;
}

.info-value {
  color: #333;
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

.add-card {
  border: 2px dashed #004264;
  background: #f3f8fb;
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 150px;
  border-radius: 16px;
  transition: .25s ease;
}

.add-card:hover {
  background: #e7f2fa;
  transform: translateY(-3px);
  cursor: pointer;
}

.modal-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.4);
  backdrop-filter: blur(3px);
  display: flex;
  align-items: center;
  justify-content: center;
}

.modal-card {
  background: rgba(255,255,255,0.96);
  border-radius: 16px;
  padding: 28px;
  width: 600px;
  max-width: 90vw;
  display: grid;
  gap: 14px;
  box-shadow: 0 6px 16px rgba(0,0,0,0.15);
}

.modal-card h5 {
  text-align: center;
  font-size: 22px;
  font-weight: 700;
  color: #003550;
}

.modal-actions {
  display: flex;
  justify-content: space-between;
  margin-top: 10px;
}

.btn-primary {
  background: #004264;
  color: white;
  border: none;
  padding: 8px 16px;
  border-radius: 6px;
  transition: 0.2s;
}

.btn-primary:hover {
  background: #005a80;
}

.btn-secondary {
  background: transparent;
  border: 2px solid #004264;
  color: #004264;
  padding: 8px 16px;
  border-radius: 6px;
  transition: 0.2s;
}

.btn-secondary:hover {
  background: #004264;
  color: white;
}

.form-control {
  padding: 8px 10px;
  border: 1px solid #B9C7D6;
  border-radius: 6px;
}

.required {
  color: red;
}
</style>
