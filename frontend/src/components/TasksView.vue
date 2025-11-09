<template>
  <AppLayout>
    <PageHeaderCard
      title="Auftragsübersicht"
      subtitle="Hier können Sie alle Aufträge einsehen und verwalten"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Auftragsübersicht' }
      ]"
    />
    <div class="content card mx-auto">
      <div class="actions mb-3">
        <div class="left-actions">
          <button class="taskarchive btn" @click="showtaskarchive">Auftragshistorie</button>
        </div>
        <div class="right-actions">
          <button class="addtask btn" @click="createTask">Auftrag hinzufügen</button>
          <button class="exportdata btn" @click="exportTable">Gesamten Kalender exportieren</button>
        </div>
      </div>

      <div class="mini-calendar card">
        <div class="calendar-header">
          <button @click="prevMonth" class="nav-btn"><ChevronLeft size="20" /></button>
          <span>{{ monthYear }}</span>
          <button @click="nextMonth" class="nav-btn"><ChevronRight size="20" /></button>

          <button class="today-btn" @click="goToToday">Heute</button>
        </div>


        <div class="calendar-weekdays">
          <div v-for="day in weekDays" :key="day" class="weekday">{{ day }}</div>
        </div>

        <div class="calendar-grid">
          <div v-for="(_, idx) in firstDayOffset" :key="'e'+idx" class="day empty"></div>
          <div
            v-for="day in daysInMonth"
            :key="day.dateStr"
            class="day"
            :class="{ selected: selectedDate === day.dateStr, today: todayStr === day.dateStr }"
            @click="selectDay(day.dateStr)"
          >
            <span class="day-number">{{ day.day }}</span>
            <span v-if="day.count > 0" class="badge">{{ day.count }}</span>

            <div v-if="day.count > 0" class="priority-badges">
              <span v-if="day.priorityCounts[0] > 0" class="priority-dot priority-0">{{ day.priorityCounts[0] }}</span>
              <span v-if="day.priorityCounts[1] > 0" class="priority-dot priority-1">{{ day.priorityCounts[1] }}</span>
              <span v-if="day.priorityCounts[2] > 0" class="priority-dot priority-2">{{ day.priorityCounts[2] }}</span>
            </div>
          </div>
        </div>
      </div>

      <div class="tasks card mt-4">
        <div class="tasks-header">
          <h3 class="tasks-title">Aufträge für den {{ formattedSelectedDate }}</h3>
          <button class="exporttodaysdata btn" @click="exportTodaysTasks" :disabled="!filteredTasks.length">
            Aufträge des heutigen Tages exportieren
          </button>
        </div>

        <div class="task-filters" v-if="selectedTasks.length">
          <input v-model="searchText" placeholder="Nach Titel suchen..." class="filter-input" />
          <select v-model="filters.status" class="filter-select">
            <option value="all">Alle</option>
            <option value="done">Erledigt</option>
            <option value="open">Offen</option>
          </select>

          <select v-if="uniqueSpecies.length" v-model="filters.species" class="filter-select">
            <option value="">Alle Tierarten</option>
            <option v-for="s in uniqueSpecies" :key="s" :value="s">{{ s }}</option>
          </select>

          <select v-if="uniqueRooms.length" v-model="filters.room" class="filter-select">
            <option value="">Alle Räume</option>
            <option v-for="r in uniqueRooms" :key="r" :value="r">{{ r }}</option>
          </select>

          <select v-if="uniqueInstitutes.length" v-model="filters.institute" class="filter-select">
            <option value="">Alle Institute</option>
            <option v-for="i in uniqueInstitutes" :key="i" :value="i">{{ i }}</option>
          </select>
        </div>

        <ul v-if="filteredTasks.length" class="task-list">
          <li
            v-for="task in filteredTasks"
            :key="task.WorkTaskId"
            class="task-item"
            :class="{ done: task.IsCompleted }"
          >
            <div class="taskdetails">
              <div class="taskheader">
                <input type="checkbox" :checked="task.IsCompleted" @change="updateStatus(task)" />
                <span class="tasktitle">{{ task.Title }}</span>
                <span class="taskpriority" :class="'priority-' + Number(task.Priority)">
                  [Priorität: {{ formatPriority(task.Priority) }}]
                </span>
              </div>

              <span v-if="task.Description" class="taskdescription">
                Detailbeschreibung: {{ task.Description }}
              </span>

              <div class="taskinfo">
                <span><strong>Datum:</strong> {{ formatDateTime(task.Date) }}</span>
                <span class="status-cell">
                  <strong>Status:</strong>
                  <template v-if="task.IsCompleted">
                    <CheckCircle color="green" size="16" /> <span style="color:green;">Erledigt</span>
                  </template>
                  <template v-else>
                    <XCircle color="red" size="16" /> <span style="color:red;">Offen</span>
                  </template>
                </span>
                <span><strong>Erledigt am:</strong> {{ formatDateTime(task.DateCompleted) }}</span>
              </div>

              <div class="taskmeta">
                <span><strong>Tier-ID:</strong> {{ task.AnimalId ?? '-' }}</span>
                <span><strong>Tierspezies:</strong> {{ task.Animal?.Species?.Name ?? '-' }}</span>
                <span><strong>Raum:</strong> {{ task.Room?.Name ?? '-' }}</span>
                <span><strong>Institut:</strong> {{ task.Facility?.FacilityName ?? '-' }}</span>
                <span><strong>Projekt:</strong> {{ task.Project?.ProjectCode }} - {{ task.Project?.Title }}</span>
              </div>

              <div class="taskmeta">
                <span><strong>Erstellt am:</strong> {{ formatDateTime(task.CreatedAt) }}</span>
                <span><strong>Erstellt von:</strong> {{ task.CreatedBy ?? '-' }}</span>
              </div>

              <div class="taskmeta" v-if="task.ModifiedAt || task.ModifiedBy">
                <span v-if="task.ModifiedAt"><strong>Geändert am:</strong> {{ formatDateTime(task.ModifiedAt) }}</span>
                <span v-if="task.ModifiedBy"><strong>Geändert von:</strong> {{ task.ModifiedBy }}</span>
              </div>

              <div class="taskactions">
                <button class="deletetask btn" @click="deleteTask(task.WorkTaskId, task.Title)" :disabled="task.IsCompleted">
                  Auftrag löschen
                </button>
                <button class="edittask btn" @click="editTask(task.WorkTaskId)" :disabled="task.IsCompleted">
                  Auftrag bearbeiten
                </button>
              </div>
            </div>
          </li>
        </ul>

        <p v-else class="no-tasks">Keine Aufträge für den {{ formattedSelectedDate }}</p>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import { useTaskStore } from "../stores/taskStore"
