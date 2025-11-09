<template>
  <AppLayout>
    <PageHeaderCard
      title="Projektübersicht"
      subtitle="Hier können Sie alle Projekte einsehen und verwalten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Projektübersicht' }
      ]"
    />

    <div class="filter-card card mx-auto">
      <div class="filter-row">
        <div class="filter-header">
          <h4>Filter</h4>
          <p>Wählen Sie Standort und Institut aus</p>
        </div>

        <div class="filter-body">
          <div class="filter-group">
            <label for="location">Standort</label>
            <select v-model="selectedLocationId" id="location" @change="saveSelection('location')">
              <option disabled value="">Standort auswählen...</option>
              <option v-for="loc in locations" :key="loc.LocationId" :value="loc.LocationId">
                {{ loc.Name }}
              </option>
            </select>
          </div>

          <div class="filter-group">
            <label for="facility">Institut</label>
            <select v-model="selectedFacilityId" id="facility" @change="saveSelection('facility')">
              <option disabled value="">Institut auswählen...</option>
              <option value="allFacilities">Alle Institute</option>
              <option v-for="fac in facilities" :key="fac.FacilityId" :value="fac.FacilityId">
                {{ fac.FacilityName }}
              </option>
            </select>
          </div>
        </div>
      </div>
    </div>

    <div v-if="reloading" class="reload-overlay">
      <div class="spinner"></div>
      <p>Institut geändert, Projekte werden geladen...</p>
    </div>

    <div class="content card mx-auto">
      
      <div class="actions mb-3">
        <button class="addproject btn" @click="createProject"><img src="/src/assets/add.png" alt="add" class="add-icon" /> neues Projekt hinzufügen</button>
      </div>

      <div v-if="facilityId === undefined || facilityId === ''" class="info-text">
        ⚠️ Kein Einrichtung ausgewählt.
      </div>
      <div v-else-if="tableRows.length === 0" class="info-text">
        ❌ Keine Projekte für diese Einrichtung gefunden.
      </div>

      <vue-good-table
        v-else
        :columns="columns"
        :rows="tableRows"
        :search-options="{ 
          enabled: true,
          placeholder: 'Projekt suchen...',
        }"
        :pagination-options="{
            enabled: true,
            perPage: 15,
            nextLabel: 'Weiter',
            prevLabel: 'Zurück',
            rowsPerPageLabel: 'Zeilen pro Seite'
        }"
      >
        <template #table-row="props">
          <span v-if="props.column.field === 'actions'">
            <button class="details-btn" @click.stop="openDetails(props.row)"><img src="/src/assets/details.png" alt="details" class="details-icon" /></button>
            <button class="edit-btn" @click.stop="editProject(props.row)"><img src="/src/assets/edit.png" alt="edit" class="edit-icon" /></button>
            <button class="delete-btn" @click.stop="deleteProject(props.row)"><img src="/src/assets/delete.png" alt="delete" class="delete-icon" /></button>
          </span>
          <span v-else>{{ props.formattedRow[props.column.field] }}</span>
        </template>
      </vue-good-table>

      <div v-if="selectedProject" class="modal-backdrop">
        <div class="modal-card">
          <div class="modal-header">
            <h3>{{ selectedProject.Title }}</h3>
            <button class="close-btn" @click="closeModal">✖</button>
          </div>

          <div class="tabs">
            <button
              v-for="tab in tabs"
              :key="tab"
              :class="['tab-btn', { active: activeTab === tab }]"
              @click="activeTab = tab"
            >
              {{ tab }}
            </button>
          </div>

          <div class="tab-content">
            <div v-if="activeTab === 'Projekt Details'">
              <table class="detail-table">
                <tbody>
                  <tr><td><b>Genehmigungsnummer:</b></td><td>{{ selectedProject.Approval?.ApprovalNumber }}</td></tr>
                  <tr><td><b>Projekt-Code:</b></td><td>{{ selectedProject.ProjectCode }}</td></tr>
                  <tr><td><b>Projekttitel:</b></td><td>{{ selectedProject.Title }}</td></tr>
                  <tr><td><b>Projektleiter:</b></td><td>{{ selectedProject.PiUser?.DisplayName ?? "–" }}</td></tr>
                  <tr><td><b>Detailbeschreibung:</b></td><td>{{ selectedProject.Description ?? "–" }}</td></tr>
                  <tr>
                    <td><b>Tierart:</b></td>
                    <td>
                      {{
                        [...new Set(
                          selectedProject.ProjectAnimals?.map(pa => pa.Animal?.Species?.Name).filter(Boolean)
                        )].join(", ") || "–"
                      }}
                    </td>
                  </tr>
                  <tr><td><b>geplante Anzahl Tiere:</b></td><td>{{ selectedProject.AnimalsPlanned ?? 0 }}</td></tr>
                  <tr><td><b>verwendete Anzahl Tiere:</b></td><td>{{ selectedProject.ProjectAnimals.length ?? 0 }}</td></tr>
                  <tr><td><b>Maßnahmen im Versuch:</b></td><td>{{ selectedProject.ProceduresUsed ?? 0 }}</td></tr>
                  <tr><td><b>Startdatum:</b></td><td>{{ formatDateTime(selectedProject.StartDate) }}</td></tr>
                  <tr><td><b>Enddatum:</b></td><td>{{ formatDateTime(selectedProject.EndDate) }}</td></tr>
                  <tr><td><b>Erstellt am:</b></td><td>{{ formatDateTime(selectedProject.CreatedAt) }}</td></tr>
                  <tr><td><b>Erstellt von:</b></td><td>{{ selectedProject.CreatedBy ?? "–" }}</td></tr>
                </tbody>
              </table>
            </div>

            <div v-if="activeTab === 'Dokumente'">
              <UploadCard
                :upload-url="(file) => documentStore.uploadDocument(file, 1, null, selectedProject.ProjectId)"
                accept=".pdf,.jpg,.jpeg,.png"
                :max-size-m-b="20"
                @uploaded="loadDocuments(selectedProject.ProjectId)"
              />

              <vue-good-table
                v-if="projectDocs.length"
                :columns="docColumns"
                :rows="projectDocs"
                :search-options="{ enabled: true }"
                style-class="vgt-table striped bordered"
              >
                <template #table-row="props">
                  
                  <span v-if="props.column.field === 'actions'">
                    <button class="details-btn" @click="downloadDoc(props.row)">⬇️</button>
                    <button class="delete-btn" @click="deleteDoc(props.row)">🗑️</button>
                    <button class="print-btn" @click="printDoc(props.row)">🖨️</button>
                  </span>

                  <span v-else-if="props.column.field === 'Title'">
                    <strong>{{ props.row.Title }}</strong>
                  </span>

                  <span v-else>
                    <template v-if="/date|at/i.test(props.column.field)">
                      {{ formatDateTime(props.row[props.column.field]) }}
                    </template>
                    <template v-else>
                      {{ props.row[props.column.field] }}
                    </template>
                  </span>
                </template>
              </vue-good-table>

              <p v-else class="info-text">Keine Dokumente vorhanden.</p>
            </div>

            <div v-if="activeTab === 'Aufgaben'" class="tasks mt-4">
              <ul v-if="projectTasks.length" class="task-list">
                <li
                  v-for="task in projectTasks"
                  :key="task.WorkTaskId"
                  class="task-item"
                  :class="{ done: task.IsCompleted }"
                >
                  <div class="taskdetails">
                    <div class="taskheader">
                      <input type="checkbox" :checked="task.IsCompleted" @change="updateStatus(task)" />
                      <span class="tasktitle">{{ task.Title }}</span>
                      <span
                        class="taskpriority"
                        :class="'priority-' + task.Priority"
                      >
                        [Priorität: {{ formatPriority(task.Priority) }}]
                      </span>
                    </div>

                    <span v-if="task.Description" class="taskdescription">
                      Detailbeschreibung: {{ task.Description }}
                    </span>

                    <div class="taskinfo">
                      <span><strong>Datum:</strong> {{ formatDateTime(task.Date) }}</span>
                      <span class="status-cell">
                        <strong>Status:</strong>
                        <template v-if="task.IsCompleted">
                          <CheckCircle color="green" size="16" /> <span style="color:green;">Erledigt</span>
                        </template>
                        <template v-else>
                          <XCircle color="red" size="16" /> <span style="color:red;">Offen</span>
                        </template>
                      </span>
                      <span><strong>Erledigt am:</strong> {{ formatDateTime(task.DateCompleted) }}</span>
                    </div>

                    <div class="taskmeta">
                      <span><strong>Tier-ID:</strong> {{ task.AnimalId ?? '-' }}</span>
                      <span><strong>Tierspezies:</strong> {{ task.Animal?.Species?.Name ?? '-' }}</span>
                      <span><strong>Raum:</strong> {{ task.Room?.Name ?? '-' }}</span>
                      <span><strong>Institut:</strong> {{ task.Facility?.FacilityName ?? '-' }}</span>
                    </div>

                    <div class="taskmeta">
                      <span><strong>Erstellt am:</strong> {{ formatDateTime(task.CreatedAt) }}</span>
                      <span><strong>Erstellt von:</strong> {{ task.CreatedBy ?? '-' }}</span>
                    </div>

                    <div class="taskmeta" v-if="task.ModifiedAt || task.ModifiedBy">
                      <span v-if="task.ModifiedAt"><strong>Geändert am:</strong> {{ formatDateTime(task.ModifiedAt) }}</span>
                      <span v-if="task.ModifiedBy"><strong>Geändert von:</strong> {{ task.ModifiedBy }}</span>
                    </div>

                    <div class="taskactions">
                      <button
                        class="deletetask btn"
                        @click="deleteTask(task.WorkTaskId, task.Title)"
                        :disabled="task.IsCompleted"
                      >
                        Auftrag löschen
                      </button>
                      <button
                        class="edittask btn"
                        @click="editTask(task.WorkTaskId)"
                        :disabled="task.IsCompleted"
                      >
                        Auftrag bearbeiten
                      </button>
                    </div>
                  </div>
                </li>
              </ul>

              <p v-else class="info-text">Keine Aufträge für dieses Projekt gefunden.</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, computed, onMounted } from "vue"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"
