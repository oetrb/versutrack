<template>
  <AppLayout>
    <PageHeaderCard
      title="Tier bearbeiten"
      subtitle="Tierdaten bearbeiten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Tierübersicht', to: '/animals' },
        { label: 'Tier bearbeiten' }
      ]"
    />
    <div class="content card mx-auto">
      <h3 class="form-title">Tier bearbeiten</h3>

      <form class="animal-form" @submit.prevent="updateAnimal">
        <div class="form-group">
          <label for="animalNumber">Tiernummer <span class="required">*</span></label>
          <input id="animalNumber" v-model="form.animalNumber" type="text" placeholder="z.B. M001" required />
        </div>

        <div class="form-group">
          <label for="sex">Geschlecht <span class="required">*</span></label>
          <select id="sex" v-model="form.sex" required>
            <option :value="null" disabled>Bitte wählen...</option>
            <option :value="0">Unbekannt</option>
            <option :value="1">Männlich</option>
            <option :value="2">Weiblich</option>
          </select>
        </div>

        <div class="form-group">
          <label for="status">Status</label>
          <select id="status" v-model="form.status">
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
          <select id="healthStatus" v-model="form.healthStatus">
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
          <input id="birthDate" v-model="form.birthDate" type="datetime" />
        </div>

        <div class="form-group">
          <label for="entryDate">Eingangsdatum</label>
          <input id="entryDate" v-model="form.entryDate" type="datetime" />
        </div>

        <div class="form-group">
          <label for="exitDate">Ausgangsdatum</label>
          <input id="exitDate" v-model="form.exitDate" type="datetime" />
        </div>

        <div class="form-group">
          <label for="motherId">Mutter</label>
          <select id="motherId" v-model.number="form.motherId">
            <option :value="null">Keine</option>
            <option v-for="a in animalStore.animals" :key="'m-' + a.AnimalId" :value="a.AnimalId">
              {{ a.AnimalNumber || 'Unbekannt' }} - {{ formatSex(a.Sex) }} (ID: {{ a.AnimalId }})
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="fatherId">Vater</label>
          <select id="fatherId" v-model.number="form.fatherId">
            <option :value="null">Keine</option>
            <option v-for="a in animalStore.animals" :key="'f-' + a.AnimalId" :value="a.AnimalId">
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
            <option :value="null">— Bitte wählen —</option>
            <option v-for="l in lineStore.lines" :key="l.LineId" :value="l.LineId">
              {{ l.Name || `Linie #${l.LineId}` }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="cageId">Käfig</label>
          <select id="cageId" v-model.number="form.cageId">
            <option :value="null">— Bitte wählen —</option>
            <option v-for="c in cageStore.cages" :key="c.CageId" :value="c.CageId">
              {{ c.CageNumber || `Käfig #${c.CageId}` }} - {{ c.Type || "—" }} (Raum: {{ c.Room?.RoomNumber || "—" }})
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="speciesId">Spezies</label>
          <select id="speciesId" v-model.number="form.speciesId">
            <option :value="null">— Bitte wählen —</option>
            <option v-for="s in speciesStore.species" :key="s.SpeciesId" :value="s.SpeciesId">
              {{ s.Name }}
            </option>
          </select>
        </div>

        <div class="form-group">
          <label for="strainId">Stamm</label>
          <select id="strainId" v-model.number="form.strainId">
            <option :value="null">— Bitte wählen —</option>
            <option v-for="st in strainStore.strains" :key="st.StrainId" :value="st.StrainId">
              {{ st.Name }}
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
          <button type="submit" class="submit-btn">💾 Speichern</button>
          <button type="button" class="cancel-btn" @click="cancelEdit">❌ Abbrechen</button>
        </div>
      </form>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted } from "vue"
import { useRoute, useRouter } from "vue-router"

