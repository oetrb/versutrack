<template>
  <AppLayout>
    <div class="content card mx-auto">

      <div class="cards-wrapper">
        <div class="card animals">
          <div class="actions animals mb-3">
            <button class="addparam btn">neuen Parameter hinzufügen</button>
            <!-- <button class="exportdata btn">Tabelle exportieren</button> -->
          </div>
        </div>

        <div class="card groups">
          <div class="actions groups mb-3">
            <button class="addparam btn">neuen Parameter hinzufügen</button>
            <button class="creategroup btn">neue Gruppe erstellen</button>
            <!-- <button class="exportdata btn">Tabelle exportieren</button> -->
          </div>
        </div>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref, onMounted } from "vue"
import { useProjectStore } from "../stores/projectStore"
import "vue-good-table-next/dist/vue-good-table-next.css"

import AppLayout from "./AppLayout.vue"

const projectStore = useProjectStore()
const columns = ref([])

async function loadData() {
  await projectStore.fetchProjects()
  columns.value = Object.keys(projectStore.projects[0] || {}).map(k => ({
    label: k, field: k
  }))
  columns.value.push({ label: "Aktionen", field: "actions" })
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
  max-width: 100%;
  width: 100%;
  margin-top: 20px;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-bottom: 20px;
}

.creategroup,
.addparam,
.exportdata {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
}

.cards-wrapper {
  display: flex;
  gap: 20px;
  justify-content: space-between;
  flex-wrap: wrap;
}

.card {
  flex: 1 1 100%;
  background: #fff;
  border: 1px solid #ddd;
  border-radius: 8px;
  padding: 10px;
  box-sizing: border-box;
}

@media (min-width: 1024px) {
  .card {
    flex: 1 1 48%;
  }
}
</style>
