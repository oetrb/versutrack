<template>
  <AppLayout>
    <PageHeaderCard
      title="Tierübersicht"
      subtitle="Hier können Sie alle Tiere einsehen und verwalten."
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Tierübersicht' }
      ]"
    />

    <div class="content card mx-auto">
      <div class="actions mb-3">
        <button class="addanimal btn" @click="createAnimal"><img src="/src/assets/add.png" alt="add" class="add-icon" /> neues Tier hinzufügen</button>
        <div class="dropdown">
          <button class="btn exportdata"><img src="/src/assets/arrow.png" alt="export" class="export-icon" /> Tabelle exportieren</button>
          <div class="dropdown-content">
            <a @click="exportPDF">Als PDF</a>
            <a @click="exportExcel">Als Excel</a>
          </div>
        </div>
      </div>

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
          <label for="filterStatus">Status</label>
          <select id="filterStatus" v-model="filterStatus">
            <option value="">Alle</option>
            <option value=0>Lebend</option>
            <option value=1>Tot</option>
            <option value="2">Zucht</option>
            <option value="3">Haltung</option>
            <option value="4">Versuch</option>
            <option value="5">Sentinel</option>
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
              {{ c.CageNumber || `Käfig #${c.CageId}` }} - {{ c.Type || "—" }} (Raum: {{ c.Room?.RoomNumber || "—" }})
            </option>
          </select>
        </div>

        <div class="filter-group">
          <label for="filterSpecies">Spezies</label>
          <select id="filterSpecies" v-model="filterSpecies">
            <option value="">Alle Spezies</option>
            <option
              v-for="sp in availableSpecies"
              :key="sp"
              :value="sp"
            >
              {{ sp }}
            </option>
          </select>
        </div>

        <div class="filter-group">
          <label>&nbsp;</label>
          <button class="reset-btn" @click="resetFilters">Filter zurücksetzen</button>
        </div>
      </div>

      <div class="card">
        <div class="table-scroll">
          <vue-good-table
            :columns="columns"
            :rows="filteredAnimals"
            :search-options="{ 
              enabled: true,
              placeholder: 'Tier suchen...',
            }"
            :pagination-options="{
                enabled: true,
                perPage: 15,
                nextLabel: 'Weiter',
                prevLabel: 'Zurück',
                rowsPerPageLabel: 'Zeilen pro Seite'
            }"
            :row-style-class="rowClass"
          >
            <template #table-row="props">
              <div
                :class="isDead(props.row) ? 'dead-row' : 'alive-row'"
                class="vgt-row"
              >

                <span v-if="props.column.field === 'actions'">
                  <button class="details-btn" @click.stop="openEntryDetails(props.row)"><img src="/src/assets/details.png" alt="details" class="details-icon" /></button>
                  <button class="edit-btn" @click.stop="editEntry(props.row)"><img src="/src/assets/edit.png" alt="edit" class="edit-icon" /></button>
                  <button class="delete-btn" @click.stop="deleteEntry(props.row)"><img src="/src/assets/delete.png" alt="delete" class="delete-icon" /></button>
                </span>

                <span v-else-if="props.column.field === 'Line'">
                  {{ props.row.Line?.Name || '—' }}
                </span>

                <span v-else-if="props.column.field === 'Sex'">
                  {{ formatSex(props.row[props.column.field]) }}
                </span>

                <span v-else-if="props.column.field === 'CageId'">
                  {{ props.row.CageId ?? '—' }}
                  <span v-if="props.row.Cage">
                    (Raum: {{ props.row.Cage?.Room?.Name || '—' }})
                  </span>
                </span>

                <span v-else-if="props.column.field === 'RoomId'">
                  {{ props.row.Cage?.Room?.RoomId ?? '—' }}
                  <span v-if="props.row.Cage?.Room">
                    (Raum: {{ props.row.Cage?.Room?.Name || '—' }} - {{ props.row.Cage?.Room?.Description || '—' }})
                  </span>
                </span>

                <span v-else-if="props.column.field === 'Species'">
                  {{ props.row.Species?.Name || '—' }}
                </span>

                <span v-else-if="props.column.field === 'FatherId'">
                  <span v-if="props.row.Father">
                    ID: {{ props.row.Father.AnimalId }} | Nr: {{ props.row.Father.AnimalNumber }}
                  </span>
                  <span v-else>-</span>
                </span>

                <span v-else-if="props.column.field === 'MotherId'">
                  <span v-if="props.row.Mother">
                    ID: {{ props.row.Mother.AnimalId }} | Nr: {{ props.row.Mother.AnimalNumber }}
                  </span>
                  <span v-else>-</span>
                </span>

                <span v-else-if="props.column.field === 'Status'">
                  {{ formatAnimalStatus(props.row[props.column.field]) }}
                </span>

                <span v-else-if="props.column.field === 'HealthStatus'">
                  {{ formatAnimalHealthStatus(props.row[props.column.field]) }}
                </span>

                <span v-else-if="props.column.field === 'BirthDate' || props.column.field === 'DeathDate' || props.column.field === 'EntryDate' || props.column.field === 'ExitDate' || props.column.field === 'EarBiopsies'">
                  {{ formatDateTime(props.row[props.column.field]) }}
                </span>

                <span v-else>
                  {{ props.row[props.column.field] }}
                </span>
              </div>
            </template>
          </vue-good-table>
        </div>
      </div>
    </div>

    <div v-if="showDetail" class="modal-overlay" :style="overlayStyle">
      <div class="modal-card">
        <AnimalDetailView :animal="selectedAnimal" @close="showDetail = false" />
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted, computed } from "vue"
import { useRouter } from "vue-router"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"
import dayjs from "dayjs"
import { jsPDF } from "jspdf"
import autoTable from "jspdf-autotable"
import ExcelJS from "exceljs"

