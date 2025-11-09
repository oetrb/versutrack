<template>
  <AppLayout>
    <PageHeaderCard
      title="Raumübersicht"
      subtitle="Hier können Sie alle Räume einsehen und verwalten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Räume', to: '/rooms' },
        { label: 'Raumübersicht' }
      ]"
    />

    <div class="filter-card card mx-auto">
      <div class="filter-row">
        <div class="filter-header">
          <h4>Filter</h4>
          <p>Wählen Sie ein Standort aus oder suchen Sie nach einem Raum</p>
        </div>

        <div class="filter-body">
          <div class="filter-group">
            <label for="location">Standort</label>
            <select v-model="selectedLocation">
              <option value="">Alle Standorte</option>
              <option
                v-for="loc in locationStore.locations"
                :key="loc.LocationId"
                :value="loc.LocationId"
              >
                {{ loc.Name }}
              </option>
            </select>
          </div>

          <div class="filter-group">
            <label for="searchRoom">Raum suchen</label>
            <input
              type="text"
              id="searchRoom"
              v-model="searchRoom"
              placeholder="z. B. OP-Raum 3"
            />
          </div>
        </div>
      </div>
    </div>

    <div class="content card mx-auto">

      <div class="addRoom-container">
        <button class="addRoom-btn" @click="addRoom"><img src="/src/assets/add.png" alt="add" class="add-icon" /> neuen Raum hinzufügen</button>
      </div>

      <div class="table-section card-section">
        <vue-good-table
          :columns="columns"
          :rows="filteredRooms"
          :search-options="{ enabled: true }"
          :pagination-options="{
            enabled: true,
            perPage: 10,
            nextLabel: 'Weiter',
            prevLabel: 'Zurück',
            rowsPerPageLabel: 'Zeilen pro Seite'
          }"
          style-class="vgt-table striped bordered"
        >
          <template #table-row="props">

            <span v-if="props.column.field === 'Status'">
              <span
                :class="[
                  'status-badge',
                  props.row.Status === 'Gebucht' ? 'status-booked' : 'status-free'
                ]"
              >
                {{ props.row.Status }}
              </span>

              <div
                v-if="props.row.FutureBookingStart"
                class="future-booking"
              >
                {{ props.row.FutureBookingStart }}
              </div>

              <div
                v-if="props.row.Status === 'Gebucht' && props.row.BookingRange"
                class="status-dates"
              >
                {{ props.row.BookingRange }}
              </div>
            </span>

            <span v-else-if="props.column.field === 'Characteristics'">
              <div class="notes-cell">
                <div class="char-line">
                  <strong>Besonderheiten:</strong>
                  <span>{{ props.row.Characteristics || '—' }}</span>
                </div>
                <div class="notes-line">
                  <strong>Hinweise:</strong>
                  <span>{{ props.row.Infos || '—' }}</span>
                </div>
              </div>
            </span>

            <span v-else-if="props.column.field === 'actions'">
            <div class="action-buttons">
              <div class="left-buttons">
                <button class="details-btn" @click.stop="openDetails(props.row)"><img src="/src/assets/details.png" alt="details" class="details-icon" /></button>
                <button class="edit-btn" @click.stop="editRoom(props.row)"><img src="/src/assets/edit.png" alt="edit" class="edit-icon" /></button>
                <button
                  v-if="props.row.Status !== 'Gebucht'"
                  class="booking-btn"
                  @click.stop="createBooking(props.row)"
                >
                  Buchung anlegen
                </button>
                <button
                  v-else
                  class="edit-booking-btn"
                  @click.stop="editBooking(props.row)"
                >
                  Buchung bearbeiten
                </button>
              </div>

              <div class="right-buttons">
                <button class="delete-btn" @click.stop="deleteRoom(props.row)"><img src="/src/assets/delete.png" alt="delete" class="delete-icon" /></button>
              </div>
            </div>
          </span>

            <span v-else>{{ props.formattedRow[props.column.field] }}</span>
          </template>

          <template #emptystate>
            <div style="text-align:center; padding:20px;">Keine Räume gefunden</div>
          </template>
        </vue-good-table>
      </div>
    </div>

    <div v-if="showDetailsModal" class="modal-overlay" @click.self="closeModal">
      <div class="modal-card">
        <div class="modal-header">
          <h3>
            Raum: {{ selectedRoom?.Name || "—" }} - {{ selectedRoom?.Description || "—" }}
            <span style="color:#666; font-size:14px;">
              ({{ selectedRoom?.LocationName || "Unbekannter Standort" }})
            </span>
          </h3>
          <button class="close-btn" @click="closeModal">✕</button>
        </div>

        <div class="modal-body">
          <h4 class="animal-table-title">
            🐾 Tiere im Raum
            <span v-if="filteredAnimals.length">({{ filteredAnimals.length }} gefunden)</span>
          </h4>

          <div class="animal-filters">
          <div class="filter-group">
            <label for="filterSex">Geschlecht</label>
            <select id="filterSex" v-model="filterSex">
              <option value="">Alle</option>
              <option value="M">Männlich</option>
              <option value="F">Weiblich</option>
              <option value="Unbekannt">Unbekannt</option>
            </select>
          </div>

          <div class="filter-group">
            <label for="filterLine">Linie/Stamm</label>
            <select id="filterLine" v-model="filterLine">
              <option value="">Alle Linien</option>
              <option v-for="l in availableLines" :key="l" :value="l">
                {{ l }}
              </option>
            </select>
          </div>

          <div class="filter-group">
            <label for="filterBirthDate">Geburtsdatum</label>
            <select id="filterBirthDate" v-model="filterBirthDate">
              <option value="">Alle</option>
              <option
                v-for="d in availableBirthDates"
                :key="d"
                :value="d"
              >
                {{ d }}
              </option>
            </select>
          </div>

          <div class="filter-group">
            <label for="filterCage">Käfig</label>
            <select id="filterCage" v-model="filterCage">
              <option value="">Alle Käfige</option>
              <option
                v-for="c in availableCages"
                :key="c.CageId"
                :value="c.CageId"
              >
                {{ c.CageNumber || `Käfig ${c.CageId}` }} - {{ c.Type }}
              </option>
            </select>
          </div>
          <div class="filter-group">
            <label>&nbsp;</label>
            <button class="reset-btn" @click="resetAnimalFilters">Filter zurücksetzen</button>
          </div>
        </div>

          <vue-good-table
              :columns="animalColumns"
              :rows="filteredAnimals"
              :search-options="{ 
                enabled: true,
                placeholder: 'Tier suchen...' 
                }"
              :pagination-options="{
                enabled: true,
                perPage: 5,
                nextLabel: 'Weiter',
                prevLabel: 'Zurück',
                rowsPerPageLabel: 'Zeilen pro Seite'
              }"
              style-class="vgt-table condensed"
            >
            <template #table-row="props">
              <span v-if="props.column.field === 'actions'">
                <button class="details-btn" @click.stop="openAnimalDetails(props.row)"><img src="/src/assets/details.png" alt="details" class="details-icon" /></button>
                <button class="edit-btn" @click.stop="editAnimal(props.row)"><img src="/src/assets/edit.png" alt="edit" class="edit-icon" /></button>
               <!-- <button class="delete-btn" @click.stop="deleteAnimal(props.row)">Löschen</button> -->
              </span>

              <span v-else-if="props.column.field === 'AnimalId'">
                {{ props.row.AnimalId }}
              </span>

              <span v-else-if="props.column.field === 'AnimalNumber'">
                {{ props.row.AnimalNumber }}
              </span>

              <span v-else-if="props.column.field === 'Sex'">
                {{ props.row.Sex ? formatSex(props.row.Sex) : '—' }}
              </span>

              <span v-else-if="props.column.field === 'BirthDate'">
                {{ props.row.BirthDate ? formatDateTime(props.row.BirthDate) : '—' }}
              </span>

              <span v-else-if="props.column.field === 'Line'">
                {{ props.row.Line?.Name || '—' }}
              </span>

              <span v-else-if="props.column.field === 'Species'">
                {{ props.row.Species?.Name || '—' }}
              </span>

              <span v-else-if="props.column.field === 'RoomId'">
                {{ props.row.Cage?.Room?.Name || '—' }}
              </span>

              <span v-else-if="props.column.field === 'DeathDate'">
                {{ props.row.DeathDate ? formatDateTime(props.row.DeathDate) : '—' }}
              </span>

              <span v-else-if="props.column.field === 'EntryDate'">
                {{ props.row.EntryDate ? formatDateTime(props.row.EntryDate) : '—' }}
              </span>

              <span v-else-if="props.column.field === 'ExitDate'">
                {{ props.row.ExitDate ? formatDateTime(props.row.ExitDate) : '—' }}
              </span>

              <span v-else>
                {{ props.formattedRow[props.column.field] }}
              </span>
            </template>

            <template #emptystate>
              <div style="text-align:center; padding:20px;">Keine Tiere in diesem Raum</div>
            </template>
          </vue-good-table>
        </div>
      </div>
    </div>

    <div
      v-if="showAnimalDetailsModal"
      class="modal-overlay"
      @click.self="closeAnimalDetailsModal"
    >
      <div class="modal-card small">
        <div class="modal-header">
          <h3>
            🐭 Tierdetails – {{ selectedAnimal?.AnimalNumber || "Unbekannt" }}
          </h3>
          <button class="close-btn" @click="closeAnimalDetailsModal">✕</button>
        </div>

        <div class="modal-body">
          <div class="animal-details-grid">
            <div><strong>Tier-ID:</strong> {{ selectedAnimal?.AnimalId || "—" }}</div>
            <div><strong>Tiernummer:</strong> {{ selectedAnimal?.AnimalNumber || "—" }}</div>
            <div><strong>Geschlecht:</strong> {{ formatSex(selectedAnimal?.Sex) || "—" }}</div>
            <div><strong>Geburtstag:</strong> {{ selectedAnimal?.BirthDate ? formatDateTime(selectedAnimal.BirthDate) : "—" }}</div>
            <div><strong>Generation:</strong> {{ selectedAnimal?.Generation || "—" }}</div>
            <div><strong>Linie/Stamm:</strong> {{ selectedAnimal?.Line?.Name || "—" }}</div>
            <div><strong>Spezies:</strong> {{ selectedAnimal?.Species?.Name || "—" }}</div>
            <div><strong>Mutter-ID:</strong> {{ selectedAnimal?.MotherId || "—" }}</div>
            <div><strong>Vater-ID:</strong> {{ selectedAnimal?.FatherId || "—" }}</div>
            <div><strong>Herkunft:</strong> {{ selectedAnimal?.Origin || "—" }}</div>
            <div><strong>Eingangsdatum:</strong> {{ formatDateTime(selectedAnimal?.EntryDate) || "—" }}</div>
            <div><strong>Ausgangsdatum:</strong> {{ formatDateTime(selectedAnimal?.ExitDate) || "—" }}</div>
            <div><strong>Genotyp:</strong> {{ selectedAnimal?.Genotype || "—" }}</div>
            <div><strong>Käfig-ID und Typ:</strong> {{ selectedAnimal?.CageId || "—" }} - {{ selectedAnimal.Cage?.Type || "—" }}</div>
            <div><strong>Raum-Name:</strong> {{ selectedAnimal?.Cage?.Room?.Name || "—" }}</div>
            <div><strong>Kommentar:</strong> {{ selectedAnimal?.Comment || "—" }}</div>
            <div><strong>Ohrbiopsien:</strong> {{ selectedAnimal?.Earbiopsies || "—" }}</div>
            <div><strong>Genehmigungsnummer:</strong> {{ selectedAnimal?.ApprovalId || "—" }}</div>
          </div>
        </div>
      </div>
    </div>


  </AppLayout>
