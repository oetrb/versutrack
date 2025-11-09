<template>
  <div
    class="upload-card"
    @dragover.prevent="onDragOver"
    @dragleave.prevent="onDragLeave"
    @drop.prevent="onFileDrop"
    :class="{ dragging: isDragging }"
  >
    <input type="file" ref="fileInput" @change="handleFileSelect" hidden multiple :accept="props.accept" />

    <div v-if="!selectedFiles.length" class="upload-empty">
      <p>Dateien hochladen: Ziehen Sie Dateien hierher oder klicken Sie auf „Dateien auswählen“</p>
      <button class="upload-btn primary" @click="$refs.fileInput.click()"><img src="/src/assets/select.png" alt="select" class="select-icon" /> Dokumente auswählen</button>
    </div>

    <div v-else>
      <div v-for="(file, idx) in selectedFiles" :key="idx" class="upload-fileinfo">
        <span class="file-name">📎 {{ file.name }}</span>
        <button class="upload-btn" @click="removeFile(idx)"><img src="/src/assets/delete.png" alt="delete" class="delete-icon" /></button>
      </div>

      <div v-if="documentStore.uploadProgress > 0" class="progress-container">
        <div class="progress-fill" :style="{ width: documentStore.uploadProgress + '%' }"></div>
      </div>

      <button class="upload-btn primary" @click="uploadFiles"><img src="/src/assets/upload.png" alt="upload" class="upload-icon" /></button>
    </div>
  </div>
</template>

<script setup>
import { ref } from "vue"
import { useDocumentStore } from "../stores/documentStore"

const documentStore = useDocumentStore()

const props = defineProps({
  uploadUrl: {
    type: [String, Function],
    required: true,
  },
  extraFields: {
    type: Object,
    default: () => ({}),
  },
  accept: {
    type: String,
    default: "*/*",
  },
  maxSizeMB: {
    type: Number,
    default: 20,
  },
})

const emit = defineEmits(["uploaded"])

const selectedFiles = ref([])
const isDragging = ref(false)

function onDragOver() { isDragging.value = true }
function onDragLeave() { isDragging.value = false }
function onFileDrop(e) { isDragging.value = false; addFiles(e.dataTransfer.files) }
function handleFileSelect(e) { addFiles(e.target.files) }

function addFiles(files) {
  if (!files?.length) return
  const arr = Array.from(files)
  const maxSize = props.maxSizeMB * 1024 * 1024

  arr.forEach((file) => {
    if (file.size > maxSize) {
      alert(`❌ Datei ${file.name} ist größer als ${props.maxSizeMB} MB`)
      return
    }
    selectedFiles.value.push(file)
  })
}

function removeFile(index) {
  selectedFiles.value.splice(index, 1)
}

async function uploadFiles() {
  if (!selectedFiles.value.length) return

  for (const file of selectedFiles.value) {
    try {
      if (typeof props.uploadUrl === "function") {
        await props.uploadUrl(file)
      } else {
        await documentStore.uploadDocument(file, props.extraFields.docType, props.extraFields.animalId, props.extraFields.projectId, props.extraFields.roomId)
      }
    } catch (err) {
      alert(`❌ Fehler beim Hochladen von ${file.name}`)
    }
  }

  selectedFiles.value = []
  emit("uploaded")
}
</script>

<style scoped>
.upload-card {
  border: 2px dashed #004264;
  border-radius: 10px;
  padding: 20px;
  text-align: center;
  background: #f9f9f9;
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
  margin-top: 10px;
}
.upload-btn.primary {
  background-color: white;
  color: #004264;
}

.upload-fileinfo {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 8px;
  border: 1px solid #ddd;
  border-radius: 6px;
  padding: 6px 10px;
  background: #fff;
}

.progress-container {
  width: 100%;
  background: #ddd;
  border-radius: 6px;
  margin-top: 10px;
  height: 10px;
  overflow: hidden;
}
.progress-fill {
  height: 100%;
  background: #4caf50;
  transition: width 0.25s;
}

.select-icon, .upload-icon, .delete-icon {
  width: 22px;
  height: 22px;
  vertical-align: middle;
}
</style>
