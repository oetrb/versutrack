<template>
  <AppLayout>

    <PageHeaderCard
      title="Projekt bearbeiten"
      subtitle="Bestehendes Projekt aktualisieren"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Projektübersicht', to: '/projects' },
        { label: 'Projekt bearbeiten' }
      ]"
    />

    <div class="content card mx-auto">
      <h3 class="form-title">Projekt bearbeiten</h3>

      <form class="project-form" @submit.prevent="update">

        <div class="form-group">
          <label for="projectCode">Projektcode <span class="required">*</span></label>
          <input id="projectCode" v-model="form.projectCode" type="text" required />
        </div>

        <div class="form-group">
          <label for="title">Projekttitel <span class="required">*</span></label>
          <input id="title" v-model="form.title" type="text" required />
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
          <label for="proceduresUsed">Verfahren, Prozeduren, Hinweise, ...</label>
          <textarea
            id="proceduresUsed"
            v-model="form.proceduresUsed"
            :placeholder="form.proceduresUsed || 'Hier können Sie Ihre Bemerkung hinzufügen...'"
          ></textarea>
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
                v-for="sp in speciesOptions"
                :key="sp"
                :value="sp"
              >
                {{ sp }}
              </option>
            </select>
          </div>

          <div class="scroll-hint">
            <span>🐭 Insgesamt {{ animals.length }} Tiere – jeweils 10 pro Seite.</span>
          </div>

          <div
            v-for="animal in paginatedAnimals"
            :key="animal.AnimalId"
            class="animal-card"
            :class="{ placeholder: animal.isPlaceholder }"
          >
            <template v-if="!animal.isPlaceholder">
              <input
                type="checkbox"
                :id="'animal-' + animal.AnimalId"
                :value="animal.AnimalId"
                v-model="selectedAnimals"
              />
              <label :for="'animal-' + animal.AnimalId">
                {{ animal.AnimalNumber }} – {{ formatSex(animal.Sex) }} – {{ animal.Species?.Name ?? 'Unbekannt' }} – {{ animal.Line?.Name ?? 'Unbekannte Linie' }}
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

            <div v-else class="empty-row"></div>
          </div>

          <div class="pagination-controls">
            <button type="button" class="page-btn" :disabled="currentPage === 1" @click="prevPage">
              ⬅️ Vorherige Seite
            </button>

            <span>Seite {{ currentPage }} von {{ totalPages }}</span>

            <button type="button" class="page-btn" :disabled="currentPage === totalPages" @click="nextPage">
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
          <label>Dokumente</label>

          <ul v-if="existingDocuments.length">
            <li v-for="doc in existingDocuments" :key="doc.DocumentId">
              📄 {{ doc.Title }} (v{{ doc.Version }})
            </li>
          </ul>
          <small v-if="!existingDocuments.length">Keine Dokumente vorhanden.</small>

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
          <button type="submit" class="submit-btn">Projekt aktualisieren</button>
          <button type="button" class="cancel-btn" @click="cancel">Abbrechen</button>
        </div>
      </form>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted, computed } from "vue"
import { useRoute, useRouter } from "vue-router"
import AppLayout from "../components/AppLayout.vue"
import PageHeaderCard from "../components/PageHeaderCard.vue"
import { useProjectStore } from "../stores/projectStore"
import { useFacilityStore } from "../stores/facilityStore"
import { useResearchGroupStore } from "../stores/researchGroupStore"
import { useProjectMemberStore } from "../stores/projectMembersStore"
import { useDocumentStore } from "../stores/documentStore"
import { useAnimalStore } from "../stores/animalStore"
import { formatSex } from "../services/helpers"

const route = useRoute()
const router = useRouter()
const projectStore = useProjectStore()
const facilityStore = useFacilityStore()
const researchGroupStore = useResearchGroupStore()
const projectMemberStore = useProjectMemberStore()
const documentStore = useDocumentStore()
const animalStore = useAnimalStore()

const projectId = Number(route.params.id)
const rowVersion = ref(null)


const form = ref({
  projectCode: "",
  title: "",
  startDate: "",
  endDate: "",
  animalsPlanned: 0,
  piUserId: "",
  researchGroupId: null,
  facilityId: null,
  rowVersion: null
})

const animals = ref([])
const selectedAnimals = ref([])
const roles = ref({})
const speciesOptions = ref([])

const currentPage = ref(1)
const pageSize = ref(10)
const selectedFilter = ref("all")

const filteredAnimals = computed(() => {
  if (selectedFilter.value === "all") return animals.value
  return animals.value.filter(a => a.Species?.Name === selectedFilter.value)
})

const totalPages = computed(() =>
  Math.ceil(filteredAnimals.value.length / pageSize.value)
)