</template>

<script setup>
import { ref, computed, onMounted } from "vue"
import { useRouter } from "vue-router"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"

import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"

import { useLocationStore } from "../stores/locationStore"
import { useRoomStore } from "../stores/roomStore"
import { useAnimalStore } from "../stores/animalStore"
import { useRoomBookingStore } from "../stores/roomBookingStore"

import { formatDateTime, formatSex } from "../services/helpers"
import dayjs from 'dayjs'


const locationStore = useLocationStore()
const roomStore = useRoomStore()
const animalStore = useAnimalStore()
const roomBookingStore = useRoomBookingStore()

const router = useRouter()

const selectedLocation = ref("")
const searchRoom = ref("")
const showDetailsModal = ref(false)
const selectedRoom = ref(null)
const showAnimalDetailsModal = ref(false)
const selectedAnimal = ref(null)

const availableCages = ref([])
const availableSpecies = ref([])
const availableLines = ref([])


onMounted(async () => {
  await locationStore.fetchLocations()
  await roomStore.fetchRooms()
  await animalStore.fetchAnimals()
  console.log(animalStore.animals)
})

const columns = [
  { label: "Standort", field: "LocationName" },
  { label: "Raumname", field: "Name" },
  { label: "Beschreibung", field: "Description" },
  { label: "Tieranzahl", field: "Animals" },
  { label: "Status", field: "Status" },
  { label: "Kamera-Link", field: "CameraLinks" },
  { label: "Besonderheiten/Hinweise", field: "Characteristics" },
  { label: "Aktionen", field: "actions" },
]

