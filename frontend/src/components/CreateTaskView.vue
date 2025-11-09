<template>
  <AppLayout>
    <PageHeaderCard
      title="Auftrag anlegen"
      subtitle="Neuen Auftrag zur Datenbank hinzufügen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Auftragsübersicht', to: '/tasks' },
        { label: 'Auftrag anlegen' }
      ]"
    />

    <div class="content card mx-auto">
      <h3 class="form-title">Neuen Auftrag anlegen</h3>
        <form class="task-form" @submit.prevent="submitForm">

          <div class="form-group">
            <label for="title">Titel <span class="required">*</span></label>
            <input id="title" v-model="task.title" type="text" list="titleOptions" placeholder="Auftragstitel eingeben..." required />
            <datalist id="titleOptions">
              <option value="Absetzen" />
              <option value="Begasung" />
              <option value="Behandlung" />
              <option value="Desinfektion" />
              <option value="Erfassung von biologischen Daten" />
              <option value="Futterumstellung" />
              <option value="Infektion" />
              <option value="Probenentnahme" />
              <option value="Reinigung" />
              <option value="Sektion" />
              <option value="Tierabgabe" />
              <option value="Tierkontrolle" />
              <option value="Tierversand" />
              <option value="Tötung" />
              <option value="Training" />
              <option value="Verpaarung" />
            </datalist>
          </div>

          <div class="form-group">
            <label for="description">Detailbeschreibung</label>
            <textarea id="description" v-model="task.description" rows="4" placeholder="Beschreibung eingeben..."></textarea>
          </div>

          <div class="form-group">
            <label for="date">Datum <span class="required">*</span></label>
            <input id="date" v-model="task.date" type="datetime-local" required />
          </div>

          <div class="form-group">
            <label for="facilityId">Institut</label>
            <select id="facilityId" v-model="task.facilityId">
              <option value="null">Bitte wählen...</option>
              <option v-for="f in facilities" :key="f.FacilityId" :value="f.FacilityId">
                {{ f.FacilityName }}
              </option>
            </select>
          </div>

          <div class="form-group">
            <label for="priority">Priorität</label>
            <select id="priority" v-model="task.priority">
              <option :value="0">Niedrig</option>
              <option :value="1">Mittel</option>
              <option :value="2">Hoch</option>
            </select>
          </div>

          <div class="form-group">
            <label for="roomId">Raum</label>
            <select id="roomId" v-model="task.roomId">
              <option value="null">Bitte wählen...</option>
              <option v-for="room in rooms" :key="room.RoomId" :value="room.RoomId">
                {{ room.Name }} - {{ room.Location?.Name}}
              </option>
            </select>
          </div>

          <div class="form-group">
            <label for="projectId">Projekt</label>
            <select id="projectId" v-model="task.projectId">
              <option value="null">Bitte wählen...</option>
              <option v-for="project in projects" :key="project.ProjectId" :value="project.ProjectId">
                {{ project.ProjectCode }} - {{ project.Title }}
              </option>
            </select>
          </div>

          <div class="full">
            <label>Tiere auswählen</label>

            <AnimalFilter v-model="filters" :animals="animals" :cols="6" />

            <div class="animal-select">
              <select v-model="selectedAnimalId" @change="addAnimal">
                <option value="" disabled>Bitte Tier wählen...</option>
                <option v-for="a in filteredAnimals" :key="a.AnimalId" :value="a.AnimalId">
                  {{ a.AnimalNumber }} ({{ formatSex(a.Sex) }}, {{ a.Species?.Name || "–" }})
                </option>
              </select>
            </div>

            <ul class="selected-animals">
              <li v-for="id in task.animalIds" :key="id">
                {{ getAnimalName(id) }}
                <button type="button" class="remove-btn" @click="removeAnimal(id)">❌</button>
              </li>
            </ul>
          </div>

          <div class="form-actions full">
            <button type="submit" class="submit-btn">Task speichern</button>
          </div>
        </form>

    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted, computed, watch } from "vue"
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import AnimalFilter from "./AnimalFilter.vue"
import { useAnimalStore } from "../stores/animalStore"
import { useProjectStore } from "../stores/projectStore"
import { useTaskStore } from "../stores/taskStore"
import { useFacilityStore } from "../stores/facilityStore"
import { useRoomStore } from "../stores/roomStore"
import { useRouter } from "vue-router"
import { formatSex } from "@/services/helpers"

const animalStore = useAnimalStore()
const projectStore = useProjectStore()
const taskStore = useTaskStore()
const facilityStore = useFacilityStore()
const roomStore = useRoomStore()

const router = useRouter()

const task = ref({
  title: "",
  description: "",
  date: "",
  animalIds: [],
  roomId: null,
  facilityId: null,
  projectId: null,
  priority: 1,
  createdAt: new Date().toISOString(),
  createdBy: "system",
  modifiedAt: null,
  modifiedBy: null
})

