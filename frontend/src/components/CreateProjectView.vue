<template>
  <AppLayout>

    <PageHeaderCard
      title="Projekt anlegen"
      subtitle="Neues Projekt zur Datenbank hinzufügen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Projektübersicht', to: '/projects' },
        { label: 'Projekt anlegen' }
      ]"
    />

    <div class="content card mx-auto">
      <h3 class="form-title">Neues Projekt anlegen</h3>

      <form class="project-form" @submit.prevent="submitForm">

        <div class="form-group">
          <label for="projectCode">Projektcode <span class="required">*</span></label>
          <input id="projectCode" v-model="form.projectCode" type="text" placeholder="z.B. PRJ-001" required />
        </div>

        <div class="form-group">
          <label for="title">Projekttitel <span class="required">*</span></label>
          <input id="title" v-model="form.title" type="text" placeholder="z.B. Cancer Drug Study" required />
        </div>

          <div class="form-group">
            <label for="description">Detailbeschreibung</label>
            <textarea id="description" v-model="form.description" rows="4" placeholder="Beschreibung eingeben..."></textarea>
          </div>

        <div class="form-group">
          <label for="startDate">Startdatum <span class="required">*</span></label>
          <input id="startDate" v-model="form.startDate" type="date" required />
        </div>

        <div class="form-group">
          <label for="endDate">Enddatum <span class="required">*</span></label>
          <input id="endDate" v-model="form.endDate" type="date" required />
        </div>

        <div class="form-group">
          <label for="animalsPlanned">Geplante Anzahl Tiere</label>
          <input id="animalsPlanned" v-model.number="form.animalsPlanned" type="number" min="0" />
        </div>

        <div class="form-group">
          <label for="proceduresUsed">Verfahren, Prozeduren, Hinweise, ...</label>
          <textarea id="proceduresUsed" v-model="form.proceduresUsed" placeholder="Hier können Sie Ihre Bemerkung hinzufügen..."></textarea>
        </div>

        <div class="form-group">
          <label for="piUserId">Projektleiter <span class="required">*</span></label>
          <select id="piUserId" v-model="form.piUserId" required>
            <option disabled value="">-- Leiter auswählen --</option>
            <option 
              v-for="p in projectMemberStore.projectMembers" 
              :key="p.UserId" 
              :value="p.UserId">
              {{ p.User?.DisplayName }} ({{ p.User?.Email }})
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="approvalId">Genehmigungsnummer</label>
          <select id="approvalId" v-model="form.approvalId">
            <option disabled value="">-- Genehmigung auswählen --</option>
            <option
              v-for="a in approvalStore.approvals"
              :key="a.ApprovalId"
              :value="a.ApprovalId"
            >
              {{ a.ApprovalNumber }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="facilityId">Einrichtung</label>
          <select id="facilityId" v-model.number="form.facilityId">
            <option disabled value=null>-- wählen --</option>
            <option
              v-for="fc in facilityStore.facilities"
              :key="fc.FacilityId"
              :value="fc.FacilityId"
            >
              {{ fc.FacilityName }}
            </option>
          </select>
        </div>

        <div class="form-group span-2">
        <label>Projekt-Tiere auswählen</label>

        <div class="filter-row">
        <label for="speciesFilter" class="filter-label">Filtern nach Tierart:</label>
        <select id="speciesFilter" v-model="selectedFilter" class="filter-select">
            <option value="all">Alle Tiere</option>
            <option
            v-for="(sp, idx) in speciesOptions"
            :key="idx"
            :value="sp"
            >
            {{ sp }}
            </option>
        </select>
        </div>

        <div class="scroll-hint">
            <span>🐭 Insgesamt {{ animals.length }} Tiere – jeweils 10 pro Seite.</span>
        </div>

        <div v-for="animal in paginatedAnimals" :key="animal.AnimalId" class="animal-card" :class="{ placeholder: animal.isPlaceholder }">
        <template v-if="!animal.isPlaceholder">
            <input
            type="checkbox"
            :id="'animal-' + animal.AnimalId"
            :value="animal.AnimalId"
            v-model="selectedAnimals"
            />
            <label :for="'animal-' + animal.AnimalId">
            {{ animal.AnimalNumber }} – {{ formatSex(animal.Sex) }} – {{ animal.Species?.Name ?? 'Spezie unbekannt' }} – {{ animal.Line?.Name ?? 'Linie unbekannt' }}
            </label>
            <select
            v-if="selectedAnimals.includes(animal.AnimalId)"
            v-model="roles[animal.AnimalId]"
            class="role-select"
            >
              <option :value="0">Primary</option>
              <option :value="1">Reserve</option>
              <option :value="2">Donor</option>
            </select>
        </template>

        <template v-else>
            <div class="empty-row"></div>
        </template>
        </div>

        <div class="pagination-controls">
            <button 
            type="button"
            class="page-btn"
            :disabled="currentPage === 1"
            @click="prevPage"
            >
            ⬅️ Vorherige Seite
            </button>

            <span>Seite {{ currentPage }} von {{ totalPages }}</span>

            <button 
            type="button"
            class="page-btn"
            :disabled="currentPage === totalPages"
            @click="nextPage"
            >
            Nächste Seite ➡️
            </button>
        </div>
        </div>

        <div class="form-group span-2">
          <label>Projektmitglieder</label>
          <div class="member-list">
            <div v-for="(member, idx) in members" :key="idx" class="member-row">
              <select v-model="member.userId" class="member-input" required>
                <option disabled value="">-- Mitglied auswählen --</option>
                <option
                  v-for="u in projectMemberStore.projectMembers"
                  :key="u.UserId"
                  :value="u.UserId"
                >
                  {{ u.User?.DisplayName }} ({{ u.User?.Email }})
                </option>
              </select>
              
              <select v-model="member.role" class="member-input" required>
                <option disabled value="">-- Rolle auswählen --</option>
                <option value="Owner">Besitzer</option>
                <option value="PI">Projektleiter</option>
                <option value="COI">CO-Projektleiter</option>
                <option value="StudyDirector">Studienleiter</option>
                <option value="Veterinarian">Veterinär</option>
                <option value="AnimalCare">Tierpfleger</option>
                <option value="Technician">Techniker</option>
                <option value="DataManager">Daten Manager</option>
                <option value="FacilityManager">Institutsleiter</option>
                <option value="Student">Student</option>
                <option value="Observer">Beobachter</option>
                <option value="Other">Andere</option>
              </select>

              <button type="button" class="remove-btn" @click="removeMember(idx)">❌</button>
            </div>
          </div>
          <button type="button" class="add-btn" @click="addMember">+ Mitglied hinzufügen</button>
        </div>

        <div class="form-group span-2">
          <label>Dokumente hochladen</label>
          <div
            class="upload-card"
            @dragover.prevent="isDragging = true"
            @dragleave.prevent="isDragging = false"
            @drop.prevent="handleDrop"
            :class="{ dragging: isDragging }"
          >
            <input type="file" ref="fileInput" multiple hidden @change="handleFileSelect" />
            <p v-if="!selectedFiles.length">Dateien hierher ziehen oder auswählen.</p>
            <ul v-else>
              <li v-for="(file, idx) in selectedFiles" :key="idx">
                {{ file.name }}
                <button @click="removeFile(idx)">❌</button>
              </li>
            </ul>
            <button class="upload-btn" @click="$refs.fileInput.click()">📎 Datei auswählen</button>
          </div>
        </div>

        <div class="form-actions span-2">
          <button type="submit" class="submit-btn">Projekt speichern</button>
          <button type="button" class="cancel-btn" @click="cancel">Abbrechen</button>
        </div>
      </form>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted, computed } from "vue"