const filteredRooms = computed(() => {
  const rooms = roomStore.rooms || []
  const locations = locationStore.locations || []

  let filtered = [...rooms]

  if (selectedLocation.value) {
    filtered = filtered.filter(
      r => Number(r.LocationId) === Number(selectedLocation.value)
    )
  }

  if (searchRoom.value.trim()) {
    const term = searchRoom.value.trim().toLowerCase()
    filtered = filtered.filter(r =>
      (r.Name?.toLowerCase().includes(term)) ||
      (r.Description?.toLowerCase().includes(term))
    )
  }

  return filtered.map(room => {
    const locationName =
      locations.find(l => l.LocationId === room.LocationId)?.Name || "—"

    const animalsInRoom = animalStore.animals.filter(
      a => a.Cage?.RoomId === room.RoomId
    )
    const animalCount = animalsInRoom.length

    const bookings = roomBookingStore.bookings.filter(
      b => b.RoomId === room.RoomId
    )

    const now = new Date()
    let activeBooking = null
    let futureBooking = null

    for (const b of bookings) {
      const start = new Date(b.StartTime)
      const end = new Date(b.EndTime)

      if (start <= now && end >= now) {
        activeBooking = b
        break
      }

      if (!activeBooking && start > now && !futureBooking) {
        futureBooking = b
      }
    }

    let status = "Ungebucht"
    let bookingRange = null
    let futureStartDisplay = null
    let projectCode = null

    if (activeBooking) {
      status = "Gebucht"
      const start = new Date(activeBooking.StartTime)
      const end = new Date(activeBooking.EndTime)
      bookingRange = `${start.toLocaleDateString()} - ${end.toLocaleDateString()}`
      projectCode = activeBooking?.Project?.ProjectCode
    }
    else if (futureBooking) {
      const start = new Date(futureBooking.StartTime)
      futureStartDisplay = `bis: ${start.toLocaleDateString()}`
    }

    return {
      ...room,
      LocationName: locationName,
      Animals: animalCount,
      Status: status,
      BookingRange: bookingRange,
      ProjectCode: projectCode,
      FutureBookingStart: futureStartDisplay
    }
  })
})


