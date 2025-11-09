<template>
  <AppLayout>
    <PageHeaderCard
      title="Raum bearbeiten"
      subtitle="Vorhandene Raumdaten aktualisieren"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Räume', to: '/rooms' },
        { label: 'Raumübersicht', to: '/roomoverview' },
        { label: 'Raum bearbeiten' }
      ]"
    />

    <div class="content card mx-auto" v-if="roomLoaded">
      <form @submit.prevent="updateRoom">
        <div class="form-grid">
          
          <div class="form-group">
            <label for="location">Standort</label>
            <select v-model="form.LocationId" id="location" required>
              <option value="">— Standort auswählen —</option>
              <option
                v-for="loc in locations"
                :key="loc.LocationId"
                :value="loc.LocationId"
              >
                {{ loc.Name }}
              </option>
            </select>
          </div>

          <div class="form-group">
            <label for="name">Raumname</label>
            <input
              v-model="form.Name"
              id="name"
              type="text"
              required
            />
          </div>

          <div class="form-group full">
            <label for="description">Beschreibung</label>
            <textarea
              v-model="form.Description"
              id="description"
              rows="2"
              placeholder="Kurzbeschreibung"
            ></textarea>
          </div>

          <div class="form-group">
            <label for="infos">Hinweise</label>
            <input v-model="form.Infos" id="infos" type="text" />
          </div>

          <div class="form-group">
            <label for="cameraLinks">Kamera-Links</label>
            <input v-model="form.CameraLinks" id="cameraLinks" type="text" />
          </div>

          <div class="form-group">
            <label for="characteristics">Besonderheiten</label>
            <input v-model="form.Characteristics" id="characteristics" type="text" />
          </div>

          <div class="form-group">
            <label for="createdBy">Erstellt von</label>
            <input v-model="form.CreatedBy" id="createdBy" type="text" disabled />
          </div>

          <div class="form-group">
            <label for="createdAt">Erstellt am</label>
            <input v-model="form.CreatedAt" id="createdAt" type="datetime-local" disabled />
          </div>
        </div>

        <div class="form-actions">
          <button type="submit" class="save-btn">💾 Änderungen speichern</button>
          <button type="button" class="cancel-btn" @click="cancel">✖ Abbrechen</button>
        </div>
      </form>
    </div>

    <div v-else class="loading">⏳ Raumdaten werden geladen...</div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted } from "vue"
import { useRoute, useRouter } from "vue-router"
import axios from "axios"
import { useRoomStore } from "../stores/roomStore"
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"

const router = useRouter()
const route = useRoute()
const roomStore = useRoomStore()

const locations = ref([])
const form = ref({
  RoomId: null,
  Name: "",
  Description: "",
  LocationId: "",
  Infos: "",
  CameraLinks: "",
  Characteristics: "",
  CreatedAt: "",
  CreatedBy: ""
})
const roomLoaded = ref(false)

onMounted(async () => {
  try {
    const res = await axios.get("/Locations")
    locations.value = res.data

    const roomId = route.params.roomId
    console.log("🔹 Room ID:", roomId)

    const existing = roomStore.rooms.find(r => r.RoomId === Number(roomId)) 
      || (await axios.get(`/Rooms/${roomId}`)).data

    if (existing) {
      form.value = {
        ...existing,
        CreatedAt: existing.CreatedAt
          ? existing.CreatedAt.slice(0, 16)
          : new Date().toISOString().slice(0, 16)
      }
      roomLoaded.value = true
      console.log("Raumdaten geladen:", existing)
    }
  } catch (err) {
    console.error("Fehler beim Laden des Raums:", err)
    alert("Fehler beim Laden der Raumdaten.")
  }
})

async function updateRoom() {
  try {
    const payload = {
      RoomId: form.value.RoomId,
      Name: form.value.Name,
      Description: form.value.Description,
      LocationId: form.value.LocationId,
      Infos: form.value.Infos || "",
      CameraLinks: form.value.CameraLinks || "",
      Characteristics: form.value.Characteristics || "",
      CreatedBy: form.value.CreatedBy || "admin",
      CreatedAt: new Date(form.value.CreatedAt || new Date()).toISOString(),
      RowVersion: form.value.RowVersion || null,
    }

    await roomStore.updateRoom(payload)
    alert("Raum erfolgreich aktualisiert!")
    router.push("/roomoverview")
  } catch (err) {
    console.error("Fehler beim Aktualisieren:", err)
    alert("Fehler beim Aktualisieren des Raums.")
  }
}

function cancel() {
  router.push("/roomoverview")
}
</script>

<style scoped>
.content {
  position: relative;
  z-index: 2;
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  margin: 20px auto;
}

.form-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 24px 40px;
}

.form-group {
  display: flex;
  flex-direction: column;
}

.form-group.full {
  grid-column: span 2;
}

.form-group label {
  font-weight: 600;
  color: #004264;
  margin-bottom: 6px;
}
.form-group input,
.form-group textarea,
.form-group select {
  border: 1px solid #ccc;
  border-radius: 6px;
  padding: 10px;
  font-size: 14px;
  transition: border-color 0.2s;
}
.form-group input:focus,
.form-group textarea:focus,
.form-group select:focus {
  outline: none;
  border-color: #004264;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 25px;
}

.save-btn,
.cancel-btn {
  padding: 10px 18px;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
  font-size: 14px;
}

.save-btn {
  background-color: #004264;
  color: white;
  border: 2px solid #004264;
}
.save-btn:hover {
  background-color: #003452;
}

.cancel-btn {
  background-color: white;
  border: 2px solid #777;
  color: #555;
}
.cancel-btn:hover {
  background-color: #eee;
}

.loading {
  text-align: center;
  color: #004264;
  font-weight: 600;
  margin-top: 40px;
}

@media (max-width: 768px) {
  .form-grid {
    grid-template-columns: 1fr;
  }
}
</style>