import { useRouter } from "vue-router"
import { useAnimalStore } from "../stores/animalStore"
import { useProjectStore } from "../stores/projectStore"
import { useFacilityStore } from "../stores/facilityStore"
import { useApprovalStore } from "../stores/approvalStore"
import { useProjectMemberStore } from "../stores/projectMembersStore"
import { useDocumentStore } from "../stores/documentStore"
import AppLayout from "../components/AppLayout.vue"
import PageHeaderCard from "../components/PageHeaderCard.vue"
import { formatSex } from '../services/helpers'

const router = useRouter()
const animalStore = useAnimalStore()
const facilityStore = useFacilityStore()
const projectMemberStore = useProjectMemberStore()
const projectStore = useProjectStore()
const documentStore = useDocumentStore()
const approvalStore = useApprovalStore()

const form = ref({
  projectCode: "",
  title: "",
  description: "",
  projectName: "",
  startDate: "",
  endDate: "",
  animalsPlanned: 0,
  proceduresUsed: "null",
  piUserId: "",
  facilityId: null,
  approvalId: ""
})

const animals = ref([])
const selectedAnimals = ref([])
const roles = ref({})

const members = ref([])

const isDragging = ref(false)
const selectedFiles = ref([])

const speciesOptions = ref([])

onMounted(async () => {
  await animalStore.fetchAnimals()
  animals.value = animalStore.animals || []

  console.log("Tiere:", animals.value)

  const speciesList = animals.value
    .map(a => a.Species?.Name || null)
    .filter(s => s && s.trim() !== "")

  speciesOptions.value = [...new Set(speciesList)].sort()

  await facilityStore.fetchFacilities()
  await projectMemberStore.fetchProjectMembers()
  await approvalStore.fetchApprovals()
})