const animalColumns = [
  { label: "Spezie", field: "Species" },
  { label: "Linie", field: "Line" },
  { label: "Tiernummer", field: "AnimalNumber" , tdClass: "sticky-id", thClass: "sticky-id" },
  { label: "Geschlecht", field: "Sex" },
  { label: "Status", field: "Status" },
  { label: "Geburtstag", field: "BirthDate" },
  { label: "Genotyp", field: "Genotype" },
  { label: "Generation", field: "Generation" },
  { label: "Mutter-ID", field: "MotherId" },
  { label: "Vater-ID", field: "FatherId" },
  { label: "Herkunft", field: "Origin" },
  { field: "Tier-ID", label: "ID" },
  { label: "Eingangsdatum", field: "EntryDate" },
  { label: "Raum-ID", field: "RoomId" },
  { label: "Käfig-ID", field: "CageId" },
  { label: "Zustand", field: "HealthStatus" },
  { label: "Ohrbiopsien", field: "Earbiopsies" },
  { label: "Ausgangsdatum", field: "ExitDate" },
  { label: "Kommentar", field: "Comment" },
  { label: "Genehmigungsnummer", field: "ApprovalId" },
  { label: "Aktionen", field: "actions" },
]

const filterCage = ref("")
const filterSpecies = ref("")
const filterSex = ref("")
const filterLine = ref("")
const filterBirthDate = ref("")

