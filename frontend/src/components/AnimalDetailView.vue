<template>
  <div class="detail-container">
    <div class="detail-header">
      <div class="header-top">
        <h3 class="form-title">Tier Details</h3>
        <button class="close-btn" @click="emit('close')" title="Schließen">✖</button>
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
    </div>

    <div class="tab-content">
      <div v-if="activeTab === 'Steckbrief'">
        <div class="animal-details-grid">
          <div><strong>Tier-ID:</strong> {{ animal?.AnimalId || "—" }}</div>
          <div><strong>Tiernummer:</strong> {{ animal?.AnimalNumber || "—" }}</div>
          <div><strong>Geschlecht:</strong> {{ formatSex(animal?.Sex) || "—" }}</div>
          <div><strong>Geburtstag:</strong> {{ animal?.BirthDate ? formatDateTime(animal.BirthDate) : "—" }}</div>
          <div><strong>Generation:</strong> {{ animal?.Generation || "—" }}</div>
          <div><strong>Linie/Stamm:</strong> {{ animal?.Line?.Name || "—" }}</div>
          <div><strong>Spezies:</strong> {{ animal?.Species?.Name || "—" }}</div>
          <div><strong>Mutter-ID:</strong> {{ animal?.MotherId || "—" }}</div>
          <div><strong>Vater-ID:</strong> {{ animal?.FatherId || "—" }}</div>
          <div><strong>Herkunft:</strong> {{ animal?.Origin || "—" }}</div>
          <div><strong>Eingangsdatum:</strong> {{ formatDateTime(animal?.EntryDate) || "—" }}</div>
          <div><strong>Ausgangsdatum:</strong> {{ formatDateTime(animal?.ExitDate) || "—" }}</div>
          <div><strong>Genotyp:</strong> {{ animal?.Genotype || "—" }}</div>
          <div><strong>Käfig-ID:</strong> {{ animal?.CageId || "—" }}</div>
          <div><strong>Raum-ID:</strong> {{ animal?.RoomId || "—" }}</div>
          <div><strong>Kommentar:</strong> {{ animal?.Comment || "—" }}</div>
          <div><strong>Ohrbiopsien:</strong> {{ animal?.Earbiopsies || "—" }}</div>
          <div><strong>Genehmigungsnummer:</strong> {{ animal?.ApprovalId || "—" }}</div>
        </div>
      </div>

      <div v-if="activeTab === 'Dokumente'">
        <UploadCard
          :upload-url="(file) => documentStore.uploadDocument(file, 0, animal.AnimalId)"
          accept=".pdf,.jpg,.jpeg,.png"
          :max-size-m-b="20"
          @uploaded="onUploaded"
        />

        <vue-good-table
          v-if="documents.length"
          :columns="docColumns"
          :rows="documents"
          :search-options="{ enabled: true }"
        >
          <template #table-row="props">
            <span v-if="props.column.field === 'UploadedAt'">
              {{ formatDateTime(props.row[props.column.field]) }}
            </span>

            <span v-else-if="props.column.field === 'actions'">
              <button class="details-btn" @click="downloadDoc(props.row)">
                <img src="/src/assets/download.png" class="download-icon" />
              </button>
              <button class="delete-btn" @click="deleteDoc(props.row)">
                <img src="/src/assets/delete.png" class="delete-icon" />
              </button>
            </span>
          </template>
        </vue-good-table>

        <p v-else class="info-text">Keine Dokumente vorhanden.</p>
      </div>


      <div v-if="activeTab === 'Behandlungen'">
        <p class="info-text">Noch keine Behandlungsdaten implementiert.</p>
      </div>

      <div v-if="activeTab === 'Aufträge'">
        <vue-good-table
          v-if="tasks.length"
          :columns="taskColumns"
          :rows="tasks"
          :search-options="{ enabled: true }"
        >
          <template #table-row="props">
            <span v-if="props.column.field === 'actions'">
              <button class="delete-btn" @click="deleteTask(props.row)">Löschen</button>
              <button class="edit-btn" @click="editTask(props.row)">Bearbeiten</button>
            </span>
          </template>
        </vue-good-table>

        <p v-else class="info-text">Keine Aufträge vorhanden.</p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from "vue"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"
import UploadCard from "../components/UploadCard.vue"

import { useDocumentStore } from "../stores/documentStore"
import { useTaskStore } from "../stores/taskStore"
import axios from "axios"
import { formatDateTime, formatSex, formatStatus } from "../services/helpers"
import { useRouter } from "vue-router"

const router = useRouter()

const props = defineProps({ animal: { type: Object, required: true } })
const emit = defineEmits(["close"])

const documentStore = useDocumentStore()
const taskStore = useTaskStore()