import { useAnimalStore } from "../stores/animalStore"
import { useCageStore } from "../stores/cageStore"
import { useSpeciesStore } from "../stores/speciesStore"
import { useStrainStore } from "../stores/strainStore"
import { useLineStore } from "../stores/lineStore"
import { useApprovalStore } from "../stores/approvalStore"

import { formatSex } from "../services/helpers"
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"

const route = useRoute()
const router = useRouter()

const animalStore = useAnimalStore()
const cageStore = useCageStore()
const speciesStore = useSpeciesStore()
const strainStore = useStrainStore()
const lineStore = useLineStore()
const approvalStore = useApprovalStore()


const form = ref({
  animalId: null,
  animalNumber: "",
  sex: null,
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
  lineId: null,
  approvalId: null,
  motherId: null,
  fatherId: null,
  rowVersion: null
})

onMounted(async () => {
  const id = route.params.id

  await Promise.all([
    cageStore.fetchCages(),
    speciesStore.fetchSpecies(),
    strainStore.fetchStrains(),
    lineStore.fetchLines(),
    animalStore.fetchAnimals(),
    approvalStore.fetchApprovals()
  ])

  const animal = animalStore.animals.find(a => a.AnimalId == id)
  console.log(animal)

  if (animal) {
    form.value = {
      ...form.value,
      animalId: animal.AnimalId,
      animalNumber: animal.AnimalNumber,
      genotype: animal.Genotype,
      origin: animal.Origin,
      generation: animal.Generation,
      comment: animal.Comment,
      cageId: animal.Cage?.CageId || null,
      speciesId: animal.SpeciesId,
      strainId: animal.StrainId,
      lineId: animal.LineId || null,
      approvalId: animal.ApprovalId,
      motherId: animal.MotherId || null,
      fatherId: animal.FatherId || null,
      exitDate: animal.ExitDate || "",
      rowVersion: animal.RowVersion,

      sex: (() => {
        const s = animal.Sex
        if (s === "U" || s === "Unknown" || s === 0) return 0
        if (s === "M" || s === "Male" || s === 1) return 1
        if (s === "F" || s === "Female" || s === 2) return 2
        return null
      })(),

      healthStatus: (() => {
        const h = animal.HealthStatus
        const map = { Unknown: 0, Healthy: 1, Sick: 2, Critical: 3 }
        return map[h] ?? (Number.isInteger(h) ? h : null)
      })(),

      status: (() => {
        const s = animal.Status
        const map = {
          Alive: 0,
          Dead: 1,
          Transferred: 2,
          Quarantined: 3,
          Breeding: 4,
          OnStudy: 5,
          Archived: 6
        }
        return map[s] ?? (Number.isInteger(s) ? s : null)
      })(),

      birthDate: animal.BirthDate || "",
      entryDate: animal.EntryDate || ""
    }
  }
})

async function updateAnimal() {
  try {
    const payload = {
      ...form.value,
      birthDate: form.value.birthDate ? new Date(form.birthDate + "T00:00:00").toISOString() : null,
      entryDate: form.value.entryDate ? new Date(form.entryDate + "T00:00:00").toISOString() : null,
      exitDate: form.value.exitDate ? new Date(form.exitDate + "T00:00:00").toISOString() : null
    }

    console.log("📦 Payload sent to API:", payload)

    const updated = await animalStore.updateAnimal(form.value.animalId, payload)
    form.value.rowVersion = updated.rowVersion
    alert("Tier erfolgreich aktualisiert")
    router.push({ name: "AnimalView" })
  } catch (err) {
    if (err.response?.status === 400) {
      console.error("BadRequest - Payload:", err.response.data)
      alert("Ungültige Daten – bitte Eingaben prüfen")
    } else if (err.response?.status === 409) {
      alert("Parallel geändert, bitte neu laden.")
    } else {
      console.error("Fehler beim Update:", err)
      alert("Fehler beim Update.")
    }
  }
}

function cancelEdit() {
  router.push({ name: "AnimalView" })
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
  border-radius: 6px;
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
