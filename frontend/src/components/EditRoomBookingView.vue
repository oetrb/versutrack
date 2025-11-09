<template>
  <AppLayout>
    <PageHeaderCard
      title="Buchung bearbeiten"
      subtitle="Bestehende Buchung bearbeiten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Räume', to: '/rooms' },
        { label: 'Raumbuchung', to: '/roombooking' },
        { label: 'Buchung bearbeiten' }
      ]"
    />

    <div class="content card mx-auto">
      <div class="card-section header">
        <h2>Buchung bearbeiten</h2>
      </div>

      <form @submit.prevent="submitForm">
        <div class="form-grid">
          <div class="form-item">
            <label for="facilitySelect">Facility:</label>
            <select id="facilitySelect" v-model="form.facilityId" @change="onFacilityChange">
              <option value=null disabled>Bitte wählen...</option>
              <option
                v-for="facility in facilityStore.facilities"
                :key="facility.FacilityId"
                :value="facility.FacilityId"
              >
                {{ facility.FacilityName }}
              </option>
            </select>
          </div>

          <div class="form-item required">
            <label for="startDate">Startzeit: <span class="required">*</span></label>
            <input id="startDate" type="datetime-local" v-model="form.startTime" required />
          </div>

          <div class="form-item">
            <label for="projectSelect">Projekt (optional):</label>
            <select id="projectSelect" v-model="form.projectId">
              <option value=null>Kein Projekt ausgewählt</option>
              <option
                v-for="project in filteredProjects"
                :key="project.ProjectId"
                :value="project.ProjectId"
              >
                {{ project.Title }}
              </option>
            </select>
          </div>

          <div class="form-item required">
            <label for="endDate">Endzeit: <span class="required">*</span></label>
            <input id="endDate" type="datetime-local" v-model="form.endTime" required />
          </div>

          <div class="form-item">
            <label for="roomSelect">Raum: <span class="required">*</span></label>
            <select id="roomSelect" v-model="form.roomId" required @change="onRoomChange">
              <option value=null disabled>Bitte wählen...</option>
              <option
                v-for="room in roomStore.rooms"
                :key="room.RoomId"
                :value="room.RoomId"
              >
                {{ room.Name }} - {{ room.Description }}
              </option>
            </select>
          </div>

          <div class="form-item">
            <label for="color">Farbe:</label>
            <div class="color-picker">
              <span>Wählen Sie eine Farbe für die Buchung:</span>
              <div class="color-swatches">
                <div
                  v-for="c in colorOptions"
                  :key="c"
                  class="swatch"
                  :style="{ backgroundColor: c, border: c === form.color ? '2px solid #004264' : '1px solid #ccc' }"
                  @click="form.color = c"
                  :title="c"
                ></div>
              </div>
              <div class="color-input">
                <span>Oder wählen Sie die Farbe individuell aus:</span>
                <input id="color" type="color" v-model="form.color" />
                <input
                  type="text"
                  v-model="form.color"
                  class="hex-input"
                  maxlength="7"
                  placeholder="#RRGGBB"
                />
              </div>
            </div>
          </div>

          <div class="form-item">
            <label for="animalSelect">Tier (optional):</label>
            <select id="animalSelect" v-model="form.animalId">
              <option value=null>Kein Tier ausgewählt</option>
              <option
                v-for="animal in filteredAnimals"
                :key="animal.AnimalId"
                :value="animal.AnimalId"
              >
                {{ animal.AnimalNumber }}
              </option>
            </select>
          </div>

          <div class="form-item" id="comment-section">
            <label for="comment">Kommentar:</label>
            <textarea
              id="comment"
              v-model="form.comment"
              maxlength="400"
              rows="3"
              placeholder="Zusätzliche Bemerkungen..."
            ></textarea>
          </div>
        </div>

        <div v-if="error" class="error-box">{{ error }}</div>

        <div class="form-actions">
          <button class="btn save" type="submit">Speichern</button>
          <button class="btn cancel" type="button" @click="cancel">Abbrechen</button>
        </div>
      </form>
    </div>
  </AppLayout>