import axios from "axios"
import { CheckCircle, XCircle } from "lucide-vue-next"

import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import UploadCard from "./UploadCard.vue"

import { formatDateTime, formatPriority } from "../services/helpers.js"
import { useRouter } from "vue-router"
import { useProjectStore } from "../stores/projectStore"
import { useDocumentStore } from "../stores/documentStore"
import { useTaskStore } from "../stores/taskStore"

const router = useRouter()
const projectStore = useProjectStore()
const documentStore = useDocumentStore()
const taskStore = useTaskStore()

const reloading = ref(false)
const selectedProject = ref(null)
const selectedLocationId = ref("")
const selectedFacilityId = ref("")
const locations = ref([])
const facilities = ref([])
const tabs = ["Projekt Details", "Dokumente", "Aufgaben"]
const activeTab = ref("Projekt Details")

const projectDocs = ref([])
const projectTasks = ref([])

const columns = [
  { label: "Genehmigungsnummer", field: "Approval" },
  { label: "Projekt-Code", field: "ProjectCode" },
  { label: "Projekttitel", field: "Title" },
  { label: "Projektleiter", field: "PiUserName" },
  { label: "Tierart", field: "SpeciesNames" },
  { label: "geplante Anzahl Tiere", field: "AnimalsPlanned" },
  { label: "verwendete Anzahl Tiere", field: "ProjectAnimalsUsed" },
  { label: "Aktionen", field: "actions", thClass: "col-actions", tdClass: "col-actions"  }
]
const docColumns = [
  { label: "ID", field: "DocumentId" },
  { label: "Titel", field: "Title" },
  { label: "Hochgeladen am", field: "UploadedAt" },
  { label: "Hochgeladen von", field: "UploadedBy" },
  { label: "Aktionen", field: "actions" }
]