import { formatDateTime, formatPriority } from "@/services/helpers"

import { ref, computed, onMounted, watch } from "vue"
import { useRouter } from "vue-router"
import { jsPDF } from "jspdf"
import autoTable from "jspdf-autotable"
import { ChevronLeft, ChevronRight } from "lucide-vue-next"
import { CheckCircle, XCircle } from "lucide-vue-next"


const taskStore = useTaskStore()
const router = useRouter()
const searchText = ref("")
const filters = ref({ search: "", status: "all", species: "", room: "", institute: "" })
const today = new Date()
const todayStr = ymd(today)
const currentMonth = ref(today.getMonth())
const currentYear = ref(today.getFullYear())
const selectedDate = ref(todayStr)
const weekDays = ["Montag","Dienstag","Mittwoch","Donnerstag","Freitag","Samstag","Sonntag"]

let searchTimeout
watch(searchText,(val)=>{clearTimeout(searchTimeout);searchTimeout=setTimeout(()=>filters.value.search=val,300)})

function ymd(d){return `${d.getFullYear()}-${String(d.getMonth()+1).padStart(2,"0")}-${String(d.getDate()).padStart(2,"0")}`}

onMounted(async () => {
  const { start, end } = getMonthRange(currentYear.value, currentMonth.value)
  await taskStore.fetchTasksByRange(start, end)
})

watch([currentMonth, currentYear], async () => {
  await fetchTasksForCurrentMonth()
})

async function fetchTasksForCurrentMonth() {
  const { start, end } = getMonthRange(currentYear.value, currentMonth.value)
  await taskStore.fetchTasksByRange(start, end)
}

function getMonthRange(year, month) {
  const lastDay = new Date(year, month + 1, 0).getDate()
  const start = `${year}-${String(month + 1).padStart(2, "0")}-01`
  const end = `${year}-${String(month + 1).padStart(2, "0")}-${String(lastDay).padStart(2, "0")}`
  return { start, end }
}

