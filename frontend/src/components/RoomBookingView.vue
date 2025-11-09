<template>
  <AppLayout>
    <PageHeaderCard
      title="Raumbuchungen"
      subtitle="Hier können Sie alle Raumbuchungen einsehen und verwalten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Räume', to: '/rooms' },
        { label: 'Raumbuchung' }
      ]"
    />

    <div class="content card mx-auto">
      <div class="card-section">
        <div class="actions">
          <div class="left-actions"></div>
          <div class="right-actions">
            <button class="btn add" @click="createBooking"><img src="/src/assets/add.png" alt="add" class="add-icon" /> neue Buchung hinzufügen</button>
            <button class="btn export" @click="exportAll"><img src="/src/assets/arrow.png" alt="export" class="export-icon" /> Buchungen exportieren</button>
          </div>
        </div>
      </div>

      <div class="filter-card card-section">
        <div class="filter-header">
          <span class="filter-title">🔍 Filteroptionen</span>
        </div>
        <div class="filter-grid">
          <div class="filter-item">
            <label for="locSelect">Standort:</label>
            <select id="locSelect" v-model="selectedLocation">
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
          <div class="filter-item checkbox-item">
            <label>
              <input type="checkbox" v-model="showOnlyBooked" />
              Nur belegte Räume
            </label>
          </div>
          <div class="filter-item search-item">
            <label for="searchInput">Raumname:</label>
            <input id="searchInput" type="text" v-model="searchQuery" placeholder="z. B. OP-Raum 3" />
          </div>
        </div>
      </div>

      <div class="calendar-header">
        <button @click="prevMonth" class="nav-btn"><ChevronLeft size="20" /></button>
        <span>{{ monthYear }}</span>
        <button @click="nextMonth" class="nav-btn"><ChevronRight size="20" /></button>
      </div>

      <div
        class="timeline-calendar"
        :style="{
          '--dayWidth': dayWidth + 'px',
          '--standortW': STANDORT_W + 'px',
          '--roomW': ROOM_W + 'px'
        }"
      >
        <div class="timeline-header">
          <div class="standort-head"></div>
          <div class="corner-cell">
            <div class="corner-label tag">Tag</div>
            <div class="corner-label raum">Raum</div>
          </div>

          <div class="days-header">
            <div
              v-for="d in daysInMonth"
              :key="d.dateStr"
              class="day-header"
              :class="{
                today: d.dateStr === todayStr,
                weekend: ['Sa','So'].includes(d.weekday),
                'other-month': d.isOtherMonth
              }"
            >
              <div class="weekday">{{ d.weekday }}</div>
              <div class="day-number">{{ d.day }}</div>
            </div>
          </div>
        </div>

        <div class="timeline-body">
          <template v-for="loc in groupedLocations" :key="loc.id">
            <div class="standort-block">
              <div class="standort-label">
                <div class="vertical-text">{{ loc.name }}</div>
              </div>

              <div class="standort-rooms">
                <div v-for="room in loc.rooms" :key="room.RoomId" class="timeline-row">
                  <div class="room-label">{{ room.Name }} ({{ room.Description }})</div>

                  <div class="days-row">
                    <div
                      v-for="d in daysInMonth"
                      :key="d.dateStr"
                      class="day-cell"
                      :class="{
                        today: d.dateStr === todayStr,
                        'other-month': d.isOtherMonth
                      }"
                    >
                      <div class="hour-grid">
                        <div
                          v-for="h in hourTicks"
                          :key="h"
                          class="hour-line"
                          :style="{ left: `${(h / 24) * dayWidth}px` }"
                        ></div>
                      </div>
                    </div>

                    <div class="bars-layer">
                      <div
                        v-for="b in getOverlappingBookingsForRoom(room.RoomId)"
                        :key="b.RoomBookingId"
                        class="booking-bar"
                        :style="getBarStyleClampedToMonth(b)"
                        @mouseenter="showTooltip($event)"
                        @mouseleave="hideTooltip($event)"
                        @click="openBookingModal(b)"
                      >
                        {{ b.Room?.Name }}

                        <div class="booking-tooltip" data-tooltip>
                          <div class="bookingdetails1">
                            <p><strong>Raum:</strong> {{ b.Room?.Name }} - {{ b.Room?.Description }}</p>
                            <p><strong>Zeitraum:</strong> {{ formatDate(b.StartTime) }} – {{ formatDate(b.EndTime) }}</p>
                          </div>

                          <div class="bookingdetails2">
                            <p><strong>Institut:</strong> {{ b.FacilityId || "—" }} ({{ b.Facility?.FacilityName || "—" }})</p>
                          </div>

                          <div class="bookingdetails3">
                            <p><strong>Projekt-Genehmigungsnummer:</strong> {{ b.Project?.ProjectCode || "—" }}</p>
                            <p><strong>Projekttitel:</strong> {{ b.Project?.Title || "—" }}</p>
                            <p><strong>Projektleiter:</strong> {{ b.Project?.PiUser?.DisplayName || "—" }}</p>
                          </div>

                          <div class="bookingdetails4">
                            <p><strong>Tier:</strong> {{ b.AnimalId || "—" }} ({{ b.Animal?.AnimalNumber || "—" }})</p>
                          </div>

                          <div class="bookingdetails4">
                            <p><strong>Kommentar:</strong> {{ b.Comment || "—" }}</p>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </template>
        </div>
      </div>

      <div v-if="showModal" class="modal-overlay" @click.self="closeModal">
        <div class="modal-content">
          <button class="modal-close-btn" @click="closeModal" title="Schließen">×</button>
          <h3>Buchungsdetails</h3>

          <div class="bookingdetails1">
            <p><strong>Raum:</strong> {{ selectedBooking.Room?.Name || "—" }} - {{ selectedBooking.Room?.Description }}</p>
            <p><strong>Zeitraum:</strong> {{ formatDate(selectedBooking.StartTime) }} – {{ formatDate(selectedBooking.EndTime) }}</p>
          </div>

          <div class="bookingdetails2">
            <p><strong>Institut:</strong> {{ selectedBooking.FacilityId || "—" }} ({{ selectedBooking.Facility?.FacilityName || "—" }})</p>
          </div>

          <div class="bookingdetails3">
            <p><strong>Projekt-Genehmigungsnummer:</strong> {{ selectedBooking.Project?.ProjectCode || "—" }}</p>
            <p><strong>Projekttitel:</strong> {{ selectedBooking.Project?.Title || "—" }}</p>
            <p><strong>Projektleiter:</strong> {{ selectedBooking.Project?.PiUser?.DisplayName || "—" }}</p>
          </div>

          <div class="bookingdetails4">
            <p><strong>Tier:</strong> {{ selectedBooking.AnimalId || "—" }} ({{ selectedBooking.Animal?.AnimalNumber || "—" }})</p>
          </div>

          <div class="bookingdetails4">
            <p><strong>Kommentar:</strong> {{ selectedBooking.Comment || "—" }}</p>
          </div>
          
          <div class="modal-actions">
            <button class="btn edit" @click="editBooking(selectedBooking)"><img src="/src/assets/edit.png" alt="edit" class="edit-icon" /> Buchung bearbeiten</button>
            <button v-if="!selectedBooking.isCancelled" class="btn cancel" @click="cancelBooking(selectedBooking)"><img src="/src/assets/delete.png" alt="delete" class="delete-icon" /> Buchung stornieren</button>
          </div>
        </div>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, computed, onMounted } from "vue"
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import { useRoomBookingStore } from "../stores/roomBookingStore"
import { useRoomStore } from "../stores/roomStore"
import { useLocationStore } from "../stores/locationStore"
import { useRouter } from "vue-router"
import { jsPDF } from "jspdf"
import autoTable from "jspdf-autotable"
import { ChevronLeft, ChevronRight } from "lucide-vue-next"