const filteredAnimals = computed(() => {
  let animals = animalStore.animals || []

  if (selectedRoom.value) {
    animals = animals.filter(a => a.Cage?.RoomId === selectedRoom.value.RoomId)
  }

  if (filterSpecies.value)
    animals = animals.filter(a => a.Species?.Name === filterSpecies.value)

  if (filterCage.value)
    animals = animals.filter(a => a.CageId === filterCage.value)

  if (filterSex.value) {
      if (filterSex.value == 'Unbekannt') {
        animals = animals.filter(a => a.Sex === 0)
      }

      if (filterSex.value == 'M') {
        animals = animals.filter(a => a.Sex === 1)
      }

      if (filterSex.value == 'F') {
        animals = animals.filter(a => a.Sex === 2)
      }
  }

  if (filterLine.value)
    animals = animals.filter(a => a.Line?.Name === filterLine.value)

  if (filterBirthDate.value) {
    animals = animals.filter(
      a => a.BirthDate &&
      dayjs(a.BirthDate).format("DD.MM.YYYY") === filterBirthDate.value
    )
  }

  return animals
})

function resetAnimalFilters() {
  filterCage.value = ""
  filterSpecies.value = ""
  filterSex.value = ""
  filterLine.value = ""
  filterBirthDate.value = ""
}

function createBooking(room) {
  router.push({ name: "CreateRoomBookingView", params: { roomId: room.RoomId } })
}

function editBooking(booking) {
  router.push({ name: "EditRoomBookingView", params: { roomBookingId: booking.RoomBookings[0].RoomBookingId } })
}

function editRoom(room) {
  room.RoomId
  router.push({ name: "EditRoomView", params: { roomId: room.RoomId } })
}

function openDetails(room) {
  selectedRoom.value = room
  showDetailsModal.value = true

  const animals = animalStore.animals.filter(a => a.Cage?.RoomId === room.RoomId)

  availableCages.value = [
    ...new Map(animals.filter(a => a.Cage).map(a => [a.Cage.CageId, a.Cage])).values()
  ]

  availableSpecies.value = [
    ...new Set(animals.map(a => a.Species?.Name).filter(Boolean))
  ]

  availableLines.value = [
    ...new Set(animals.map(a => a.Line?.Name).filter(Boolean))
  ]
}

const availableBirthDates = computed(() => {
  return [
    ...new Set(
      filteredAnimals.value
        .filter(a => a.BirthDate)
        .map(a => 
          dayjs(a.BirthDate).format("DD.MM.YYYY")
        )
    )
  ]
})

function closeModal() {
  showDetailsModal.value = false
  selectedRoom.value = null
}

function deleteRoom(room) {
  if (confirm(`Raum "${room.Name}" wirklich löschen?`)) {
    roomStore.deleteRoom(room.RoomId)
  }
}

function addRoom() {
  router.push({ name: "CreateRoomView" })
}

function openAnimalDetails(animal) {
  selectedAnimal.value = animal
  showAnimalDetailsModal.value = true

  console.log("Animal:", selectedAnimal)
}

function closeAnimalDetailsModal() {
  showAnimalDetailsModal.value = false
  selectedAnimal.value = null
}

function editAnimal(animal) {
  console.log(animal)
  router.push({ name: "EditAnimalView", params: { id: animal.AnimalId } })
}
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

.filter-card {
  background: #fdfdfd;
  padding: 15px 25px;
  border-radius: 8px;
  box-shadow: 0 3px 6px rgba(0, 0, 0, 0.05);
  margin-bottom: 20px;
}

.filter-row {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  flex-wrap: wrap;
  gap: 20px;
}

.filter-header h4 {
  color: #004264;
  font-weight: 600;
  margin: 0;
}

.filter-header p {
  color: #555;
  font-size: 14px;
  margin: 3px 0 0 0;
}

.filter-body {
  display: flex;
  gap: 30px;
  flex-wrap: wrap;
  justify-content: flex-end;
  align-items: center;
}

.filter-group {
  display: flex;
  flex-direction: column;
  min-width: 200px;
}

.filter-group label {
  color: #004264;
  font-weight: 600;
  margin-bottom: 4px;
}

.filter-group select,
.filter-group input {
  padding: 8px;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 14px;
  background: white;
}

.table-section {
  margin-top: 20px;
}

.status-badge {
  display: inline-block;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 13px;
  font-weight: 600;
  text-align: center;
  min-width: 90px;
}
.status-booked {
  background-color: #27ae60;
  color: white;
}
.status-free {
  background-color: #bdc3c7;
  color: #2c3e50;
}
.status-dates, .future-booking {
  font-size: 12px;
  color: #2c3e50;
  margin-top: 4px;
  text-align: center;
}

