<template>
  <AppLayout>
    <div class="content card mx-auto">
      <h3 class="form-title">Neue Sektion oder Histologie anlegen</h3>
      <form class="sectionhistology-form" @submit.prevent="submitForm">
        
        <div class="form-grid">
          <div class="left-col">
            <div class="form-group">
              <label for="title">Titel <span class="required">*</span></label>
              <input
                id="title"
                v-model="sectionhistology.title"
                type="text"
                placeholder="Titel eingeben"
                required
              />
            </div>

            <div class="form-group">
              <label for="species">Tierart <span class="required">*</span></label>
              <select id="species" v-model="sectionhistology.species" required>
                <option value="" disabled>Bitte wählen...</option>
                <option v-for="s in species" :key="s" :value="s">{{ s }}</option>
              </select>
            </div>

            <div class="form-group">
              <label for="animalId">Tier-ID</label>
              <select id="animalId" v-model="sectionhistology.animalId">
                <option value="" disabled>Bitte wählen...</option>
                <option 
                  v-for="animal in animals" 
                  :key="animal.animalId" 
                  :value="animal.animalId"
                >
                  {{ animal.animalNumber }} ({{ animal.sex }}, {{ animal.genotype }})
                </option>
              </select>
            </div>

            <div class="form-group">
              <label for="date">Datum der Entnahme <span class="required">*</span></label>
              <input id="date" v-model="sectionhistology.date" type="date" required />
            </div>

            <div class="form-group">
              <label for="vNumber">V-Nummer</label>
              <input id="vNumber" v-model="sectionhistology.vNumber" type="text" placeholder="V-Nummer" />
            </div>

            <div class="form-group">
              <label for="group">Arbeitsgruppe</label>
              <input id="group" v-model="sectionhistology.group" type="text" placeholder="Arbeitsgruppe" />
            </div>

            <div class="form-group">
              <label for="sampleType">Probenart</label>
              <input id="sampleType" v-model="sectionhistology.sampleType" type="text" placeholder="z. B. Blut, Gewebe" />
            </div>
          </div>

          <div class="right-col">
            <div class="form-group">
              <label for="report">Vorbericht</label>
              <textarea id="report" v-model="sectionhistology.report" rows="5" placeholder="Vorbericht eingeben"></textarea>
              <input type="file" multiple accept=".jpg,.jpeg,.png,.pdf" @change="handleFileUpload('reportFiles', $event)" />
            </div>

            <div class="form-group">
              <label for="finding">Befund</label>
              <textarea id="finding" v-model="sectionhistology.finding" rows="5" placeholder="Befund eingeben"></textarea>
              <input type="file" multiple accept=".jpg,.jpeg,.png,.pdf" @change="handleFileUpload('findingFiles', $event)" />
            </div>

            <div class="form-group">
              <label for="comment">Kommentar</label>
              <textarea id="comment" v-model="sectionhistology.comment" rows="2" placeholder="Kommentar eingeben"></textarea>
            </div>
          </div>
        </div>

        <div class="form-actions">
          <button type="submit" class="submit-btn">Speichern</button>
        </div>
      </form>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted } from "vue"
import AppLayout from "./AppLayout.vue"
import { useRouter } from "vue-router"
import { useAnimalStore } from "../stores/animalStore"

const sectionhistology = ref({
  title: "",
  species: "",
  animalId: null,
  date: "",
  vNumber: "",
  group: "",
  sampleType: "",
  report: "",
  comment: "",
  finding: "",
  reportFiles: [],
  findingFiles: []
})

const router = useRouter()
const animalStore = useAnimalStore()
const animals = ref([])
const species = ["Maus", "Ratte", "Kaninchen", "Huhn"]

async function loadAnimals() {
  try {
    await animalStore.fetchAnimals()
    animals.value = animalStore.animals
  } catch (err) {
    console.error("Fehler beim Laden der Tiere:", err)
  }
}

function handleFileUpload(field, event) {
  sectionhistology.value[field] = Array.from(event.target.files)
}

async function submitForm() {
  try {
    console.log("Form Data:", sectionhistology.value)
    await sectionhistologyStore.addSectionHistology(sectionhistology.value)
    alert("Sektion/Histologie erfolgreich gespeichert!")
    router.push("/sectionhistology")
  } catch (err) {
    console.error("Fehler beim Speichern:", err)
    alert("Fehler beim Speichern der Sektion/Histologie.")
  }
}

onMounted(loadAnimals)
</script>

<style scoped>
.content {
  position: relative;
  z-index: 2;
  background: white;
  padding: 25px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  max-width: 900px;
  width: 98%;
  margin-top: 20px;
}

.form-title {
  margin-bottom: 20px;
  color: #004264;
}

.sectionhistology-form {
  display: flex;
  flex-direction: column;
  gap: 20px;
}

.form-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 50px;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-bottom: 18px;
}

label {
  font-weight: 600;
  color: #004264;
}

input,
select,
textarea {
  padding: 10px;
  border: 1px solid #ddd;
  border-radius: 6px;
  font-size: 14px;
  transition: border-color 0.2s;
  width: 100%;
}

input:focus,
select:focus,
textarea:focus {
  border-color: #004264;
  outline: none;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
}

.submit-btn {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 15px;
  transition: all 0.2s ease;
}

.submit-btn:hover {
  background-color: #004264;
  color: white;
}

.required {
  color: red;
  margin-left: 2px;
}
</style>