function addMember() {
  members.value.push({ userId: "", role: "" })
}
function removeMember(idx) {
  members.value.splice(idx, 1)
}

function handleDrop(e) {
  isDragging.value = false
  selectedFiles.value = Array.from(e.dataTransfer.files)
}
function handleFileSelect(e) {
  selectedFiles.value = Array.from(e.target.files)
}
function removeFile(i) {
  selectedFiles.value.splice(i, 1)
}

async function submitForm() {
  try {
    const projectAnimals = selectedAnimals.value.map(id => ({
      animalId: id,
      fromDate: new Date().toISOString(),
      roleInProject: Number(roles.value[id])
    }))

    const projectMembers = members.value
      .filter(m => m.userId !== null && m.userId !== undefined && m.userId !== "")
      .map(m => ({
        userId: Number(m.userId),
        role: m.role
      }))


    const documentList = selectedFiles.value.map(file => ({
      title: file.name,
      docType: "Approval",
      version: "1.0",
      contentType: file.type
    }))

   const payload = {
    ...form.value,
    startDate: new Date(form.value.startDate).toISOString(),
    endDate: new Date(form.value.endDate).toISOString(),
    proceduresUsed: form.value.proceduresUsed,
    createdBy: "admin",
    projectAnimals,
    projectMembers,
    documents: documentList
    }

    const createdProject = await projectStore.createProject(payload)
    const newProjectId = createdProject?.projectId

    if (selectedFiles.value.length && newProjectId) {
      for (const file of selectedFiles.value) {
        await documentStore.uploadDocument(file, file.name.split(".")[0], 0, null, newProjectId)
      }
    }

    alert("Projekt erfolgreich angelegt")
    router.push({ path: "/projects", query: { facilityId: form.value.facilityId } })
  } catch (err) {
    console.error("❌ Fehler beim Speichern:", err)
    alert("Fehler beim Speichern.")
  }
}

const currentPage = ref(1)
const pageSize = ref(10)

const totalPages = computed(() => Math.ceil(filteredAnimals.value.length / pageSize.value))

const paginatedAnimals = computed(() => {
  const start = (currentPage.value - 1) * pageSize.value
  const end = start + pageSize.value
  const slice = filteredAnimals.value.slice(start, end)

  const emptyRows = Array.from({ length: Math.max(0, pageSize.value - slice.length) }, (_, i) => ({
    animalId: `empty-${i}`,
    isPlaceholder: true
  }))
  return [...slice, ...emptyRows]
})