const paginatedAnimals = computed(() => {
  const start = (currentPage.value - 1) * pageSize.value
  const slice = filteredAnimals.value.slice(start, start + pageSize.value)

  const placeholders = Array.from(
    { length: Math.max(0, pageSize.value - slice.length) },
    (_, i) => ({ isPlaceholder: true, animalId: "empty-" + i })
  )

  return [...slice, ...placeholders]
})

function nextPage() {
  if (currentPage.value < totalPages.value) currentPage.value++
}
function prevPage() {
  if (currentPage.value > 1) currentPage.value--
}

const members = ref([])
function addMember() {
  members.value.push({ userId: "", role: "" })
}
function removeMember(idx) {
  members.value.splice(idx, 1)
}

const existingDocuments = ref([])
const selectedFiles = ref([])
const isDragging = ref(false)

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

onMounted(async () => {
  const project = await projectStore.fetchProjectById(projectId)

  form.value = {
    projectCode: project.ProjectCode,
    title: project.Title,
    startDate: project.StartDate?.slice(0, 10),
    endDate: project.EndDate?.slice(0, 10),
    animalsPlanned: project.AnimalsPlanned,
    piUserId: project.PiUserId,
    proceduresUsed: project.ProceduresUsed,
    facilityId: project.FacilityId,
  }

  rowVersion.value = project.RowVersion

  members.value = project.ProjectMembers || []
  existingDocuments.value = project.Documents || []

  await projectMemberStore.fetchProjectMembers()
  await facilityStore.fetchFacilities()
  await researchGroupStore.fetchResearchGroups()

  await animalStore.fetchAnimals()
  animals.value = animalStore.animals || []

  const speciesList = animals.value
    .map(a => a.Species?.Name)
    .filter(Boolean)
  speciesOptions.value = [...new Set(speciesList)].sort()

  if (project.ProjectAnimals?.length) {
    selectedAnimals.value = project.ProjectAnimals.map(pa => pa.AnimalId)

    project.ProjectAnimals.forEach(pa => {
        roles.value[pa.AnimalId] = pa.RoleInProject
    })
  }

})

async function update() {
  try {
    const projectAnimals = selectedAnimals.value.map(id => ({
      animalId: id,
      fromDate: new Date().toISOString(),
      roleInProject: Number(roles.value[id] ?? 0)
    }))

    const payload = {
        ProjectId: projectId,
        ProjectCode: form.value.projectCode,
        Title: form.value.title,
        Description: "",
        Status: null,
        RiskLevel: null,
        StartDate: new Date(form.value.startDate).toISOString(),
        EndDate: new Date(form.value.endDate).toISOString(),
        AnimalsPlanned: Number(form.value.animalsPlanned ?? 0),
        PiUserId: Number(form.value.piUserId),
        ProceduresUsed: form.value.proceduresUsed,
        FacilityId: Number(form.value.facilityId),
        ProjectMembers: members.value.map(m => ({
            UserId: Number(m.userId),
            Role: Number(m.role)
        })),
        ProjectAnimals: projectAnimals
        }

    if (selectedFiles.value.length) {
      for (const file of selectedFiles.value) {
        await documentStore.uploadDocument(file, file.name.split(".")[0], 0, null, projectId)
      }
    }

    console.log("EditPorject:", payload)

    await projectStore.updateProject(projectId, payload)

    alert("✅ Projekt aktualisiert!")
    router.push("/projects")
  } catch (err) {
    console.error(err)
    alert("❌ Fehler beim Aktualisieren")
  }
}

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
}
.required { color: red; }

.scroll-hint {
  background: #f3f9ff;
  border-left: 4px solid #004264;
  color: #004264;
  font-size: 13px;
  padding: 6px 10px;
  border-radius: 4px;
  margin-bottom: 8px;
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
  margin-top: 10px;
}
.page-btn {
  background: white;
  border: 2px solid #004264;
  color: #004264;
  padding: 6px 12px;
  border-radius: 6px;
  cursor: pointer;
}
.page-btn:disabled {
  opacity: 0.5;
}

.filter-row {
  display: flex;
  align-items: center;
  gap: 10px;
}
.filter-select {
  border: 1px solid #004264;
  padding: 6px;
  border-radius: 6px;
}

.member-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}
.member-row {
  display: flex;
  gap: 8px;
}
.member-input {
  flex: 1;
  padding: 8px;
  border-radius: 6px;
  border: 1px solid #ccc;
}
.add-btn {
  margin-top: 6px;
  border: 2px solid #004264;
  padding: 6px 12px;
  color: #004264;
  border-radius: 4px;
  background: white;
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
  text-align: center;
}
.upload-card.dragging {
  background: #e6eef5;
}

.submit-btn {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 10px 20px;
  border-radius: 4px;
}
.submit-btn:hover {
  background: #004264;
  color: white;
}
.cancel-btn {
  background-color: white;
  color: #b00020;
  border: #b00020 2px solid;
  padding: 10px 20px;
  border-radius: 4px;
}
.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  grid-column: span 2;
}
</style>