const groupedByDate=computed(()=>{
  const map=new Map()
  for(const t of taskStore.tasks){
    const key=(t.Date||"").slice(0,10)
    if(!key) continue
    if(!map.has(key)) map.set(key,[])
    map.get(key).push(t)
  }
  return map
})

function goToToday() {
  const now = new Date()
  currentYear.value = now.getFullYear()
  currentMonth.value = now.getMonth()
  selectedDate.value = ymd(now)
}

const selectedTasks=computed(()=>groupedByDate.value.get(selectedDate.value)||[])
const filteredTasks=computed(()=>{
  const f=filters.value
  return selectedTasks.value.filter(t=>{
    if(f.status==="done"&&!t.IsCompleted) return false
    if(f.status==="open"&&t.IsCompleted) return false
    if(f.search && !(t.Title||"").toLowerCase().includes(f.search.toLowerCase())) return false
    if(f.species && t.Animal?.Species?.Name!==f.species) return false
    if(f.room && t.Room?.Name!==f.room) return false
    if(f.institute && t.Facility?.FacilityName!==f.institute) return false
    return true
  })
})

const uniqueSpecies=computed(()=>[...new Set(selectedTasks.value.map(t=>t.Animal?.Species?.Name).filter(Boolean))])
const uniqueRooms=computed(()=>[...new Set(selectedTasks.value.map(t=>t.Room?.Name).filter(Boolean))])
const uniqueInstitutes=computed(()=>[...new Set(selectedTasks.value.map(t=>t.Facility?.FacilityName).filter(Boolean))])

const daysInMonth=computed(()=>{
  const days=[]
  const d=new Date(currentYear.value,currentMonth.value,1)
  const e=new Date(currentYear.value,currentMonth.value+1,0)
  while(d<=e){
    const key=ymd(d)
    const list=groupedByDate.value.get(key)
    if(!list){days.push({day:d.getDate(),dateStr:key,count:0,priorityCounts:{}})}
    else{
      const pCount = { 0: 0, 1: 0, 2: 0 }
      for (const t of list) {
        const p = Number(t.Priority)
        if (p === 0 || p === 1 || p === 2) pCount[p]++
      }
      days.push({day:d.getDate(),dateStr:key,count:list.length,priorityCounts:pCount})
    }
    d.setDate(d.getDate()+1)
  }
  return days
})

const monthYear=computed(()=>new Date(currentYear.value,currentMonth.value).toLocaleString("de-DE",{month:"long",year:"numeric"}))
const firstDayOffset=computed(()=>((new Date(currentYear.value,currentMonth.value,1).getDay()+6)%7))
const formattedSelectedDate=computed(()=>{
  if(!selectedDate.value)return""
  const [y,m,d]=selectedDate.value.split("-")
  return `${d}.${m}.${y}`
})

const selectDay=d=>selectedDate.value=d
const prevMonth=()=>{if(currentMonth.value===0){currentMonth.value=11;currentYear.value--}else currentMonth.value--}
const nextMonth=()=>{if(currentMonth.value===11){currentMonth.value=0;currentYear.value++}else currentMonth.value++}

function createTask(){router.push({name:"CreateTaskView"})}
function editTask(id){router.push({name:"EditTaskView",params:{id}})}
function showtaskarchive(){router.push({name:"TaskArchiveView"})}

async function deleteTask(id,title){
  if(!confirm(`"${title}" löschen?`))
  return;
await taskStore.deleteTask(id)
}

async function updateStatus(task){
  try{
    await taskStore.updateStatusTask(task.WorkTaskId)
  } catch {
    alert("Fehler beim Aktualisieren der Aufgabe.")
  }
}

function exportTable(){
  const doc = new jsPDF({ orientation: "landscape" })
  
  autoTable(doc,{
    head: [[
      "Priorität", "Datum", "Titel", "Status", "Erledigt von", "Erledigt am",
      "Institut", "Raumnummer", "Tier-ID", "Erstellt von",
      "Erstellt am", "Bearbeitet von", "Bearbeitet am"
    ]],
    body:taskStore.tasks.map(t=>[
      formatPriority(t.Priority),
      formatDateTime(t.Date),
      t.Title,
      t.IsCompleted ? "Erledigt" : "Offen",
      t.DoneByUser?.DisplayName || "-",
      formatDateTime(t.DateCompleted),
      t.Facility?.FacilityName || "-",
      t.Room?.Name || "-",
      t.AnimalId || "-",
      t.CreatedBy || "-",
      formatDateTime(t.CreatedAt),
      t.ModifiedBy || "-",
      formatDateTime(t.ModifiedAt)
    ]),
    startY:20,styles:{fontSize:8},headStyles:{fillColor:[0,66,100]}
  })
  doc.save("tasks.pdf")
}

