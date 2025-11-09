<template>
  <AppLayout>

    <PageHeaderCard
      title="Auftrag bearbeiten"
      subtitle="Auftrag in der Datenbank bearbeiten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Auftragsübersicht', to: '/tasks' },
        { label: 'Auftrag bearbeiten' }
      ]"
    />

    <div class="content card mx-auto">
      <h3 class="form-title">Auftrag bearbeiten</h3>

      <form v-if="task" class="task-form" @submit.prevent="submitForm">

        <div class="form-group">
          <label for="title">Titel <span class="required">*</span></label>
          <input id="title" v-model="task.Title" type="text" required />
        </div>

        <div class="form-group">
          <label for="date">Datum <span class="required">*</span></label>
          <input id="date" v-model="task.Date" type="datetime-local" required />
        </div>

        <div class="form-group full">
          <label for="description">Detailbeschreibung</label>
          <textarea
            id="description"
            v-model="task.Description"
            rows="4"
          ></textarea>
        </div>

        <div class="form-group">
          <label for="facilityId">Institut</label>
          <select id="facilityId" v-model="task.FacilityId">
            <option value="">Bitte wählen...</option>
            <option
              v-for="facility in facilities"
              :key="facility.FacilityId"
              :value="facility.FacilityId"
            >
              {{ facility.FacilityName }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="roomId">Raum</label>
          <select id="roomId" v-model="task.RoomId">
            <option value="">Alle Räume</option>
            <option
              v-for="room in rooms"
              :key="room.RoomId"
              :value="room.RoomId"
            >
              {{ room.Name }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="priority">Priorität</label>
          <select id="priority" v-model="task.Priority">
            <option :value="0">Niedrig</option>
            <option :value="1">Mittel</option>
            <option :value="2">Hoch</option>
          </select>
        </div>

        <div class="form-group">
          <label for="status">Status</label>
          <select id="status" v-model="task.IsCompleted">
            <option :value="false">Offen</option>
            <option :value="true">Erledigt</option>
          </select>
        </div>

        <div class="full">
          <label>Tiere auswählen</label>

          <AnimalFilter v-model="filters" :animals="animals" :cols="6" />

          <select v-model="task.AnimalId">
            <option value=null disabled>Bitte Tier wählen...</option>
            <option
              v-for="a in filteredAnimals"
              :key="a.AnimalId"
              :value="a.AnimalId"
            >
              {{ a.AnimalNumber }} ({{ formatSex(a.Sex) }}, {{ a.LineName || '–' }})
            </option>
          </select>
        </div>

        <div class="form-actions full">
          <button type="submit" class="submit-btn">Änderungen speichern</button>
        </div>

      </form>

      <p v-else>Lade Daten...</p>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted, computed } from "vue"
import { useRoute, useRouter } from "vue-router"
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import AnimalFilter from "./AnimalFilter.vue"
import { useTaskStore } from "../stores/taskStore"
import { useAnimalStore } from "../stores/animalStore"
import { useFacilityStore } from "../stores/facilityStore"
import { useRoomStore } from "../stores/roomStore"
import { formatSex } from "@/services/helpers"

const route = useRoute()
const router = useRouter()
const taskStore = useTaskStore()
const animalStore = useAnimalStore()
const facilityStore = useFacilityStore()
const roomStore = useRoomStore()

const task = ref(null)
const animals = ref([])
const facilities = ref([])
const rooms = ref([])

const filters = ref({
  sex: "",
  line: "",
  birthDate: "",
  cage: "",
  species: "",
})

const filteredAnimals = computed(() =>
  animals.value.filter(a =>
    (!filters.value.sex || a.Sex === filters.value.sex) &&
    (!filters.value.line || a.LineName === filters.value.line) &&
    (!filters.value.birthDate || a.BirthDate === filters.value.birthDate) &&
    (!filters.value.cage || Number(a.CageId) === Number(filters.value.cage)) &&
    (!filters.value.species || a.Species === filters.value.species)
  )
)

async function loadAnimals() {
  await animalStore.fetchAnimals()
  animals.value = animalStore.animals
}

async function loadFacilities() {
  await facilityStore.fetchFacilities()
  facilities.value = facilityStore.facilities
}

async function loadRooms() {
  await roomStore.fetchRooms()
  rooms.value = roomStore.rooms
}

async function loadTask() {
  const id = route.params.id
  const t = await taskStore.getTask(id)

  task.value = {
    WorkTaskId: t.WorkTaskId,
    Title: t.Title || "",
    Description: t.Description || "",
    Date: t.Date ? new Date(t.Date).toISOString().slice(0, 16) : "",
    AnimalId: t.AnimalId ?? null,
    FacilityId: t.FacilityId ?? null,
    RoomId: t.RoomId ?? null,
    Priority: Number.isInteger(t.Priority) ? t.Priority : 1,
    IsCompleted: t.IsCompleted ?? false
  }
}

async function submitForm() {
  const payload = {
    ...task.value,
    Date: new Date(task.value.Date).toISOString(),
    ModifiedAt: new Date().toISOString(),
    ModifiedBy: "system",
  }

  await taskStore.updateTask(payload)
  alert("Änderungen erfolgreich gespeichert!")
  taskStore.fetchTasks()
  router.push("/tasks")
}

onMounted(async () => {
  await Promise.all([loadAnimals(), loadFacilities(), loadRooms()])
  await loadTask()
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

.form-title {
  margin-bottom: 18px;
  color: #004264;
}

.task-form {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 18px;
}

.full {
  grid-column: 1 / -1;
}

@media (max-width: 820px) {
  .task-form {
    grid-template-columns: 1fr;
  }
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.form-actions.full {
  grid-column: 1 / -1;
  display: flex;
  justify-content: flex-end;
  margin-top: 10px;
}

label {
  font-weight: 600;
  color: #004264;
  margin-bottom: 5px;
}

input,
select,
textarea {
  width: 100%;
  padding: 10px;
  border: 1px solid #ccd9e2;
  border-radius: 6px;
  font-size: 14px;
  margin-top: 5px;
}

input:focus,
select:focus,
textarea:focus {
  border-color: #004264;
  outline: none;
}

.submit-btn {
  background: #fff;
  color: #004264;
  border: 2px solid #004264;
  padding: 10px 20px;
  border-radius: 6px;
  cursor: pointer;
  font-size: 15px;
}

.submit-btn:hover {
  background: #004264;
  color: #fff;
}
</style>