const animals = ref([])
const projects = ref([])
const facilities = ref([])
const rooms = ref([])
const selectedAnimalId = ref("")

watch(task, (val) => {
  console.log("🧭 Aktueller Task:", JSON.stringify(val, null, 2))
}, { deep: true }) 

const filters = ref({
  sex: "",
  line: "",
  birthDate: "",
  cage: "",
  species: "",
})

const filteredAnimals = computed(() =>
  animals.value.filter(a =>
    (!filters.value.sex || formatSex(a.Sex) === filters.value.sex) &&
    (!filters.value.line || a.Line?.Name === filters.value.line) &&
    (!filters.value.birthDate || a.BirthDate === filters.value.birthDate) &&
    (!filters.value.cage || Number(a.CageId) === Number(filters.value.cage)) &&
    (!filters.value.species || a.Species?.Name === filters.value.species)
  )
)

function addAnimal() {
  const id = Number(selectedAnimalId.value)

  if (isNaN(id)) {
    console.warn("⚠️ Ungültige Tier-ID (NaN):", selectedAnimalId.value)
    return
  }

  if (!task.value.animalIds.includes(id)) {
    task.value.animalIds.push(id)
    console.log("✅ Tier hinzugefügt:", id)
  } else {
    console.warn("⚠️ Tier bereits hinzugefügt:", id)
  }
  selectedAnimalId.value = ""
}

function removeAnimal(id) {
  task.value.animalIds = task.value.animalIds.filter(a => a !== id)
}

function getAnimalName(id) {
  const a = animals.value.find(animal => animal.AnimalId === id)
  return a
    ? `${a.AnimalNumber} (${a.Sex}, ${a.Genotype || "–"})`
    : "Unbekannt"
}

async function submitForm() {

  if (task.value.title.length == 0 || !task.value.date || task.value.priority == null) {
    alert("Bitte füllen Sie alle Pflichtfelder aus.")
    return
  }

  try {
    const request = {
      Title: task.value.title,
      Date: new Date(task.value.date + ":00").toISOString(),
      Priority: task.value.priority,
      AnimalIds: task.value.animalIds || [],
      RoomId: task.value.roomId ?? null,
      FacilityId: task.value.facilityId ?? null,
      ProjectId: task.value.projectId ?? null,
      Description: task.value.description || "",
      CreatedAt: new Date().toISOString(),
      CreatedBy: "system"
    }

    console.log("📤 Payload an Backend:", JSON.stringify(request, null, 2))
    await taskStore.addMultipleTasks(request)
    await taskStore.fetchTasks()
    router.push("/tasks")
  } catch (err) {
    console.error("❌ Fehler beim Speichern:", err)
    alert("Fehler beim Speichern der Tasks.")
  }
}

onMounted(async () => {
  await Promise.all([
    animalStore.fetchAnimals(),
    projectStore.fetchProjects(),
    facilityStore.fetchFacilities(),
    roomStore.fetchRooms(),

    console.log(animalStore.animals)
  ])
  animals.value = animalStore.animals
  projects.value = projectStore.projects
  facilities.value = facilityStore.facilities
  rooms.value = roomStore.rooms
})
</script>


<style scoped>
.content {
  background: #fff;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, .1);
  width: 100%;
  margin-top: 20px;
}

.form-title { color: #004264; margin-bottom: 18px; }

.task-form {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 18px;
}

.full {
  grid-column: 1 / -1;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
  min-width: 0;
}

label { font-weight: 600; color: #004264; }

input, select, textarea {
  width: 100%;
  min-width: 0;
  padding: 10px;
  border: 1px solid #ccd9e2;
  border-radius: 6px;
  font-size: 14px;
  transition: border-color .2s;
}
input:focus, select:focus, textarea:focus { border-color: #004264; outline: none; }

.animal-select select { width: 100%; margin-top: 15px; }

.selected-animals {
  margin-top: 10px; padding-left: 0; list-style: none;
  display: flex; flex-wrap: wrap; gap: 8px;
}
.selected-animals li {
  background: #f0f4f8; border: 1px solid #ddd;
  padding: 5px 10px; border-radius: 6px;
  display: flex; align-items: center; gap: 6px;
}
.remove-btn, .selected-animals button {
  background: none; border: 1px solid #e2e2e2; border-radius: 6px;
  cursor: pointer; color: #c0392b; padding: 2px 6px;
}

.form-actions { display: flex; justify-content: flex-end; }
.submit-btn {
  background: #fff; color: #004264; border: 2px solid #004264;
  padding: 10px 20px; border-radius: 6px; cursor: pointer; font-size: 15px;
  transition: .2s ease;
}
.submit-btn:hover { background: #004264; color: #fff; }

@media (max-width: 820px) {
  .task-form { grid-template-columns: 1fr; }
}
</style>
