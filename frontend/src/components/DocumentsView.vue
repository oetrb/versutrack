<template>
  <AppLayout>
    <PageHeaderCard
      title="Dokumentenübersicht"
      subtitle="Hier können Sie alle Dokumente einsehen, hochladen und verwalten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Dokumentenübersicht' }
      ]"
    />

    <div class="content card mx-auto">
      <div class="tables-container">
        <div class="doc-card" v-for="cat in categories" :key="cat.key">
          
          <div class="doc-header">
            <h4>{{ cat.title }}</h4>
          </div>

          <button class="upload-btn" @click="openModal(cat.key)">
            <img src="/src/assets/upload.png" class="upload-icon" /> neues Dokument hochladen
          </button>

          <div v-if="activeModal === cat.key" class="modal-overlay" @click.self="closeModal">
            <div class="modal-card">
              <h3>📎 Neues Dokument hochladen</h3>

              <div v-if="cat.showSelect" class="form-group">
                <div v-if="activeModal === 'animal'">
                  <label>Tier auswählen</label>
                </div>

                <div v-if="activeModal === 'project'">
                  <label>Projekt auswählen</label>
                </div>

                <div v-if="activeModal === 'room'">
                  <label>Raum auswählen</label>
                </div>

                <select v-model="cat.selectedId.value">
                  <option :value="null">Bitte auswählen...</option>
                  <option
                    v-for="item in cat.getSelectItems"
                    :key="item"
                    :value="item.AnimalId || item.ProjectId || item.RoomId"
                  >
                    {{ cat.labelField(item) }}
                  </option>
                </select>
              </div>

              <div class="form-group">
                <label>Dokumenttyp auswählen</label>
                <select v-model="selectedDocType">
                  <option :value="null">Bitte Typ wählen...</option>
                  <option
                    v-for="(label, key) in filteredDocTypeOptions"
                    :key="key"
                    :value="key"
                  >{{ label }}</option>
                </select>
              </div>

              <UploadCard
                v-if="cat.uploadAllowed"
                label="Dokument auswählen und hochladen"
                accept=".pdf,.jpg,.jpeg,.png"
                :max-size-m-b="20"
                :upload-url="cat.uploadCallback"
                @uploaded="onUploaded"
              />
              <p v-else class="info-text">Bitte alle Felder auswählen.</p>

              <div class="actions">
                <button class="cancel-btn" @click="closeModal">❌ Abbrechen</button>
              </div>
            </div>
          </div>

          <vue-good-table
            v-if="cat.rows.length"
            :columns="cat.columns"
            :rows="cat.rows"
            :search-options="{ 
              enabled: true,
              placeholder: 'Dokument suchen...',
             }"
            :pagination-options="{
                enabled: true,
                perPage: 5,
                nextLabel: 'Weiter',
                prevLabel: 'Zurück',
                rowsPerPageLabel: 'Zeilen pro Seite'
              }"
          >
            <template #table-row="props">
              <span v-if="props.column.field === 'actions'">
                <button class="open-btn" @click="documentStore.openDocument(props.row.DocumentId)">
                  <img src="/src/assets/open.png" class="open-icon" />
                </button>
                <button class="details-btn" @click="documentStore.downloadDocument(props.row.DocumentId)">
                  <img src="/src/assets/download.png" class="download-icon" />
                </button>
                <button class="delete-btn" @click="documentStore.deleteDocument(props.row.DocumentId, props.row.Title)">
                  <img src="/src/assets/delete.png" class="delete-icon" />
                </button>
                <button class="print-btn" @click="printDoc(props.row)">
                  <img src="/src/assets/print.png" class="print-icon" />
                </button>
              </span>
              <span v-else>{{ formatCell(props.row, props.column.field) }}</span>
            </template>
          </vue-good-table>

          <p v-else class="info-text">Keine Dokumente vorhanden.</p>

        </div>
</div>

    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted, computed } from "vue"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"
import axios from "axios"

import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import UploadCard from "./UploadCard.vue"

import { useDocumentStore } from "../stores/documentStore"
import { useAnimalStore } from "../stores/animalStore"
import { useProjectStore } from "../stores/projectStore"
import { useRoomStore } from "../stores/roomStore"

import { formatDateTime } from "../services/helpers"

const documentStore = useDocumentStore()
const animalStore = useAnimalStore()
const projectStore = useProjectStore()
const roomStore = useRoomStore()

