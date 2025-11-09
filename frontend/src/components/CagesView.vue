<template>
  <AppLayout>

    <PageHeaderCard
      title="Käfigübersicht"
      subtitle="Hier können Sie alle Käfige einsehen und verwalten."
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Käfigübersicht' }
      ]"
    />

    <div class="content card mx-auto">
      <div class="actions mb-3">
        <button class="addcage btn">Käfig hinzufügen</button>
      </div>

      <div class="card">
        <vue-good-table
          v-if="cageStore.cages.length"
          :columns="columns"
          :rows="cageStore.cages"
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
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import { ref, onMounted } from "vue"
import { useCageStore } from "../stores/cageStore"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"

const cageStore = useCageStore()
const columns = ref([])

async function loadData() {
  await cageStore.fetchCages()

  const first = cageStore.cages[0]
  if (!first) return

  columns.value = Object.keys(first).map(k => ({
    label: k.replace(/([A-Z])/g, " $1").replace(/^./, s => s.toUpperCase()),
    field: k
  }))
  columns.value.push({ label: "Aktionen", field: "actions" })
}

async function deleteEntry(row) {
  const id = row.CageId || row.cageId || row.Id || row.id

  if (!id) {
    console.error("⚠️ Keine ID gefunden für diesen Käfig:", row)
    return
  }

  try {
    await cageStore.deleteCage(id)
    console.log("✅ Käfig erfolgreich gelöscht")
    await cageStore.fetchCages()
  } catch (err) {
    console.error("❌ Fehler beim Löschen des Käfigs:", err)
  }
}

function openEntryDetails(row) {
  console.log("📋 Details:", row)
}

function editEntry(row) {
  console.log("✏️ Edit:", row)
}

onMounted(loadData)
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
  gap: 10px;
}

.addcage,
.deleteselectedcages,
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
</style>