const bookingStore = useRoomBookingStore()
const roomStore = useRoomStore()
const locationStore = useLocationStore()
const router = useRouter()

function formatYMD(d) {
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}-${String(d.getDate()).padStart(2, "0")}`
}
function formatDate(dt) {
  return (dt || "").slice(0, 10).split("-").reverse().join(".")
}
function formatTime(dt) {
  return (dt || "").slice(11, 16)
}

const today = new Date()
const todayStr = formatYMD(today)
const currentMonth = ref(today.getMonth())
const currentYear = ref(today.getFullYear())
const selectedLocation = ref("")
const showOnlyBooked = ref(false)
const searchQuery = ref("")
const STANDORT_W = 40
const ROOM_W = 160
const dayWidth = 40
const hourTicks = [0, 6, 12, 18]

const monthStart = computed(() => new Date(currentYear.value, currentMonth.value, 1))
const monthEnd = computed(() => new Date(currentYear.value, currentMonth.value + 1, 0, 23, 59, 59, 999))

const daysInMonth = computed(() => {
  const out = []
  const weekdays = ["So", "Mo", "Di", "Mi", "Do", "Fr", "Sa"]

  const prevEnd = new Date(currentYear.value, currentMonth.value, 0)
  for (let i = 1; i >= 0; i--) {
    const d = new Date(prevEnd)
    d.setDate(prevEnd.getDate() - i)
    out.push({
      day: d.getDate(),
      dateStr: formatYMD(d),
      weekday: weekdays[d.getDay()],
      isOtherMonth: true
    })
  }

  const start = new Date(currentYear.value, currentMonth.value, 1)
  const end = new Date(currentYear.value, currentMonth.value + 1, 0)
  for (let d = new Date(start); d <= end; d.setDate(d.getDate() + 1)) {
    out.push({
      day: d.getDate(),
      dateStr: formatYMD(d),
      weekday: weekdays[d.getDay()],
      isOtherMonth: false
    })
  }

  for (let i = 1; i <= 2; i++) {
    const d = new Date(currentYear.value, currentMonth.value + 1, i)
    out.push({
      day: d.getDate(),
      dateStr: formatYMD(d),
      weekday: weekdays[d.getDay()],
      isOtherMonth: true
    })
  }

  return out
})

const monthYear = computed(() => new Date(currentYear.value, currentMonth.value).toLocaleString("de-DE", { month: "long", year: "numeric" }))

function monthSpanUTC(year, month) {
  const startUTC = new Date(Date.UTC(year, month, 1, 0, 0, 0, 0))
  const endUTC   = new Date(Date.UTC(year, month + 1, 0, 23, 59, 59, 999))
  return { startISO: startUTC.toISOString(), endISO: endUTC.toISOString() }
}

async function loadBookings() {
  const { startISO, endISO } = monthSpanUTC(currentYear.value, currentMonth.value)
  console.log(startISO, endISO)
  await bookingStore.fetchBookingsByRange(startISO, endISO)
}

async function prevMonth() {
  if (currentMonth.value === 0) { currentMonth.value = 11; currentYear.value-- } else currentMonth.value--
  await loadBookings()
}
async function nextMonth() {
  if (currentMonth.value === 11) { currentMonth.value = 0; currentYear.value++ } else currentMonth.value++
  await loadBookings()
}

onMounted(async () => {
  await locationStore.fetchLocations()
  await roomStore.fetchRooms()
  await loadBookings()
})

const groupedLocations = computed(() => {
  return locationStore.locations
    .filter(loc => !selectedLocation.value || loc.LocationId === selectedLocation.value)
    .map(loc => ({
      id: loc.LocationId,
      name: loc.Name || `Standort ${loc.LocationId}`,
      rooms: Array.isArray(roomStore.rooms)
        ? roomStore.rooms
            .filter(r => r.LocationId === loc.LocationId)
            .filter(r => (searchQuery.value ? r.Name.toLowerCase().includes(searchQuery.value.toLowerCase()) : true))
            .filter(r => {
              if (!showOnlyBooked.value) return true
              return bookingStore.bookings.some(b =>
                b.RoomId === r.RoomId &&
                new Date(b.EndTime) >= monthStart.value &&
                new Date(b.StartTime) <= monthEnd.value
              )
            })
        : []
    }))
})


function overlapsMonth(b) {
  const s = new Date(b.StartTime)
  const e = new Date(b.EndTime)
  return s <= monthEnd.value && e >= monthStart.value
}
function getOverlappingBookingsForRoom(id) {
  return bookingStore.bookings.filter(b => b.RoomId === id).filter(overlapsMonth)
}

function getBarStyleClampedToMonth(b) {
  const rawS = new Date(b.StartTime)
  const rawE = new Date(b.EndTime)

  const visualStart = new Date(monthStart.value)
  visualStart.setDate(visualStart.getDate() - 2)

  const visualEnd = new Date(monthEnd.value)
  visualEnd.setDate(visualEnd.getDate() + 2)

  const s = new Date(Math.max(rawS, visualStart))
  const e = new Date(Math.min(rawE, visualEnd))
  if (e < s) return { display: "none" }

  const hoursFromStart = (s - visualStart) / 36e5
  const leftPx = (hoursFromStart / 24) * dayWidth
  const dur = (e - s) / 36e5
  let w = (dur / 24) * dayWidth
  if (w < 3) w = 3

  const color = b.Color || "#004264"

  return {
    position: "absolute",
    left: `${leftPx}px`,
    width: `${w}px`,
    height: "22px",
    backgroundColor: color,
    color: "white",
    fontSize: "10px",
    lineHeight: "22px",
    textAlign: "center",
    borderRadius: "4px",
    overflow: "hidden",
    whiteSpace: "nowrap"
  }
}

function showTooltip(e) {
  const bar = e.currentTarget
  const tooltip = bar.querySelector('[data-tooltip]')
  if (!tooltip) return

  tooltip.classList.remove('top', 'bottom', 'left', 'right')

  tooltip.style.visibility = 'hidden'
  tooltip.style.display = 'block'
  tooltip.style.opacity = '0'

  document.body.appendChild(tooltip)

  const rect = bar.getBoundingClientRect()
  const ttRect = tooltip.getBoundingClientRect()
  const margin = 10

  let top = rect.top - ttRect.height - margin
  let left = rect.left + rect.width / 2 - ttRect.width / 2
  let direction = 'top'

  if (top < margin) {
    top = rect.bottom + margin
    direction = 'bottom'
  }

  const maxLeft = window.innerWidth - ttRect.width - margin
  if (left < margin) left = margin
  if (left > maxLeft) left = maxLeft

  tooltip.style.position = 'fixed'
  tooltip.style.left = `${left}px`
  tooltip.style.top = `${top}px`
  tooltip.style.zIndex = '2147483647'
  tooltip.style.visibility = 'visible'
  tooltip.style.opacity = '1'
  tooltip.classList.add(direction)

  tooltip.dataset.ownerId = bar.dataset.ownerId || (bar.dataset.ownerId = Math.random().toString(36).slice(2))
}

function hideTooltip(e) {
  const bar = e.currentTarget
  const tooltip = document.querySelector(`.booking-tooltip[data-owner-id="${bar.dataset.ownerId}"]`) || bar.querySelector('[data-tooltip]')
  if (!tooltip) return
  tooltip.style.display = 'none'
  tooltip.style.opacity = '0'
  tooltip.style.visibility = 'hidden'
  tooltip.classList.remove('top', 'bottom', 'left', 'right')
  bar.appendChild(tooltip)
  delete tooltip.dataset.ownerId
}

const showModal = ref(false)
const selectedBooking = ref({})

function openBookingModal(b) {
  selectedBooking.value = b
  showModal.value = true
}
function closeModal() {
  showModal.value = false
}
function createBooking() { router.push({ name: "CreateRoomBookingView" }) }

function editBooking(booking) {
  router.push({ name: "EditRoomBookingView", params: { roomBookingId: booking.RoomBookingId } })
}

async function cancelBooking(b) {
  if (b.RoomBookingId == null) return
  const confirmed = confirm("Möchten Sie diese Buchung wirklich stornieren?")
  if (!confirmed) return

  try {
    await bookingStore.deleteBooking(b.RoomBookingId)
    b.isCancelled = true
    showModal.value = false
    alert("✅ Buchung wurde erfolgreich storniert.")
  } catch (err) {
    console.error("❌ Fehler beim Stornieren:", err)
    alert("Fehler beim Stornieren der Buchung.")
  }
}

function exportAll() {
  const doc = new jsPDF("p", "pt", "a4")

  const title = "Raumbelegungen – Übersicht"
  doc.setFont("helvetica", "bold")
  doc.setFontSize(16)
  const pageWidth = doc.internal.pageSize.getWidth()
  const textWidth = doc.getTextWidth(title)
  doc.text(title, (pageWidth - textWidth) / 2, 40)

  const subtitle = "Exportiert am: " + new Date().toLocaleDateString("de-DE")
  doc.setFont("helvetica", "normal")
  doc.setFontSize(10)
  doc.text(subtitle, 40, 60)

  autoTable(doc, {
    head: [["Standort", "Raum", "Gebucht ab", "Gebucht bis"]],
    body: bookingStore.bookings.map(b => [
      b.Location?.Name || `Standort ${b.LocationId}`,
      b.Room?.Name || `Raum ${b.RoomId}`,
      formatDate(b.StartTime) + " " + formatTime(b.StartTime),
      formatDate(b.EndTime) + " " + formatTime(b.EndTime)
    ]),
    startY: 80, 
    styles: { fontSize: 9 },
    headStyles: { fillColor: [0, 66, 100], halign: "center", textColor: 255 },
    columnStyles: { 0: { cellWidth: 100 }, 1: { cellWidth: 100 }, 2: { cellWidth: 100 } }
  })

  const pageCount = doc.internal.getNumberOfPages()
  for (let i = 1; i <= pageCount; i++) {
    doc.setPage(i)
    doc.setFontSize(8)
    doc.text(`Seite ${i} von ${pageCount}`, pageWidth - 80, doc.internal.pageSize.getHeight() - 20)
  }

  doc.save("Raumbelegungen.pdf")
}
</script>

<style scoped>
* {
  box-sizing: border-box;
}

.content {
  background: #fff;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, .1);
  width: 100%;
  margin-top: 20px;
}

.right-actions {
  display: flex;
  gap: 10px;
  align-items: center;
}

.card-section {
  background: #f9fafb;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 12px 16px;
  margin-bottom: 12px;
  box-shadow: 0 2px 4px rgba(0, 0, 0, .05);
}

.filter-card {
  background: #fff;
  border: 1px solid #d8e2eb;
  border-radius: 10px;
  box-shadow: 0 2px 6px rgba(0, 66, 100, .08);
  padding: 16px 20px;
  margin-bottom: 16px;
  color: #004264;
}

.filter-header {
  display: flex;
  align-items: center;
  margin-bottom: 12px;
  border-bottom: 1px solid #e5eff7;
  padding-bottom: 6px;
}

.filter-title {
  font-weight: 700;
  font-size: 15px;
  color: #004264;
  display: flex;
  gap: 6px;
}

.filter-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
  gap: 14px 20px;
}

.filter-item label {
  font-size: 13px;
  font-weight: 600;
  color: #004264;
  display: block;
  margin-bottom: 4px;
}

.filter-item select,
.filter-item input {
  border: 1px solid #ccd9e2;
  border-radius: 6px;
  padding: 6px 8px;
  font-size: 13px;
}

.checkbox-item input {
  accent-color: #004264;
}

.actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.btn {
  border: 1px solid #004264;
  border-radius: 6px;
  padding: 6px 12px;
  font-size: 13px;
  font-weight: 600;
  color: #004264;
  background: #fff;
  cursor: pointer;
  transition: all 0.2s ease;
}

.btn:hover {
  background: #004264;
  color: #fff;
}

.btn.cancel {
  border-color: #d62828;
  color: #d62828;
  margin-left: 8px;
}

.btn.cancel:hover {
  background: #d62828;
  color: #fff;
}

.calendar-header {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 20px;
  color: #004264;
  font-weight: 600;
  font-size: 20px;
  margin-bottom: 10px;
}

.nav-btn {
  color: #004264;
  border: 1px solid #004264;
  border-radius: 50%;
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s ease;
}

.nav-btn:hover {
  background: #004264;
  color: #fff;
}

.timeline-calendar {
  position: relative;
  overflow-x: auto;
  overflow-y: visible;
  border: 1px solid #ddd;
  border-radius: 8px;
  width: 100%;
  background: #fff;
}

.timeline-header {
  display: grid;
  grid-template-columns: var(--standortW) var(--roomW) 1fr;
  border-bottom: 1px solid #ddd;
  background: #f5f8fa;
  color: #004264;
  font-weight: 600;
}

.standort-head {
  border-right: 1px solid #ddd;
}

.corner-cell {
  width: var(--roomW);
  height: 46px;
  position: relative;
  border-right: 1px solid #ddd;
  background: linear-gradient(to top right, transparent 49%, #004264 49%, #004264 51%, transparent 51%);
}

.corner-label {
  position: absolute;
  font-size: 12px;
  font-weight: 700;
  color: #004264;
}

.corner-label.tag {
  top: 4px;
  right: 8px;
}

.corner-label.raum {
  bottom: 4px;
  left: 8px;
}

.days-header {
  position: relative;
  display: grid;
  grid-auto-flow: column;
  grid-auto-columns: var(--dayWidth);
}

.days-header::before {
  content: "";
  position: absolute;
  inset: 0;
  pointer-events: none;
  background: repeating-linear-gradient(to right, rgba(0, 0, 0, .06) 0, rgba(0, 0, 0, .06) 1px, transparent 1px, transparent var(--dayWidth));
}

.day-header {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 46px;
  padding: 4px 0;
}

.day-header.other-month,
.day-cell.other-month {
  opacity: 0.5;
  background: #f7f7f7;
}

.weekday {
  font-size: 11px;
  font-weight: 600;
  color: #004264;
}

.day-number {
  font-size: 13px;
  font-weight: 700;
  color: #004264;
}

.day-header.today {
  background: #e0f3ff;
  border: 1px solid #1e90ff;
  box-shadow: inset 0 0 4px rgba(30, 144, 255, 0.4);
}

.day-header.weekend {
  opacity: 0.6;
  background: #fafafa;
}

.timeline-body {
  position: relative;
  display: flex;
  flex-direction: column;
  overflow: visible !important;
}

.standort-block {
  display: grid;
  grid-template-columns: var(--standortW) 1fr;
  border-bottom: 2px solid #cfdbe5;
  background: #f9fbfd;
  overflow: visible;
}

.standort-label {
  background: #e6eef5;
  border-right: 1px solid #c0cdda;
  display: flex;
  justify-content: center;
  align-items: center;
}

.vertical-text {
  writing-mode: vertical-rl;
  transform: rotate(180deg);
  text-align: center;
  font-weight: 700;
  font-size: 13px;
  color: #004264;
  letter-spacing: 2px;
}

.standort-rooms {
  display: flex;
  flex-direction: column;
  background: #fff;
  overflow: visible;
}

.timeline-row {
  display: grid;
  grid-template-columns: var(--roomW) 1fr;
  border-bottom: 1px solid #eee;
  min-height: 26px;
  overflow: visible;
}

.room-label {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  padding-right: 6px;
  color: #004264;
  font-size: 13px;
  font-weight: 600;
  border-right: 1px solid #ddd;
  background: #fff;
}

.days-row {
  position: relative;
  display: grid;
  grid-auto-flow: column;
  grid-auto-columns: var(--dayWidth);
  overflow: visible !important;
}

.days-row::before {
  content: "";
  position: absolute;
  inset: 0;
  pointer-events: none;
  background: repeating-linear-gradient(to right, rgba(0, 0, 0, .06) 0, rgba(0, 0, 0, .06) 1px, transparent 1px, transparent var(--dayWidth));
}

.day-cell {
  height: 26px;
  position: relative;
}

.hour-grid {
  position: absolute;
  inset: 0;
  pointer-events: none;
}

.hour-line {
  position: absolute;
  top: 0;
  width: 1px;
  height: 100%;
  background: rgba(0, 0, 0, .08);
}

.bars-layer {
  position: absolute;
  inset: 0;
  overflow: visible !important;
}

.booking-bar {
  position: absolute;
  z-index: 10;
  cursor: pointer;
  height: 22px;
  color: white;
  font-size: 10px;
  font-weight: 600;
  line-height: 22px;
  text-align: center;
  border-radius: 4px;
  overflow: visible !important;
  white-space: nowrap;
  text-overflow: ellipsis;
  padding: 0 3px;
  transition: transform 0.1s ease, border 0.1s ease;
}

.booking-bar:hover {
  transform: scale(1.03);
  border: 2px solid #004264;
}

.booking-tooltip {
  background: rgba(0, 66, 100, 0.97);
  color: #fff;
  padding: 10px 12px;
  border-radius: 6px;
  font-size: 11px;
  line-height: 1.5;
  width: max-content;
  max-width: 320px;
  text-align: left;
  box-shadow: 0 4px 14px rgba(0, 0, 0, 0.4);
  z-index: 2147483647 !important;
  pointer-events: none;
  opacity: 0;
  transition: opacity 0.15s ease;
}

.booking-tooltip.top::after,
.booking-tooltip.bottom::after {
  content: "";
  position: absolute;
  left: 50%;
  transform: translateX(-50%);
  border-width: 6px;
  border-style: solid;
}

.booking-tooltip.top::after {
  top: 100%;
  border-color: rgba(0, 66, 100, 0.95) transparent transparent transparent;
}

.booking-tooltip.bottom::after {
  bottom: 100%;
  border-color: transparent transparent rgba(0, 66, 100, 0.95) transparent;
}

.booking-tooltip .bookingdetails1,
.booking-tooltip .bookingdetails2,
.booking-tooltip .bookingdetails3,
.booking-tooltip .bookingdetails4 {
  margin-bottom: 8px;
  padding-bottom: 6px;
  border-bottom: 1px dotted rgba(255, 255, 255, 0.4);
}
.booking-tooltip .bookingdetails4:last-of-type {
  border-bottom: none;
}

.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, .5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 1000;
}
.modal-content {
  background: #fff;
  border-radius: 8px;
  padding: 20px;
  width: 500px;
  box-shadow: 0 4px 10px rgba(0, 0, 0, .25);
  position: relative;
}
.modal-content h3 {
  color: #004264;
  margin-bottom: 10px;
}
.modal-content p {
  margin: 8px 0;
  font-size: 14px;
  color: #333;
}
.modal-content strong {
  color: #004264;
  display: inline-block;
  min-width: 130px;
}
.modal-actions {
  text-align: right;
  margin-top: 10px;
}
.modal-close-btn {
  position: absolute;
  top: 8px;
  right: 10px;
  background: transparent;
  border: none;
  font-size: 22px;
  font-weight: bold;
  color: #666;
  cursor: pointer;
  transition: color 0.2s ease;
}
.modal-close-btn:hover {
  color: #b00020;
}
.cancelled {
  color: #d62828;
  font-weight: 700;
}
.active {
  color: #2e8b57;
  font-weight: 700;
}

.bookingdetails1,
.bookingdetails2,
.bookingdetails3,
.bookingdetails4 {
  margin-bottom: 14px;
  padding-bottom: 10px;
  border-bottom: 1px dotted #ccc;
}
.bookingdetails4:last-of-type {
  border-bottom: none;
  margin-bottom: 0;
}

.add-icon, .edit-icon, .delete-icon, .details-icon, .export-icon {
  width: 22px;
  height: 22px;
  vertical-align: middle;
}

.add-icon, .export-icon {
  margin-right: 10px;
}
</style>