const baseColumns = [
  { label: "Titel", field: "Title", thClass: "col-title", tdClass: "col-title" },
  { label: "Typ", field: "DocType", thClass: "col-type", tdClass: "col-type" },
  { label: "Uploader", field: "UploadedBy", thClass: "col-uploader", tdClass: "col-uploader" },
  { label: "Datum", field: "UploadedAt", thClass: "col-date", tdClass: "col-date" },
  { label: "Aktionen", field: "actions", thClass: "col-actions", tdClass: "col-actions" }
]

const animalColumns = computed(() => [
  { label: "Animal-ID", field: "AnimalId", thClass: "col-id", tdClass: "col-id" },
  ...baseColumns
])

const projectColumns = computed(() => [
  { label: "Genehmigungsnummer", field: "Approval", thClass: "col-approval", tdClass: "col-approval" },
  { label: "Projekt-Code", field: "ProjectCode", thClass: "col-prjcode", tdClass: "col-prjcode" },
  ...baseColumns
])

const roomColumns = computed(() => [
  { label: "Raumnummer", field: "RoomName", thClass: "col-roomno", tdClass: "col-roomno" },
  ...baseColumns
])

const otherColumns = computed(() => [...baseColumns])

const categories = computed(() => [
  {
    key: "animal",
    title: "Tierbezogene Dokumente",
    rows: documentStore.animalDocs,
    columns: animalColumns.value,
    uploadAllowed: selectedAnimalId.value !== null,
    uploadCallback: (file) => documentStore.uploadDocument(file, selectedDocType.value, selectedAnimalId.value),
    getSelectItems: animalStore.animals,
    labelField: (a) => `${a.AnimalNumber || 'Unbekannt'} (ID: ${a.AnimalId})`,
    selectedId: selectedAnimalId,
    showSelect: true
  },
  {
    key: "project",
    title: "Projektbezogene Dokumente",
    rows: documentStore.projectDocs,
    columns: projectColumns.value,
    uploadAllowed: selectedProjectId.value !== null,
    uploadCallback: (file) => documentStore.uploadDocument(file, selectedDocType.value, null, selectedProjectId.value),
    getSelectItems: projectStore.projects,
    labelField: (p) => `${p.ProjectCode || 'Unbekannt'} (ID: ${p.ProjectId})`,
    selectedId: selectedProjectId,
    showSelect: true
  },
  {
    key: "room",
    title: "Raumbezogene Dokumente",
    rows: documentStore.roomDocs,
    columns: roomColumns.value,
    uploadAllowed: selectedRoomId.value !== null,
    uploadCallback: (file) => documentStore.uploadDocument(file, selectedDocType.value, null, null, selectedRoomId.value),
    getSelectItems: roomStore.rooms,
    labelField: (r) => `${r.Name || 'Unbekannt'} (ID: ${r.RoomId})`,
    selectedId: selectedRoomId,
    showSelect: true
  },
  {
    key: "other",
    title: "Sonstige Dokumente",
    rows: documentStore.generalDocs,
    columns: otherColumns.value,
    uploadAllowed: selectedDocType.value !== null,
    uploadCallback: (file) => documentStore.uploadDocument(file, selectedDocType.value),
    showSelect: false
  }
])

function formatCell(row, field) {
  if (field === "actions") return ""
  if (field === "RoomName") return row.Room?.Name || "-"
  if (field === "ProjectCode") return row.Project?.ProjectCode || "-"
  if (field === "Approval") return row.Project?.Approval?.ApprovalNumber || "-"

  const value = row[field]
  if (field.toLowerCase() === "uploadedat") return formatDateTime(value)
  if (field.toLowerCase() === "doctype") return documentStore.docTypeOptions[value] || value
  return value ?? "-"
}

const activeModal = ref(null)
const selectedAnimalId = ref(null)
const selectedProjectId = ref(null)
const selectedRoomId = ref(null)
const selectedDocType = ref(null)

function openModal(type) {
  activeModal.value = type
  selectedDocType.value = null

}
function closeModal() {
  activeModal.value = null
  selectedAnimalId.value = null
  selectedProjectId.value = null
  selectedRoomId.value = null
}

async function onUploaded() {
  await documentStore.fetchDocuments()
  closeModal()
  alert("✅ Datei erfolgreich hochgeladen.")
}

