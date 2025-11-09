<template>
  <AppLayout>
    <PageHeaderCard
      title="Tierbehandlung innerhalb eines Projekts/Versuchs"
      subtitle="Tierbehandlungen ansehen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Behandlungen', to: '/treatments' },
        { label: 'Tierbehandlung innerhalb eines Projekts/Versuchs' }
      ]"
    />
    <div class="content card mx-auto">
      <div class="actions mb-3">
        <button class="addtreatment btn" @click="createTreatmentIntern">Behandlung hinzufügen</button>
      </div>

      <div class="card">
        <!-- <vue-good-table
          v-if="treatmentStore.treatments.length"
          :columns="columns"
          :rows="treatmentStore.treatments"
          :search-options="{ enabled: true }"
        >
          <template #table-row="props">
            <span v-if="props.column.field === 'actions'">
              <button class="details-btn" @click.stop="openEntryDetails(props.row)">Details ansehen</button>
              <button class="edit-btn" @click.stop="editEntry(props.row)">Bearbeiten</button>
              <button class="delete-btn" @click.stop="deleteEntry(props.row)">Eintrag löschen</button>
            </span>

            <span v-else>
              {{ props.row[props.column.field] }}
            </span>
          </template>
        </vue-good-table>

        <p v-else>Keine Behandlungen gefunden.</p> -->
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import { ref, onMounted } from "vue"
import { useTreatmentStore } from "../stores/treatmentStore"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"
import { useRouter } from "vue-router"

const router = useRouter()

const treatmentStore = useTreatmentStore()
const columns = ref([])

async function loadData() {
  await treatmentStore.fetchTreatments()

  const sample = treatmentStore.treatments[0] || {}
  columns.value = Object.keys(sample).map(k => ({
    label: k.replace(/([A-Z])/g, " $1").replace(/^./, s => s.toUpperCase()),
    field: k
  }))

  columns.value.push({ label: "Aktionen", field: "actions" })
}

async function deleteEntry(row) {
  const id = row.treatmentId || row.TreatmentId || row.id

  if (!id) {
    console.warn("⚠ Kein gültiger ID gefunden für:", row)
    return
  }

  if (!confirm("Behandlung wirklich löschen?")) return

  try {
    await treatmentStore.deleteTreatment(id)
    console.log("✅ Behandlung erfolgreich gelöscht")
    await treatmentStore.fetchTreatments()
  } catch (err) {
    console.error("❌ Fehler beim Löschen der Behandlung:", err)
  }
}

async function createTreatmentIntern() {
  router.push({ name: "CreateTreatmentInternView" })
}

onMounted(loadData)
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

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}

.addtreatment,
.deleteselectedtreatments,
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
  box-shadow: 0px 8px 16px 0px rgba(0,0,0,0.2);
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
</style>
