<template>
  <AppLayout>
    <PageHeaderCard
      title="Tier anlegen"
      subtitle="Neues Tier zur Datenbank hinzufügen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Tierverwaltung', to: '/animals' },
        { label: 'Tier anlegen' }
      ]"
    />

    <div class="content card mx-auto">
      <h3 class="form-title">Neues Tier anlegen</h3>

      <form class="animal-form" @submit.prevent="submitForm">
        
        <div class="form-group">
          <label for="animalNumber">Tiernummer <span class="required">*</span></label>
          <input id="animalNumber" v-model="form.animalNumber" type="text" placeholder="z.B. M001" required />
        </div>

        <div class="form-group">
          <label for="sex">Geschlecht <span class="required">*</span></label>
          <select id="sex" v-model.number="form.sex" required>
            <option :value="0">Unbekannt</option>
            <option :value="1">Männlich</option>
            <option :value="2">Weiblich</option>
          </select>
        </div>

        <div class="form-group">
          <label for="status">Status</label>
          <select id="status" v-model.number="form.status">
            <option :value="null">Bitte wählen...</option>
            <option :value="0">Lebend</option>
            <option :value="1">Tot</option>
            <option :value="2">Zucht</option>
            <option :value="3">Haltung</option>
            <option :value="4">Versuch</option>
            <option :value="5">Sentinel</option>
          </select>
        </div>

        <div class="form-group">
          <label for="healthStatus">Zustand</label>
          <select id="healthStatus" v-model.number="form.healthStatus">
            <option :value="null">Bitte wählen...</option>
            <option :value="0">Infiziert</option>
            <option :value="1">Ex krank</option>
            <option :value="2">Ex gestorben</option>
            <option :value="3">Ex Überzählig</option>
            <option :value="4">Abgabe</option>
          </select>
        </div>

        <div class="form-group">
          <label for="birthDate">Geburtsdatum</label>
          <input id="birthDate" v-model="form.birthDate" type="date" />
        </div>

        <div class="form-group">
          <label for="entryDate">Eingangsdatum</label>
          <input id="entryDate" v-model="form.entryDate" type="date" />
        </div>

        <div class="form-group">
          <label for="exitDate">Ausgangsdatum</label>
          <input id="exitDate" v-model="form.exitDate" type="date" />
        </div>

        <div class="form-group">
          <label for="motherId">Mutter</label>
          <select id="motherId" v-model.number="form.motherId">
            <option :value="null">Keine</option>
            <option v-for="a in animalStore.animals.filter(a => a.Sex === 2)" :key="a.AnimalId" :value="a.AnimalId">
              {{ a.AnimalNumber || 'Unbekannt' }} - {{ formatSex(a.Sex) }} (ID: {{ a.AnimalId }})
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="fatherId">Vater</label>
          <select id="fatherId" v-model.number="form.fatherId">
            <option :value="null">Keine</option>
            <option v-for="a in animalStore.animals.filter(a => a.Sex === 1)" :key="'f-' + a.AnimalId" :value="a.AnimalId">
              {{ a.AnimalNumber || 'Unbekannt' }} - {{ formatSex(a.Sex) }} (ID: {{ a.AnimalId }})
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="genotype">Genotyp</label>
          <input id="genotype" v-model="form.genotype" type="text" placeholder="z.B. WT/KO" />
        </div>

        <div class="form-group">
          <label for="origin">Herkunft</label>
          <input id="origin" v-model="form.origin" type="text" placeholder="z.B. intern / extern" />
        </div>

        <div class="form-group">
          <label for="generation">Generation</label>
          <input id="generation" v-model="form.generation" type="text" placeholder="z.B. F1, F2 ..." />
        </div>

        <div class="form-group">
          <label for="lineId">Linie</label>
          <select id="lineId" v-model.number="form.lineId">
            <option :value="null">Bitte wählen...</option>
            <option
              v-for="l in lineStore.lines"
              :key="l.LineId"
              :value="l.LineId"
            >
              {{ l.Name || `Linie #${l.LineId}` }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="cageId">Käfig</label>
          <select id="cageId" v-model.number="form.cageId">
            <option :value="null">Bitte wählen...</option>
            <option
              v-for="c in cageStore.cages"
              :key="c.CageId"
              :value="c.CageId"
            >
              {{ c.CageNumber || `Käfig #${c.CageId}` }} - {{ c.Type || "—" }} (Raum: {{ c.Room?.RoomNumber || "—" }})
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="speciesId">Spezies</label>
          <select id="speciesId" v-model.number="form.speciesId">
            <option :value="null">Bitte wählen...</option>
            <option
              v-for="s in speciesStore.species"
              :key="s.SpeciesId"
              :value="s.SpeciesId"
            >
              {{ s.Name || `Spezies #${s.SpeciesId}` }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="strainId">Stamm</label>
          <select id="strainId" v-model.number="form.strainId">
            <option :value="null">Bitte wählen...</option>
            <option
              v-for="st in strainStore.strains"
              :key="st.StrainId"
              :value="st.StrainId"
            >
              {{ st.Name || `Stamm #${st.StrainId}` }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="approvalId">Genehmigungsnummer</label>
          <select id="approvalId" v-model.number="form.approvalId">
            <option :value="null">Bitte wählen...</option>
            <option
              v-for="a in approvalStore.approvals"
              :key="a.ApprovalId"
              :value="a.ApprovalId"
            >
              {{ a.ApprovalNumber || `Genehmigung #${a.ApprovalId}` }}
            </option>
          </select>
        </div>


        <div class="form-group span-2">
          <label for="comment">Kommentar</label>
          <textarea id="comment" v-model="form.comment" placeholder="zusätzliche Informationen..."></textarea>
        </div>

        <div class="form-actions span-2">
          <button type="submit" class="submit-btn">Tier speichern</button>
          <button type="button" class="cancel-btn" @click="cancel">Abbrechen</button>
        </div>
      </form>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted } from "vue"
import { useRouter } from "vue-router"

import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"

import { useAnimalStore } from "../stores/animalStore"
import { useCageStore } from "../stores/cageStore"
import { useStrainStore } from "../stores/strainStore"
import { useSpeciesStore } from "../stores/speciesStore"
import { useApprovalStore } from "../stores/approvalStore"
import { useLineStore } from "../stores/lineStore"

import { formatSex } from "../services/helpers"

const router = useRouter()

const animalStore = useAnimalStore()
const cageStore = useCageStore()
const strainStore = useStrainStore()
const speciesStore = useSpeciesStore()
const approvalStore = useApprovalStore()
const lineStore = useLineStore()


const form = ref({
  animalNumber: "",
  sex: 0,
  birthDate: "",
  entryDate: "",
  exitDate: "",
  genotype: "",
  status: null,
  healthStatus: null,
  comment: "",
  origin: "",
  generation: "",
  cageId: null,
  speciesId: null,
  strainId: null,
  approvalId: null,
  lineId: null,
  motherId: null,
  fatherId: null
})

onMounted(async () => {
  await Promise.all([
    animalStore.fetchAnimals(),
    cageStore.fetchCages(),
    strainStore.fetchStrains(),
    speciesStore.fetchSpecies(),
    approvalStore.fetchApprovals(),
    lineStore.fetchLines()
  ])
})


function normalizePayload(form) {
  const payload = {
    AnimalNumber: form.animalNumber?.trim() || null,
    Sex: form.sex !== null && form.sex !== undefined ? Number(form.sex) : "0",
    Status: form.status !== null && form.status !== undefined ? String(form.status) : "0",
    HealthStatus: form.healthStatus !== null && form.healthStatus !== undefined ? String(form.healthStatus) : "0",

    BirthDate: form.birthDate ? new Date(form.birthDate + "T00:00:00").toISOString() : null,
    EntryDate: form.entryDate ? new Date(form.entryDate + "T00:00:00").toISOString() : null,
    ExitDate: form.exitDate ? new Date(form.exitDate + "T00:00:00").toISOString() : null,

    Genotype: form.genotype?.trim() || null,
    Origin: form.origin?.trim() || null,
    Generation: form.generation?.trim() || null,
    Comment: form.comment?.trim() || null,

    CageId: Number.isInteger(form.cageId) && form.cageId >= 0 ? form.cageId : null,
    SpeciesId: Number.isInteger(form.speciesId) && form.speciesId >= 0 ? form.speciesId : null,
    StrainId: Number.isInteger(form.strainId) && form.strainId >= 0 ? form.strainId : null,
    LineId: Number.isInteger(form.lineId) && form.lineId >= 0 ? form.lineId : null,
    ApprovalId: Number.isInteger(form.approvalId) && form.approvalId >= 0 ? form.approvalId : null,

    MotherId: form.motherId || null,
    FatherId: form.fatherId || null
  }

  Object.keys(payload).forEach(k => {
    if (payload[k] === "" || payload[k] === undefined) payload[k] = null
  })

  console.log("🐭 Final Payload → Backend:", payload)
  return payload
}


async function submitForm() {
  try {
    const payload = normalizePayload(form.value)

    if (!payload.AnimalNumber) {
      alert("❗ Tiernummer ist erforderlich.")
      return
    }

    console.log("👉 Backend Payload:", payload)

    await animalStore.addAnimal(payload)
    alert("✅ Tier erfolgreich angelegt.")
    router.push("/animals")
  } catch (err) {
    console.error("❌ Fehler beim Anlegen:", err.response?.data || err)

    const errors = err.response?.data?.Errors
    if (errors && typeof errors === "object") {
      const messages = Object.entries(errors)
        .map(([field, msgs]) => `${field}: ${msgs.join(", ")}`)
        .join("\n")
      alert("❌ Validierungsfehler:\n" + messages)
      return
    }

    const data = err.response?.data
    if (typeof data === "string" && data.includes("AnimalNumber")) {
      alert("❌ Tiernummer existiert bereits. Bitte eindeutige Nummer verwenden.")
      return
    }

    alert("❌ Fehler beim Speichern des Tiers.")
  }
}


function cancel() {
  router.push("/animals")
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
.form-title {
  margin-bottom: 20px;
  color: #004264;
}
.animal-form {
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
textarea {
  resize: vertical;
}
.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}
.form-actions.span-2 {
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
</style>