async function printDoc(doc) {
  const res = await axios.get(`/Documents/${doc.DocumentId}`, { responseType: "blob" })
  const blob = new Blob([res.data], { type: res.headers["content-type"] })
  const url = URL.createObjectURL(blob)
  const win = window.open(url, "_blank")
  win?.addEventListener("load", () => win.print())
}
const filteredDocTypeOptions = computed(() => {
  if (activeModal.value === "other") {
    return Object.fromEntries(
      Object.entries(documentStore.docTypeOptions).filter(
        ([, label]) => label === "Template" || label === "General"
      )
    )
  }
  return documentStore.docTypeOptions
})

onMounted(async () => {
  await Promise.all([
    animalStore.fetchAnimals(),
    projectStore.fetchProjects(),
    roomStore.fetchRooms(),
    documentStore.fetchDocuments()
  ])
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

.tables-container {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 20px;
  margin-top: 20px;
  align-items: stretch;
}

@media (max-width: 1024px) {
  .tables-container {
    grid-template-columns: 1fr;
  }
}

.doc-card {
  position: relative;
  display: flex;
  flex-direction: column;
  justify-content: flex-start;

  background: #f9f9f9;
  color: #004264;
  border-radius: 8px;
  border: 1px solid #004264;
  padding: 20px 15px 15px 15px;
  box-shadow: 0 2px 5px rgba(0,0,0,0.1);

  overflow: hidden;
}

.doc-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
  padding-right: 70px;
}

.upload-btn {
  position: absolute;
  top: 15px;
  right: 15px;
  background-color: white;
  color: #004264;
  border: 1px solid #004264;
  padding: 6px 14px;
  border-radius: 6px;
  cursor: pointer;
  font-size: 14px;
  font-weight: 500;
  box-shadow: 0 2px 6px rgba(0,0,0,0.08);
}

.upload-btn:hover {
  background: #f0f8ff;
  outline: 2px solid #004264;
  outline-offset: -2px;
}

.upload-icon, .open-icon, .download-icon, .print-icon, .delete-icon {
  width: 18px;
  height: 18px;
  vertical-align: middle;
}

.upload-icon {
  margin-right: 10px;
}

.details-btn,
.delete-btn,
.print-btn,
.open-btn {
  background-color: white;
  color: #004264;
  border: 1px solid #004264;

  padding: 10px 20px;
  border-radius: 5px;

  cursor: pointer;
  font-size: 14px;
  margin: 3px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}

.details-btn:hover,
.delete-btn:hover,
.print-btn:hover,
.open-btn:hover {
  background: #f0f8ff;
  outline: 2px solid #004264;
  outline-offset: -2px;
}

.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.4);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 50;
}
.modal-card {
  background: white;
  padding: 20px 30px;
  border-radius: 8px;
  width: 400px;
  box-shadow: 0 4px 10px rgba(0,0,0,0.2);
}
.modal-card h3 {
  margin-bottom: 15px;
  color: #004264;
  text-align: center;
}
.form-group {
  display: flex;
  flex-direction: column;
  margin-bottom: 15px;
}
.form-group label {
  font-weight: 600;
  color: #004264;
  margin-bottom: 6px;
}
.form-group select, .form-group input[type="file"] {
  padding: 8px;
  border: 1px solid #ddd;
  border-radius: 6px;
}
.cancel-btn {
  background: #f3f3f3;
  border: 1px solid #ccc;
  padding: 6px 14px;
  border-radius: 6px;
  cursor: pointer;
}

:deep(.vue-good-table) {
  width: 100%;
  overflow-x: auto;
}

:deep(.vue-good-table table) {
  table-layout: fixed;
  width: 100%;
}

:deep(.vue-good-table th),
:deep(.vue-good-table td) {
  white-space: normal !important;
  word-wrap: break-word;
  overflow-wrap: break-word;
  text-overflow: ellipsis;
  overflow: hidden;
}

:deep(.col-title) {
  max-width: 125px;
  width: 125px;
}
:deep(.col-approval) {
  max-width: 125px;
  width: 125px;
  text-align: center;
}
:deep(.col-type) {
  max-width: 100px;
  width: 100px;
  text-align: center;
}
:deep(.col-id) {
  max-width: 75px;
  width: 75px;
  text-align: center;
}
:deep(.col-roomno) {
  max-width: 75px;
  width: 75px;
  text-align: center;
}
:deep(.col-uploader) {
  max-width: 100px;
  width: 100px;
  text-align: center;
}
:deep(.col-date) {
  max-width: 110px;
  width: 110px;
  text-align: center;
}
:deep(.col-actions) {
  max-width: 110px;
  width: 110px;
  text-align: center;
}
</style>