function nextPage() {
  if (currentPage.value < totalPages.value) currentPage.value++
}
function prevPage() {
  if (currentPage.value > 1) currentPage.value--
}

const selectedFilter = ref("all")

const filteredAnimals = computed(() => {
  if (selectedFilter.value === "all") return animals.value
  return animals.value.filter(a => a.Species?.Name === selectedFilter.value)
})


function cancel() {
  router.push("/projects")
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
.form-title {
  margin-bottom: 20px;
  color: #004264;
}
.project-form {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;
}
.form-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
.form-group.span-2 {
  grid-column: span 2;
}
label {
  font-weight: 600;
  color: #004264;
}
input,
select,
textarea {
  padding: 10px;
  border: 1px solid #ddd;
  border-radius: 6px;
  font-size: 14px;
  transition: border-color 0.2s;
}
input:focus,
select:focus,
textarea:focus {
  border-color: #004264;
  outline: none;
}
.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  grid-column: span 2;
}
.submit-btn {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 15px;
  transition: all 0.2s ease;
}
.submit-btn:hover {
  background-color: #004264;
  color: white;
}
.cancel-btn {
  background-color: #f1f1f1;
  color: #004264;
  border: 1px solid #ccc;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 15px;
}
.cancel-btn:hover {
  background-color: #ddd;
}
.required {
  color: red;
  margin-left: 2px;
}

.scroll-hint {
  background: #f3f9ff;
  border-left: 4px solid #004264;
  color: #004264;
  font-size: 13px;
  padding: 6px 10px;
  border-radius: 4px;
  margin-bottom: 8px;
}

.animal-selection {
  display: flex;
  flex-direction: column;
  gap: 8px;
  background: #fafafa;
  border: 1px solid #ddd;
  border-radius: 6px;
  padding: 10px;
}

.animal-card {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 6px 8px;
  background: white;
  border-radius: 6px;
  transition: background-color 0.2s;
}
.animal-card:hover {
  background: #eef7ff;
}
.animal-card.placeholder:hover {
  background: white;
  cursor: default;
}
.empty-row {
  height: 44px;
  width: 100%;
  background: transparent;
}

.role-select {
  margin-left: auto;
  border: 1px solid #004264;
  border-radius: 4px;
  padding: 4px 6px;
  font-size: 13px;
  color: #004264;
}

.pagination-controls {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-top: 10px;
}
.page-btn {
  background: white;
  border: 2px solid #004264;
  color: #004264;
  padding: 6px 12px;
  border-radius: 6px;
  cursor: pointer;
  transition: all 0.2s;
  font-size: 14px;
}
.page-btn:hover {
  background-color: #004264;
  color: white;
}
.page-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.filter-row {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 8px;
}

.filter-label {
  font-weight: 600;
  color: #004264;
  font-size: 14px;
}

.filter-select {
  flex: 0 0 250px;
  padding: 6px 10px;
  border: 1px solid #004264;
  border-radius: 6px;
  color: #004264;
  font-size: 14px;
  background-color: #fdfdfd;
  cursor: pointer;
  transition: all 0.2s;
}

.filter-select:hover {
  border-color: #0074b6;
  background-color: #f3f9ff;
}

.member-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}
.member-row {
  display: flex;
  align-items: center;
  gap: 8px;
}
.member-input {
  flex: 1;
  padding: 8px;
  border: 1px solid #ccc;
  border-radius: 6px;
}
.add-btn {
  margin-top: 6px;
  background: white;
  border: 2px solid #004264;
  color: #004264;
  border-radius: 4px;
  padding: 6px 12px;
  cursor: pointer;
}
.add-btn:hover {
  background-color: #004264;
  color: white;
}
.remove-btn {
  background: none;
  border: none;
  color: #b00020;
  cursor: pointer;
  font-size: 18px;
}

.upload-card {
  border: 2px dashed #004264;
  border-radius: 10px;
  padding: 20px;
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
}
.upload-btn:hover {
  background-color: #e6eef5;
}
</style>