function exportTodaysTasks() {
  const doc = new jsPDF({ orientation: "landscape" })

  autoTable(doc, {
    head: [[
      "Priorität", "Datum", "Titel", "Status", "Erledigt von", "Erledigt am",
      "Institut", "Raumnummer", "Tier-ID", "Erstellt von",
      "Erstellt am", "Bearbeitet von", "Bearbeitet am"
    ]],
    body: filteredTasks.value.map(t => [
      formatPriority(t.Priority),
      formatDateTime(t.Date),
      t.Title,
      t.IsCompleted ? "Erledigt" : "Offen",
      t.DoneByUser?.DisplayName || "-",
      formatDateTime(t.DateCompleted),
      t.Facility?.FacilityName || "-",
      t.Room?.Name || "-",
      t.AnimalId || "-",
      t.CreatedBy || "-",
      formatDateTime(t.CreatedAt),
      t.ModifiedBy || "-",
      formatDateTime(t.ModifiedAt)
    ]),
    startY: 20,
    styles: { fontSize: 8 },
    headStyles: { fillColor: [0, 66, 100] }
  })

  doc.save(`tasks_${selectedDate.value}.pdf`)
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
  justify-content: space-between;
  align-items: center;
}

.left-actions,
.right-actions {
  display: flex;
  gap: 10px;
}

.taskarchive {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
}

.addtask,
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

.addtask:hover,
.exporttodaysdata:hover,
.taskarchive:hover,
.exportdata:hover {
  background-color: #004264;
  color: #fff;
}

.exporttodaysdata:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  border-color: #ccc;
  color: #999;
  background-color: #f5f5f5;
}

.mini-calendar {
  padding: 15px;
  background: #fdfdfd;
  border-radius: 8px;
  box-shadow: inset 0 0 5px rgba(0, 0, 0, 0.05);
}

.calendar-header {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 20px;
  margin-bottom: 15px;
  color: #004264;
}

.calendar-header span {
  font-size: 22px;
  font-weight: 700;
  letter-spacing: 0.5px;
}

.nav-btn {
  color: #004264;
  border: 1px solid #004264;
  border-radius: 50%;
  width: 36px;
  height: 36px;
  display: flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: 0.2s;
}

.nav-btn:hover {
  background: #004264;
  color: white;
}

.today-btn {
  background-color: white;
  color: #004264;
  border: 1px solid #004264;
  border-radius: 6px;
  padding: 6px 12px;
  margin-left: 10px;
  cursor: pointer;
  font-size: 14px;
  transition: all 0.2s ease;
}
.today-btn:hover {
  background-color: #004264;
  color: white;
}

.calendar-weekdays {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  margin-bottom: 6px;
  text-align: center;
  font-size: 17px;
  color: #004264;
  font-weight: 600;
}

.weekday {
  padding: 4px;
}

.calendar-grid {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  grid-auto-rows: 80px;
  gap: 5px;
}

.day {
  background: white;
  border: 1px solid #ddd;
  border-radius: 8px;
  position: relative;
  cursor: pointer;
  transition: 0.2s;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: flex-start;
  padding-top: 6px;
  text-align: center;
}

.day:hover {
  background: #f0f8ff;
}

.day.selected {
  background: #004264;
  color: white;
  border: 2px solid #004264;
}

.day.today {
  border: 2px solid #004264;
}

.day.empty {
  background: transparent;
  border: none;
  cursor: default;
}

.day-number {
  font-weight: bold;
  font-size: 17px;
  margin-bottom: 4px;
}

.badge {
  position: absolute;
  top: 6px;
  right: 6px;
  background: #004264;
  color: white;
  border-radius: 50%;
  width: 18px;
  height: 18px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 11px;
  font-weight: 600;
}