.notes-cell {
  display: flex;
  flex-direction: column;
  gap: 4px;
  line-height: 1.3;
  font-size: 13px;
  max-width: 250px;
  white-space: normal;
  word-wrap: break-word;
}
.char-line strong,
.notes-line strong {
  color: #004264;
  margin-right: 4px;
}
.notes-line {
  border-top: 1px dashed #ccc;
  padding-top: 4px;
}

.details-btn,
.edit-btn,
.booking-btn,
.edit-booking-btn,
.delete-btn {
  border-radius: 6px;
  padding: 5px 12px;
  font-size: 13px;
  cursor: pointer;
  transition: all 0.2s ease-in-out;
  background: #fff;
}
.details-btn,
.edit-btn,
.booking-btn,
.edit-booking-btn {
  border: 2px solid #004264;
  color: #004264;
  margin-right: 10px;
}
.details-btn:hover,
.edit-btn:hover,
.booking-btn:hover,
.edit-booking-btn:hover {
  background: #004264;
  color: white;
  transform: scale(1.03);
}
.booking-btn,
.edit-booking-btn {
  width: 150px;     
  text-align: center; 
  white-space: nowrap;  
}

.delete-btn {
  border: 2px solid #c0392b;
  color: #c0392b;
}
.delete-btn:hover {
  background: #e74c3c;
  color: white;
  transform: scale(1.03);
}

.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 2000;
}
.modal-card {
  background: white;
  border-radius: 10px;
  padding: 20px;
  width: 100%;
  max-width: 90%;     
  max-height: 80%;     
  overflow-y: auto;  
  overflow-x: hidden;     
  box-shadow: 0 5px 20px rgba(0, 0, 0, 0.25);
  display: flex;
  flex-direction: column;
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid #eee;
  padding-bottom: 10px;
}
.modal-header h3 {
  color: #004264;
  margin: 0;
}
.modal-body {
  padding: 15px 0;
  color: #333;
}
.animal-table-title {
  margin-bottom: 10px;
  color: #004264;
  font-weight: 600;
}
.close-btn {
  background: transparent;
  border: none;
  font-size: 18px;
  cursor: pointer;
  color: #555;
}
.close-btn:hover {
  color: #000;
}

.animal-filters {
  display: flex;
  gap: 20px;
  margin: 10px 0 20px 0;
  flex-wrap: wrap;
  align-items: flex-end;
}

.animal-filters .filter-group {
  display: flex;
  flex-direction: column;
}

.animal-filters select {
  padding: 6px 8px;
  border-radius: 6px;
  border: 1px solid #ccc;
}

.reset-btn {
  background: white;
  border: 2px solid #004264;
  color: #004264;
  padding: 6px 12px;
  border-radius: 6px;
  cursor: pointer;
  transition: 0.2s;
}

.reset-btn:hover {
  background: #004264;
  color: white;
}

.addRoom-container {
  display: flex;
  justify-content: flex-end;
  margin-bottom: 10px;
}

.addRoom-btn {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 8px 16px;
  border-radius: 6px;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s ease;
}

.addRoom-btn:hover {
  background-color: #004264;
  color: white;
}

.add-icon, .edit-icon, .delete-icon, .details-icon {
  width: 22px;
  height: 22px;
  vertical-align: middle;
}

.add-icon {
  margin-right: 10px;
}

.action-buttons {
  display: flex;
  align-items: center;
  width: 100%;
}

.left-buttons {
  display: flex;
}

.right-buttons {
  display: flex;
}

.delete-btn {
  border: 2px solid #c0392b;
  color: #c0392b;
  background: #fff;
  border-radius: 6px;
  padding: 5px 12px;
  cursor: pointer;
  transition: all 0.2s ease-in-out;
}

.delete-btn:hover {
  background: #e74c3c;
  color: white;
  transform: scale(1.03);
}

.modal-card.small {
  max-width: 600px;
}

.animal-details-grid {
  display: grid;
  grid-template-columns: 1fr;
  gap: 8px;
  margin-top: 10px;
}

.animal-details-grid strong {
  color: #004264;
  margin-right: 6px;
}

:deep(.vgt-table thead th.sticky-id) {
  position: sticky;
  left: 0;
  z-index: 3;
  background: #f5f6f8 !important;
  box-shadow: 2px 0 5px rgba(0,0,0,0.08);
}

:deep(.vgt-table tbody td.sticky-id) {
  position: sticky;
  left: 0;
  z-index: 2;
  background: #ffffff !important;
  box-shadow: 2px 0 5px rgba(0,0,0,0.06);
}
</style>
