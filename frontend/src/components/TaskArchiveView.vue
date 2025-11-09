<template>
  <AppLayout>
    <PageHeaderCard
      title="Auftragshistorie"
      subtitle="Hier können Sie alle erledigten Aufträge einsehen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Auftragsübersicht', to: '/tasks' },
        { label: 'Auftragshistorie' }
      ]"
    />
    <div class="content card mx-auto">
      <div class="actions mb-3">
        <button class="exportdata btn" @click="exportTable">
          Tabelle exportieren
        </button>
      </div>

      <vue-good-table
        v-if="columns.length"
        :columns="columns"
        :rows="completedTasks"
        :search-options="{ enabled: true }"
        :pagination-options="{ enabled: true, perPage: 10 }"
        style-class="vgt-table striped bordered"
      >
        <template #table-row="props">
          <span v-if="props.column.field === 'isCompleted'">
            <template v-if="props.row.IsCompleted || props.row.isCompleted || props.row.isCompleted === true">
              <span class="badge done">✔ Erledigt</span>
              <small class="completed-meta">
                <br />
                <span v-if="props.row.CompletedBy">von <strong>{{ props.row.CompletedBy }}</strong></span>
                <span v-if="props.row.CompletedDate">
                  &nbsp;am {{ formatDateTime(props.row.CompletedDate) }}
                </span>
              </small>
            </template>
          </span>

          <span v-else-if="props.column.field === 'priority'">
            <span :class="'badge priority-' + props.row.priority">
              {{ getPriorityLabel(props.row.priority) }}
            </span>
          </span>

          <span v-else-if="props.column.field === 'Title'">
            <strong>{{ props.row.Title }}</strong>
          </span>

          <span v-else>
            <template v-if="/date|at/i.test(props.column.field)">
              {{ formatDateTime(props.row[props.column.field]) }}
            </template>
            <template v-else>
              {{ props.row[props.column.field] ?? '–' }}
            </template>
          </span>
        </template>
      </vue-good-table>

      <p v-else>⏳ Lade Daten...</p>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted } from "vue"
import AppLayout from "./AppLayout.vue"
import { useTaskStore } from "../stores/taskStore"
import { VueGoodTable } from "vue-good-table-next"
import "vue-good-table-next/dist/vue-good-table-next.css"
import { jsPDF } from "jspdf"
import autoTable from "jspdf-autotable"
import { formatDateTime } from "@/services/helpers"
import PageHeaderCard from "./PageHeaderCard.vue"

const taskStore = useTaskStore()
const completedTasks = ref([])
const columns = ref([])

const wanted = [
  { field: "Date", label: "Datum" },
  { field: "Title", label: "Titel" },
  { field: "DoneByDisplayName", label: "Erledigt von" },
  { field: "DateCompleted", label: "Erledigt am" },
  { field: "Facility", label: "Institut" },
  { field: "RoomName", label: "Raum" },
  { field: "AnimalId", label: "Tier-ID" },
  { field: "CreatedBy", label: "Erstellt von" },
  { field: "CreatedAt", label: "Erstellt am" },
  { field: "ModifiedBy", label: "Bearbeitet von" },
  { field: "ModifiedAt", label: "Bearbeitet am" }
]

onMounted(async () => {
  try {
    const raw = await taskStore.getTaskHistory()

    completedTasks.value = raw.items
      .filter(t => t && typeof t === "object")
      .map(t => {
        return {
          ...t,
          DoneByDisplayName: t.DoneByUser?.DisplayName  ?? "-",
          RoomName: t.Room?.Name ?? "-",
          Facility: t.Facility?.FacilityName ?? "-"
        }
      })

    columns.value = [
      ...wanted.map(k => ({ label: k.label, field: k.field })),
    ]

    console.log("✅ Task-Historie geladen:", completedTasks.value)
  } catch (err) {
    console.error("❌ Fehler beim Laden der Task-Historie:", err)
  }
})

function getPriorityLabel(priority) {
  switch (Number(priority)) {
    case 0: return "Niedrig"
    case 1: return "Mittel"
    case 2: return "Hoch"
    default: return "-"
  }
}

function exportTable() {
  const doc = new jsPDF()

  const exportCols = columns.value.filter(
    c => c.field !== "actions" && c.field !== "isCompleted"
  )

  const head = [exportCols.map(c => c.label)]
  const body = completedTasks.value.map(task =>
    exportCols.map(c => {
      const key = c.field
      const val = task[key]

      if (key.toLowerCase() === "priority") return getPriorityLabel(val)
      if (typeof val === "boolean") return val ? "Ja" : "Nein"

      if (key.toLowerCase().includes("date") || key.toLowerCase().includes("at")) {
        return val ? formatDateSafe(val) : "-"
      }
      return val ?? "-"
    })
  )

  autoTable(doc, {
    head,
    body,
    startY: 25,
    styles: { fontSize: 8 },
    headStyles: { fillColor: [0, 66, 100] },
    didDrawPage: (dataArg) => {
      doc.setFontSize(16)
      doc.setTextColor(0, 66, 100)
      doc.text("Aufgabenarchiv", dataArg.settings.margin.left, 15)
      doc.setFontSize(10)
      doc.setTextColor(100)
      const dateStr = new Date().toLocaleDateString("de-DE")
      doc.text(`Erstellt am: ${dateStr}`, dataArg.settings.margin.left + 120, 15)
    }
  })

  doc.save("tasks_archive.pdf")
}

function formatDateSafe(v) {
  const d = new Date(v)
  if (isNaN(d)) return "-"
  return d.toLocaleString("de-DE", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    hour: "2-digit",
    minute: "2-digit"
  })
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

.actions {
  display: flex;
  justify-content: flex-end;
  margin-bottom: 15px;
}

.exportdata {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
  transition: all 0.2s ease;
}

.exportdata:hover {
  background-color: #004264;
  color: white;
}

.badge {
  padding: 4px 8px;
  border-radius: 6px;
  font-size: 12px;
  font-weight: 600;
  color: #fff;
}

.badge.done { background-color: #2e7d32; }
.badge.open { background-color: #c62828; }

.priority-0 { background-color: #9ccc65; }
.priority-1 { background-color: #ffeb3b; color: #333; }
.priority-2 { background-color: #fb8c00; }
</style>