const facilityId = computed(() => {
  if (selectedFacilityId.value) return Number(selectedFacilityId.value)
  const stored = localStorage.getItem("facility")
  if (stored) return JSON.parse(stored).id
  return null
})

const filteredProjects = computed(() => {
  const facId = facilityId.value

  const list = Array.isArray(projectStore.projects)
    ? projectStore.projects
    : projectStore.projects ? [projectStore.projects] : []

  if (!facId || facId <= 0) return list

  return list.filter(p => Number(p.FacilityId) === Number(facId))
})

const tableRows = computed(() =>
  filteredProjects.value.map(p => ({
    Approval: p.Approval?.ApprovalNumber ?? "-",
    ProjectCode: p.ProjectCode ?? "-",
    Title: p.Title ?? "-",
    PiUserName: p.PiUser?.DisplayName ?? "–",
    SpeciesNames:
      [...new Set(
        (p.ProjectAnimals || [])
          .map(pa => pa.Animal?.Species?.Name)
          .filter(Boolean)
      )].join(", ") || "–",
    AnimalsPlanned: p.AnimalsPlanned ?? 0,
    ProjectAnimalsUsed: p.ProjectAnimals.length,
    FacilityId: p.FacilityId,
    fullProject: p
  }))
)

async function saveSelection(type) {
  if (type === "facility") {
    if (selectedFacilityId.value === "allFacilities") {
      localStorage.removeItem("facility")
      reloading.value = true
      await loadData()
      setTimeout(() => (reloading.value = false), 600)
      return
    }

    const sel = facilities.value.find(f => f.FacilityId === Number(selectedFacilityId.value))
    if (sel) {
      localStorage.setItem("facility", JSON.stringify({ id: sel.FacilityId, name: sel.FacilityName }))
      reloading.value = true
      await loadData()
      setTimeout(() => (reloading.value = false), 600)
    }
  }
}

