<template>
  <AppLayout>
    <div class="content card mx-auto">
      <div class="actions mb-3">
        <button class="addentry btn" @click="createEntry">neuen Eintrag hinzufügen</button>
        <!-- <button class="exportdata btn" @click="exportTable">Tabelle exportieren</button> -->
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import AppLayout from "./AppLayout.vue"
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
  width: 98%;
  margin-top: 20px;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}

.addentry,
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
</style>