import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import AnimalDetailView from "./AnimalDetailView.vue"
import { useAnimalStore } from "../stores/animalStore"
import { formatSex, formatAnimalHealthStatus, formatAnimalStatus, formatDateTime } from "../services/helpers"

const animalStore = useAnimalStore()
const router = useRouter()

const columns = ref([])
const showDetail = ref(false)
const selectedAnimal = ref(null)
const overlayStyle = ref({})

const filterSpecies = ref("")
const filterCage = ref("")
const filterSex = ref("")
const filterLine = ref("")       
const filterBirthDate = ref("")
const filterStatus = ref("")

const availableSpecies = ref([])
const availableCages = ref([])
const availableLines = ref([])
const availableBirthDates = ref([])

const wanted = [
  { label: "Spezie", field: "Species" },
  { label: "Linie/Stamm", field: "Line" },
  { label: "Tiernummer", field: "AnimalNumber" , tdClass: "sticky-id", thClass: "sticky-id" },
  { label: "Geschlecht", field: "Sex" },
  { label: "Status", field: "Status" },
  { label: "Geburtstag", field: "BirthDate" },
  { label: "Genotyp", field: "Genotype" },
  { label: "Generation", field: "Generation" },
  { label: "Mutter-ID & Nummer", field: "MotherId" },
  { label: "Vater-ID & Nummer", field: "FatherId" },
  { label: "Herkunft", field: "Origin" },
  { label: "ID", field: "AnimalId" },
  { label: "Eingangsdatum", field: "EntryDate" },
  { label: "Raum-ID", field: "RoomId" },
  { label: "Käfig-ID", field: "CageId" },
  { label: "Zustand", field: "HealthStatus" },
  { label: "Ohrbiopsien", field: "EarBiopsies" },
  { label: "Ausgangsdatum", field: "ExitDate" },
  { label: "Kommentar", field: "Comment" },
  { label: "Genehmigungsnummer", field: "ApprovalId" },
  { label: "Aktionen", field: "actions" },
]