.selected-badge {
  position: absolute;
  top: 4px;
  right: 4px;
  background: white;
  color: #004264;
  border-radius: 50%;
  width: 18px;
  height: 18px;
  display: flex;
  align-items: center;
  justify-content: center;
  border: 1px solid #004264;
}

.day.selected .badge {
  background: white;
  color: #004264;
  border: 1px solid #004264;
}

.tasks {
  margin-top: 20px;
  padding: 15px;
  background: #fdfdfd;
  border-radius: 8px;
  box-shadow: inset 0 0 5px rgba(0, 0, 0, 0.05);
  display: flex;
  flex-direction: column;
}

.tasks-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 15px;
}

.tasks-title {
  color: #004264;
  font-size: 18px;
  font-weight: 600;
  margin: 0;
}

.taskdescription {
  display: block;
  margin-top: 6px;
  color: #333;
  font-size: 14px;
}

.task-list {
  list-style: none;
  padding: 0;
  margin-top: 0;
}

.task-item {
  padding: 0;
  margin-bottom: 12px;
}

.task-item.done .taskdetails {
  opacity: 0.6;
}

.taskdetails {
  display: flex;
  flex-direction: column;
  gap: 8px;
  background: #f9f9f9;
  border-radius: 8px;
  padding: 12px 14px;
  font-size: 14px;
  border: 1px solid #e0e0e0;
}

.taskheader {
  display: flex;
  align-items: center;
  gap: 8px;
}

.tasktitle {
  color: #004264;
  font-weight: 600;
  font-size: 15px;
}

.taskdescription {
  display: block;
  color: #444;
  font-size: 14px;
  font-style: italic;
  line-height: 1.4;
}

.taskinfo {
  display: flex;
  gap: 20px;
  font-size: 13px;
  color: #555;
}

.taskactions {
  display: flex;
  gap: 10px;
  justify-content: flex-end; 
}

.deletetask {
  align-self: flex-end;
  background-color: #fff;
  color: #b00020;
  border: 2px solid #b00020;
  padding: 6px 12px;
  border-radius: 4px;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.edittask {
  align-self: flex-end;
  background-color: #fff;
  color: #004264;
  border: 2px solid #004264;
  padding: 6px 12px;
  border-radius: 4px;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.edittask:hover {
  background-color: #004264;
  color: #fff;
}

.deletetask:hover {
  background-color: #b00020;
  color: #fff;
}

.no-tasks {
  color: #777;
  font-style: italic;
  margin-top: 10px;
}

.exporttodaysdata {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 8px 16px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
  width: auto;
  display: inline-block;
}

.btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  border-color: #ccc;
  color: #999;
  background-color: #f5f5f5;
}

.task-filters {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-bottom: 15px;
}

.filter-input, .filter-select {
  padding: 6px 10px;
  border: 1px solid #ccc;
  border-radius: 4px;
  font-size: 14px;
}

.taskpriority {
  font-weight: bold;
  margin-left: 8px;
  padding: 2px 6px;
  border-radius: 4px;
  font-size: 13px;
}

.taskmeta {
  display: flex;
  gap: 15px;
  margin-top: 4px;
  font-size: 12px;
  color: #666;
  font-style: italic;
}

.status-cell svg {
  margin-left: 5px;
}

.priority-badges {
  position: absolute;
  bottom: 6px;
  left: 50%;
  transform: translateX(-50%);
  display: flex;
  gap: 4px;
}

.priority-dot {
  width: 16px;
  height: 16px;
  border-radius: 50%;
  font-size: 11px;
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
}

.priority-0 {
  background: #8bc34a;
}

.priority-1 {
  background: #ffb300;
}

.priority-2 {
  background: #e53935;
}

.today-btn {
  background-color: white;
  color: #004264;
  border: 1px solid #004264;
  border-radius: 6px;
  padding: 6px 12px;
  margin-left: 10px;
  cursor: pointer;
  font-size: 14px;
  transition: all 0.2s ease;
}

.today-btn:hover {
  background-color: #004264;
  color: white;
}

@media (max-width: 768px) {
  .calendar-grid {
    grid-template-columns: repeat(3, 1fr);
    grid-auto-rows: 80px;
  }
}

@media (max-width: 480px) {
  .calendar-grid {
    grid-template-columns: repeat(2, 1fr);
    grid-auto-rows: 70px;
  }
}
</style>