function openDetails(row) {
  selectedProject.value = row.fullProject
  activeTab.value = "Projekt Details"
  loadDocuments(row.fullProject.ProjectId)
  loadTasks(row.fullProject.ProjectId)
}

function editProject(row) {
  console.log(row)
  router.push(`/editproject/${row.fullProject.ProjectId}`)
}

function closeModal() {
  selectedProject.value = null
}

async function loadDocuments(pid) {
  projectDocs.value = await documentStore.fetchDocumentsOfProject(pid)
}

function downloadDoc(doc) {
  documentStore.downloadDocument(doc.DocumentId)
}

async function deleteDoc(doc) {
  await documentStore.deleteDocument(doc.DocumentId, doc.Title)
  await loadDocuments(selectedProject.value.ProjectId)
}

async function printDoc(doc) {
  const res = await axios.get(`/Documents/${doc.DocumentId}`, { responseType: "blob" })
  const blob = new Blob([res.data], { type: res.headers["content-type"] })
  const url = URL.createObjectURL(blob)
  const win = window.open(url, "_blank")
  win?.addEventListener("load", () => win.print())
} 

async function loadTasks() {
  await taskStore.fetchTasks()

  const project = selectedProject.value
  if (!project) {
    projectTasks.value = []
    return
  }

  const projectAnimalIds = (project.ProjectAnimals || [])
    .map(pa => pa.AnimalId)
    .filter(id => id)

  projectTasks.value = taskStore.tasks.filter(t =>
    projectAnimalIds.includes(t.AnimalId) ||
    t.ProjectId === project.ProjectId
  )

  console.log(projectTasks.value)
}


async function updateStatus(task) {
  await taskStore.updateStatusTask(task.workTaskId)
  await loadTasks(selectedProject.value.ProjectId)
}