const filteredAnimals = computed(() => {
  let animals = animalStore.animals || []

  if (filterSpecies.value)
    animals = animals.filter(a => a.Species?.Name === filterSpecies.value)

  if (filterCage.value)
    animals = animals.filter(a => String(a.CageId) === String(filterCage.value))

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
      a => dayjs(a.BirthDate).format("DD.MM.YYYY") === filterBirthDate.value
    )
  }

  if (filterStatus.value !== "" && filterStatus.value !== null)
    animals = animals.filter(a => String(a.Status) === String(filterStatus.value))

  return animals
})


function isDead(row) {
  return !!row.DeathDate || Number(row.Status) === 1;
}

function rowClass(row) {
  return (!!row.DeathDate || Number(row.Status) === 1) ? "row-dead" : "row-alive"
}


function resetFilters() {
  filterSpecies.value = ""
  filterCage.value = ""
  filterSex.value = ""
  filterLine.value = ""
  filterBirthDate.value = ""
  filterStatus.value = ""
}

async function loadData() {
  await animalStore.fetchAnimals()

  availableSpecies.value = [
    ...new Set(
      animalStore.animals
        .map(a => a.Species?.Name)
        .filter(Boolean)
    )
  ]

  availableCages.value = [
    ...new Map(
      animalStore.animals
        .filter(a => a.Cage)
        .map(a => [a.Cage.CageId, a.Cage])
    ).values()
  ]

  availableLines.value = [
    ...new Set(animalStore.animals.map(a => a.Line?.Name).filter(Boolean))
  ]

  availableBirthDates.value = [
    ...new Set(
      animalStore.animals
        .filter(a => a.BirthDate)
        .map(a => dayjs(a.BirthDate).format("DD.MM.YYYY"))
    )
  ]

  columns.value = wanted.map(k => ({
    label: k.label,
    field: k.field,
    tdClass: k.tdClass,
    thClass: k.thClass,
  }))

  console.log("Tiere geladen:", animalStore.animals)
}


function createAnimal() {
  router.push("/createanimal")
}
function openEntryDetails(row) {
  selectedAnimal.value = row
  showDetail.value = true
}
function editEntry(row) {
  router.push(`/editanimal/${row.AnimalId}`)
}
async function deleteEntry(row) {
  try {
    if(!confirm(`Soll das Tier mit der ID: "${row.AnimalId}" und mit der Nummer: "${row.AnimalNumber}" löschen?`))
    return;

    await animalStore.deleteAnimal(row.AnimalId)
    await loadData()
  } catch (err) {
    console.error("❌ Fehler beim Löschen:", err)
  }
}

function exportPDF() {
  if (!filteredAnimals.value.length) return
  const doc = new jsPDF("l", "pt", "a3")
  const cols = Object.keys(filteredAnimals.value[0] || {})
  const data = filteredAnimals.value.map(r => cols.map(c => r[c]))
  autoTable(doc, {
    head: [cols],
    body: data,
    styles: { fontSize: 6 },
    theme: "grid"
  })
  doc.save("animals.pdf")
}

async function exportExcel() {
  if (!filteredAnimals.value.length) return
  const workbook = new ExcelJS.Workbook()
  const sheet = workbook.addWorksheet("Animals")
  const cols = Object.keys(filteredAnimals.value[0] || {})
  sheet.columns = cols.map(k => ({ header: k, key: k }))
  filteredAnimals.value.forEach(a => {
    const row = {}
    cols.forEach(k => { row[k] = a[k] })
    sheet.addRow(row)
  })
  const buffer = await workbook.xlsx.writeBuffer()
  const blob = new Blob([buffer], {
    type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
  })
  const link = document.createElement("a")
  link.href = URL.createObjectURL(blob)
  link.download = "animals.xlsx"
  link.click()
}

function adjustOverlay() {
  const topbar = document.querySelector(".custom-navbar")
  const topbarHeight = topbar ? topbar.offsetHeight : 0
  overlayStyle.value = {
    top: `${topbarHeight}px`,
    height: `calc(100% - ${topbarHeight}px)`
  }
}