</template>


<script setup>
import { ref, computed, onMounted } from "vue"
import { useRouter } from "vue-router"

import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"

import { useRoomBookingStore } from "../stores/roomBookingStore"
import { useRoomStore } from "../stores/roomStore"
import { useFacilityStore } from "../stores/facilityStore"
import { useAnimalStore } from "../stores/animalStore"
import { useProjectStore } from "../stores/projectStore"


const router = useRouter()

const bookingStore = useRoomBookingStore()
const roomStore = useRoomStore()
const facilityStore = useFacilityStore()
const animalStore = useAnimalStore()
const projectStore = useProjectStore()

const form = ref({
  userId: 0,
  facilityId: null,
  roomId: null,
  animalId: null,
  projectId: null,
  startTime: "",
  endTime: "",
  comment: "",
  color: "#004264"
})


const error = ref("")
const colorOptions = ["#004264", "#1E90FF", "#20B2AA", "#FF6347", "#FFD700", "#9932CC", "#2E8B57", "#708090", "#FF69B4", "#8B4513"]

onMounted(async () => {
  await facilityStore.fetchFacilities()
  await roomStore.fetchRooms()
  await animalStore.fetchAnimals()
  await projectStore.fetchProjects()

  const route = router.currentRoute.value
  const roomBookingId = Number(route.params.roomBookingId)

  if (roomBookingId) {
    console.log("📦 Lade Buchung:", roomBookingId)
    const booking = await bookingStore.fetchBookingById(roomBookingId)
    if (booking) {
      form.value = {
        userId: booking.UserId || 0,
        facilityId: booking.FacilityId || null,
        roomId: booking.RoomId || null,
        animalId: booking.AnimalId || null,
        projectId: booking.ProjectId || null,
        startTime: booking.StartTime ? booking.StartTime.slice(0, 16) : "",
        endTime: booking.EndTime ? booking.EndTime.slice(0, 16) : "",
        comment: booking.Comment || "",
        color: booking.Color || "#004264"
      }
    }
  }
})


const filteredProjects = computed(() => {
  if (!form.value.facilityId) return projectStore.projects
  return projectStore.projects.filter(
    p => String(p.FacilityId) === String(form.value.facilityId)
  )
})

const filteredAnimals = computed(() => {
  if (!form.value.roomId) return animalStore.animals
  return animalStore.animals.filter(
    a => !a.RoomId || String(a.RoomId) === String(form.value.roomId)
  )
})

async function submitForm() {
  error.value = ""

  console.log("Form Data:", form.value)

  if (!form.value.roomId || !form.value.startTime || !form.value.endTime) {
    error.value = "Bitte alle Pflichtfelder ausfüllen."
    return
  }

  const start = new Date(form.value.startTime)
  const end = new Date(form.value.endTime)

  if (end <= start) {
    error.value = "Endzeit muss nach der Startzeit liegen."
    return
  }

  const route = router.currentRoute.value
  const roomBookingId = Number(route.params.roomBookingId)
  const booking = await bookingStore.fetchBookingById(roomBookingId)

const payload = {
  RoomBookingId: roomBookingId,
  RoomId: form.value.roomId,
  FacilityId: form.value.facilityId || null,
  StartTime: new Date(form.value.startTime).toISOString(),
  EndTime: new Date(form.value.endTime).toISOString(),
  Comment: form.value.comment || "",
  Color: form.value.color || "#004264",

  AnimalId: form.value.animalId || null,
  ProjectId: form.value.projectId || null,

  CreatedAt: booking.CreatedAt || new Date().toISOString(),
  CreatedBy: booking.CreatedBy || "admin",
  ModifiedAt: new Date().toISOString(),
  ModifiedBy: "admin",

  RowVersion: booking.RowVersion || "AAAAAAA==",

}

  try {
    await bookingStore.updateBooking(payload.RoomBookingId, payload)
    router.push({ name: "RoomBookingView" })
  } catch (err) {
    if (err.response?.status === 409) {
      alert("Dieser Raum ist im gewählten Zeitraum bereits belegt.")
    } else if (err.response?.status === 400) {
      alert("Ungültige Buchungsdaten. Bitte überprüfen Sie Ihre Eingaben.")
    } else if (err.response?.status === 500) {
      alert("Interner Serverfehler. Bitte wenden Sie sich an den Administrator.")
    } else {
      alert("Fehler beim Erstellen der Buchung.")
    }
    throw err
  }
}