function createProject() {
  router.push("/createproject")
}

async function deleteProject(project) {
  if (!confirm(`Soll Projekt "${project.Title}" wirklich gelöscht werden?`)) return
  await projectStore.deleteProject(project.fullProject.ProjectId)
  await loadData()
}

async function loadData() {
  const facId = facilityId.value
  if (facId) await projectStore.fetchProjects(facId)
  else await projectStore.fetchProjects()
}

async function deleteTask(id, title) {
  if (!confirm(`"${title}" löschen?`)) return
  await taskStore.deleteTask(id)
  await loadTasks(selectedProject.value.ProjectId)
}

function editTask(id) {
  router.push({ name: "EditTaskView", params: { id } })
}

async function fetchFilters() {
  const [locRes, facRes] = await Promise.all([
    axios.get("/Locations"),
    axios.get("/Facilities")
  ])
  locations.value = locRes.data
  facilities.value = facRes.data

  const storedFac = localStorage.getItem("facility")
  if (storedFac) selectedFacilityId.value = JSON.parse(storedFac).id
}

onMounted(async () => {
  await fetchFilters()
  await loadData()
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

.actions {
  display: flex;
  justify-content: flex-end;
}

.addproject {
  background-color: white;
  color: #004264;
  border: #004264 solid 2px;
  padding: 10px 16px;
  border-radius: 6px;
  cursor: pointer;
  font-size: 14px;
}

.modal-backdrop {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.4);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 100;
}

.modal-card {
  background: white;
  border-radius: 10px;
  width: 900px;
  max-width: 95%;
  height: 85vh;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  box-shadow: 0 8px 20px rgba(0,0,0,0.2);
}

.modal-header {
  background: #f5f7fb;
  border-bottom: 2px solid #004264;
  padding: 15px 20px;
  flex-shrink: 0;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-header h3 {
  margin: 0;
  color: #004264;
  font-size: 20px;
  font-weight: 600;
}

.close-btn {
  background: none;
  border: none;
  font-size: 22px;
  cursor: pointer;
  color: #444;
  transition: color 0.2s ease;
  margin-left: auto;
}
.close-btn:hover {
  color: #b30000;
}

.tabs {
  display: flex;
  gap: 12px;
  margin: 15px;
}
.tab-btn {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 8px 18px;
  border-radius: 20px;
  cursor: pointer;
  font-size: 14px;
  transition: all 0.2s ease;
}
.tab-btn:hover { background-color: #e6eef5; }
.tab-btn.active {
  background-color: #004264;
  color: white;
}

.tab-content {
  flex: 1;
  overflow-y: auto;
  padding: 20px;
  background: white;
}
.tab-content::-webkit-scrollbar {
  width: 8px;
}
.tab-content::-webkit-scrollbar-thumb {
  background: #ccc;
  border-radius: 4px;
}
.tab-content::-webkit-scrollbar-thumb:hover {
  background: #999;
}

.info-text {
  color: #666;
  font-size: 14px;
  margin-bottom: 10px;
  text-align: center;
}

.animal-details summary {
  cursor: pointer;
  color: #004264;
  font-weight: 600;
  margin-top: 8px;
  margin-bottom: 6px;
}

.nested-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 8px;
  background: #fafafa;
  font-size: 13px;
}
.nested-table th {
  background: #e6eef5;
  color: #004264;
  padding: 6px;
  text-align: left;
  border-bottom: 1px solid #ddd;
}
.nested-table td {
  padding: 6px;
  border-bottom: 1px solid #eee;
}

.upload-card {
  border: 2px dashed #004264;
  border-radius: 10px;
  padding: 20px;
  margin-bottom: 20px;
  background: #f9f9f9;
  text-align: center;
  transition: all 0.2s ease;
}
.upload-card.dragging {
  background: #e6eef5;
  border-color: #0077cc;
}

.upload-btn {
  background-color: white;
  border: 2px solid #004264;
  color: #004264;
  padding: 6px 14px;
  border-radius: 6px;
  cursor: pointer;
  font-size: 14px;
  transition: all 0.2s ease;
}
.upload-btn:hover { background-color: #e6eef5; }
.upload-btn.primary {
  background-color: #004264;
  color: white;
}
.upload-btn.primary:hover { background-color: #003452; }

.detail-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 10px;
}
.detail-table td {
  padding: 10px;
  border-bottom: 1px solid #eee;
}
.detail-table td:first-child {
  font-weight: bold;
  width: 180px;
  color: #004264;
}

.details-btn, .delete-btn, .edit-btn, .print-btn {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 6px 14px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  margin: 5px;
}

.task-list {
  list-style: none;
  padding: 0;
  margin-top: 15px;
}
.task-item {
  margin-bottom: 12px;
}
.taskdetails {
  display: flex;
  flex-direction: column;
  gap: 8px;
  background: #f9f9f9;
  border-radius: 8px;
  padding: 12px 14px;
  font-size: 14px;
  border: 1px solid #e0e0e0;
}
.taskheader {
  display: flex;
  align-items: center;
  gap: 8px;
}
.tasktitle {
  color: #004264;
  font-weight: 600;
  font-size: 15px;
}
.taskpriority {
  font-weight: bold;
  margin-left: 8px;
  padding: 2px 6px;
  border-radius: 4px;
  font-size: 13px;
}
.taskdescription {
  display: block;
  margin: 6px 0 0 28px;
  color: #444;
  font-size: 14px;
  font-style: italic;
}
.taskinfo {
  display: flex;
  gap: 20px;
  font-size: 13px;
  color: #555;
}
.taskmeta {
  display: flex;
  gap: 15px;
  margin-top: 4px;
  font-size: 12px;
  color: #666;
  font-style: italic;
}
.taskactions {
  display: flex;
  gap: 10px;
  justify-content: flex-end;
}
.deletetask, .edittask {
  background-color: #fff;
  border: 2px solid;
  padding: 6px 12px;
  border-radius: 4px;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.2s ease;
}
.deletetask {
  color: #b00020;
  border-color: #b00020;
}
.edittask {
  color: #004264;
  border-color: #004264;
}
.deletetask:hover {
  background-color: #b00020;
  color: #fff;
}
.edittask:hover {
  background-color: #004264;
  color: #fff;
}
.task-item.done .taskdetails {
  opacity: 0.6;
}

.priority-0 {
  background: #8bc34a;
}

.priority-1 {
  background: #ffb300;
}

.priority-2 {
  background: #e53935;
}

.reload-overlay {
  position: fixed;
  inset: 0;
  background: rgba(255, 255, 255, 0.9);
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  z-index: 9999;
  font-family: sans-serif;
  color: #004264;
  font-size: 18px;
  text-align: center;
}

.spinner {
  width: 50px;
  height: 50px;
  border: 5px solid #ddd;
  border-top-color: #004264;
  border-radius: 50%;
  animation: spin 1s linear infinite;
  margin-bottom: 20px;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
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

.filter-group select {
  padding: 8px;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 14px;
  background: white;
}

.animal-toggle-container {
  text-align: center;
  margin-top: 15px;
}

.animal-toggle-btn {
  background-color: #004264;
  color: white;
  border: none;
  border-radius: 6px;
  padding: 8px 18px;
  font-size: 14px;
  cursor: pointer;
  transition: background 0.2s ease;
}
.animal-toggle-btn:hover {
  background-color: #003452;
}

.fade-enter-active, .fade-leave-active {
  transition: all 0.3s ease;
}
.fade-enter-from, .fade-leave-to {
  opacity: 0;
  transform: translateY(-5px);
}

.add-icon, .edit-icon, .delete-icon, .details-icon, .export-icon {
  width: 22px;
  height: 22px;
  vertical-align: middle;
}

.add-icon, .export-icon {
  margin-right: 10px;
}

:deep(.col-actions) {
  max-width: 225px;
  width: 225px;
}
</style>