onMounted(() => {
  loadData()
  adjustOverlay()
  window.addEventListener("resize", adjustOverlay)
})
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

.content, .card {
  overflow: visible !important;
}

.actions,
.animal-filters {
  display: flex;
  gap: 20px;
  flex-wrap: wrap;
  margin-bottom: 15px;
  margin-left: auto;
}

.addanimal, 
.exportdata { 
  background-color: white; 
  color: #004264; 
  border: 2px solid #004264; 
  padding: 10px 20px; 
  border-radius: 4px; 
  cursor: pointer; 
  font-size: 16px; 
  width: auto; 
} 

.edit-btn, 
.details-btn, 
.delete-btn { 
  background-color: white; 
  color: #004264; 
  border: 2px solid #004264; 
  padding: 6px 14px; 
  border-radius: 4px; 
  cursor: pointer; 
  font-size: 14px; 
  margin: 5px; 
} 
  
.dropdown { 
  position: relative; 
  display: inline-block; 
} 

.dropdown-content { 
  display: none; 
  position: absolute; 
  background-color: #fff; 
  min-width: 160px; 
  box-shadow: 0px 8px 16px rgba(0,0,0,0.2); 
  z-index: 1; 
} 

.dropdown-content a { 
  color: black; 
  padding: 10px 14px; 
  text-decoration: none; 
  display: block; 
  cursor: pointer; 
} 

.dropdown-content a:hover { 
  background-color: #f1f1f1; 
} 

.dropdown:hover .dropdown-content { 
  display: block; 
} 

.modal-overlay { 
  position: fixed; 
  left: 0; 
  top: 0; 
  width: 100%; 
  height: 100%; 
  background: rgba(0,0,0,0.5); 
  display: flex; 
  justify-content: center; 
  align-items: center; 
  z-index: 1000; 
  padding: 20px; 
} 

.modal-card { 
  background: white; 
  padding: 0; 
  border-radius: 8px; 
  width: 900px; 
  height: 600px; 
  max-width: 95%; 
  max-height: 85vh; 
  display: flex; 
  flex-direction: column; 
  overflow: hidden; 
  box-shadow: 0 6px 12px rgba(0,0,0,0.2); 
  position: relative; 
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

.animal-filters {
  display: flex;
  gap: 20px;
  margin: 10px 0 20px 0;
  flex-wrap: wrap;
  align-items: flex-start;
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

:deep(.vgt-table .vgt-body tr.row-dead > td) {
  background-color: #ffe3e3 !important;
}

:deep(.vgt-table .vgt-body tr.row-alive > td) {
  background-color: #e7ffe7 !important;
}

:deep(.vgt-table tbody tr.row-dead td) { background-color:#ffe3e3 !important; }
:deep(.vgt-table tbody tr.row-alive td){ background-color:#e7ffe7 !important; }

.table-scroll { overflow-x: auto; position: relative; }

:deep(.vgt-wrap__table) { overflow: visible !important; }

:deep(.vgt-table thead th.sticky-id) {
  position: sticky !important;
  left: 0 !important;
  z-index: 12 !important;
  background: #f5f6f8 !important;
  border-right: 1px solid #e1e1e1;
}

:deep(.vgt-table tbody td.sticky-id) {
  position: sticky !important;
  left: 0 !important;
  z-index: 11 !important;
  background: inherit !important;
  border-right: 1px solid #e1e1e1;
}

:deep(.vgt-table tbody tr.row-dead td.sticky-id) { background:#ffe3e3 !important; }
:deep(.vgt-table tbody tr.row-alive td.sticky-id){ background:#e7ffe7 !important; }

.add-icon, .edit-icon, .delete-icon, .details-icon, .export-icon {
  width: 22px;
  height: 22px;
  vertical-align: middle;
}

.add-icon, .export-icon {
  margin-right: 10px;
}
</style>