function cancel() {
  router.push({ name: "RoomBookingView" })
}
</script>

<style scoped>
.content {
  position: relative;
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  margin: 20px auto;
}

.card-section.header {
  border-bottom: 1px solid #e0e7ef;
  margin-bottom: 12px;
}
.card-section.header h2 {
  font-size: 20px;
  color: #004264;
  font-weight: 700;
}

.form-grid {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.form-item {
  display: flex;
  flex-direction: column;
  gap: 4px;
}
.form-item.full {
  grid-column: 1 / -1;
}

label {
  font-size: 13px;
  font-weight: 600;
  color: #004264;
}

select,
input,
textarea {
  border: 1px solid #ccd9e2;
  border-radius: 6px;
  padding: 6px 8px;
  font-size: 13px;
  transition: border-color .2s, box-shadow .2s;
}
select:focus,
input:focus,
textarea:focus {
  outline: none;
  border-color: #004264;
  box-shadow: 0 0 0 2px rgba(0,66,100,.15);
}
textarea {
  resize: vertical;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 16px;
}

.btn {
  border: 1px solid #004264;
  border-radius: 6px;
  padding: 6px 12px;
  font-size: 13px;
  font-weight: 600;
  color: #004264;
  background: white;
  cursor: pointer;
  transition: all .2s;
}
.btn:hover {
  background: #004264;
  color: white;
}
.btn.save {
  background: #004264;
  color: white;
}
.btn.save:hover {
  background: #00608f;
}
.btn.cancel {
  border-color: #b00020;
  color: #b00020;
}
.btn.cancel:hover {
  background: #b00020;
  color: white;
}

.error-box {
  margin-top: 10px;
  background: #ffe0e0;
  border: 1px solid #ffb5b5;
  color: #800;
  border-radius: 6px;
  padding: 6px 10px;
  font-size: 13px;
}

.color-group {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.color-picker {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.color-swatches {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.swatch {
  width: 28px;
  height: 28px;
  border-radius: 6px;
  cursor: pointer;
  transition: transform 0.15s ease, box-shadow 0.15s ease;
}

.swatch:hover {
  transform: scale(1.1);
  box-shadow: 0 0 4px rgba(0, 0, 0, 0.2);
}

.color-input {
  display: flex;
  align-items: center;
  gap: 10px;
}

.color-input input[type="color"] {
  width: 40px;
  height: 34px;
  border: none;
  cursor: pointer;
  background: transparent;
}

.hex-input {
  border: 1px solid #ccd9e2;
  border-radius: 6px;
  padding: 6px 10px;
  font-size: 14px;
  width: 100px;
  text-transform: uppercase;
  font-family: monospace;
  text-align: center;
}

.hex-input:focus {
  border-color: #004264;
  outline: none;
}

.required {
  color: red;
  margin-left: 2px;
}

.form-grid {
  display: grid;
  gap: 16px 24px;
}

.form-item {
  display: flex;
  flex-direction: column;
  gap: 4px;
  width: 100%;
}

.form-item label[for="color"] {
  margin-bottom: 8px;
  width: 100%;
}

.form-item:has(#color) {
  display: flex;
  flex-direction: column;
  padding: 12px 0;
  background: #f9fbfc;
  border-radius: 8px;
}

.color-picker {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  width: 100%;
}

.color-swatches {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.color-input {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 10px;
}

@media (max-width: 768px) {
  .form-grid {
    grid-template-columns: 1fr;
  }
}
</style>