const tabs = ["Steckbrief", "Dokumente", "Behandlungen", "Aufträge"]
const activeTab = ref("Steckbrief")

const documents = ref([])
const tasks = ref([])

const docColumns = [
  { label: "ID", field: "DocumentId" },
  { label: "Titel", field: "Title" },
  { label: "Typ", field: "DocType" },
  { label: "Uploader", field: "UploadedBy" },
  { label: "Datum", field: "UploadedAt" },
  { label: "Aktionen", field: "actions" }
]

async function fetchDocuments() {
  documents.value = await documentStore.fetchDocumentsOfAnimals(props.animal.AnimalId)
}

async function onUploaded() {
  await fetchDocuments()
  alert("✅ Datei erfolgreich hochgeladen!")
}

function downloadDoc(doc) {
  documentStore.downloadDocument(doc.DocumentId)
}

async function deleteDoc(doc) {
  await documentStore.deleteDocument(doc.DocumentId, doc.Title)
  await fetchDocuments()
}

const taskColumns = [
  { label: "ID", field: "WorkTaskId" },
  { label: "Titel", field: "Title" },
  { label: "Datum", field: "Date" },
  { label: "Status", field: "IsCompleted" },
  { label: "Erledigt am", field: "DateCompleted" },
  { label: "Erledigt von", field: "DoneBy" },
  { label: "Aktionen", field: "actions" }
]

async function fetchTasks() {
  try {
    const { data } = await axios.get(`/Animals/${props.animal.AnimalId}/tasks`)
    tasks.value = (Array.isArray(data) ? data : []).map(t => ({
      ...t,
      Status: formatStatus(t.IsCompleted),
      Date: formatDateTime(t.Date),
      DateCompleted: formatDateTime(t.DateCompleted),
      DoneBy: t.DoneByUser.DisplayName
    }))
  } catch {
    tasks.value = []
  }
}

async function deleteTask(task) {
  if (!confirm(`Soll Auftrag "${task.title}" wirklich gelöscht werden?`)) return
  await taskStore.deleteTask(task.WorkTaskId)
  await fetchTasks()
}

async function editTask(task) {
  router.push({ name: "EditTaskView", params: { id: task.WorkTaskId } })
}

onMounted(() => {
  fetchDocuments()
  fetchTasks()
})
</script>


<style scoped>
.detail-container {
  display: flex;
  flex-direction: column;
  height: 100%;
  overflow: hidden;
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 5px rgba(0,0,0,0.05);
}

.detail-header {
  position: sticky;
  top: 0;
  z-index: 20;
  background: #f5f7fb;
  border-bottom: 2px solid #004264;
  padding: 15px 20px;
}

.header-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.form-title {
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
}
.close-btn:hover { color: #b30000; }

.tabs {
  display: flex;
  gap: 12px;
  margin-top: 12px;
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

.animal-details-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 10px 25px;
  padding: 10px 10px 30px 10px;
  border: 1px solid #eee;
  border-radius: 8px;
  background: #fafafa;
  margin-top: 10px;
  font-size: 14px;
  color: #333;
}

.animal-details-grid div {
  padding: 8px 10px;
  background: white;
  border: 1px solid #e6e6e6;
  border-radius: 6px;
  line-height: 1.4;
  box-shadow: 0 1px 2px rgba(0,0,0,0.03);
}
.animal-details-grid strong {
  color: #004264;
  font-weight: 600;
}

.info-text {
  color: #666;
  font-size: 14px;
  margin-top: 10px;
  text-align: center;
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
.upload-empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  gap: 10px;
}

.upload-fileinfo {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
  font-size: 14px;
  color: #333;
  border: 1px solid #ddd;
  padding: 6px 10px;
  border-radius: 6px;
  background: #fff;
}
.upload-fileinfo .file-name {
  flex: 1;
  margin-right: 10px;
  color: #004264;
  text-overflow: ellipsis;
  overflow: hidden;
  white-space: nowrap;
}

.upload-actions {
  display: flex;
  justify-content: flex-end;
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
  background-color: white;
  color: #004264;
}
.upload-btn.primary:hover { background-color: #004264; color: white; }

.progress-bar {
  width: 100%;
  background: #eee;
  border-radius: 6px;
  height: 10px;
  overflow: hidden;
  margin-top: 10px;
}
.progress-fill {
  height: 100%;
  background: #004264;
  transition: width 0.3s ease;
}

.delete-btn, .details-btn, .edit-btn {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 6px 14px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  margin: 5px;
  transition: all 0.2s ease;
}
.delete-btn:hover, .details-btn:hover {
  background-color: #e6eef5;
}

.upload-icon, .open-icon, .download-icon, .print-icon, .delete-icon {
  width: 22px;
  height: 22px;
  vertical-align: middle;
}
</style>
