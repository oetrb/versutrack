<template>
  <AppLayout>
    <PageHeaderCard
      title="Genehmigung"
      subtitle="Genehmigung hinzufügen oder entfernen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Einstellungen', to: '/settings' },
        { label: 'neuen Datensatz hinzufügen', to: '/add' },
        { label: 'Genehmigung' }
      ]"
    />
    <div class="container py-5 menu-cards-container">
      <p v-if="approvalsStore.loading">⏳ Wird geladen...</p>

      <div v-else class="row gy-4">
        <div
          v-for="approvals in approvalsStore.approvals"
          :key="approvals.ApprovalId"
          class="col-md-6 col-xl-3"
        >
          <div class="team-card text-center p-3 position-relative">
            <button
              class="delete-btn"
              @click.stop="deleteApproval(approvals.ApprovalId)"
              title="Genehmigung löschen"
            >
              ✕
            </button>

            <!-- <div class="icon-wrapper">
              <img
                :src="getIconUrl(facility.Path)"
                alt="Facility Icon"
                class="facility-icon"
              />
            </div> -->

            <h5 class="mb-1 mt-2">{{ approvals.ApprovalNumber }}</h5>
          </div>
        </div>

        <div class="col-md-6 col-xl-3">
          <div
            class="team-card text-center p-3 add-card"
            @click="showAddForm = true"
          >
            <h5 class="mb-1">Neue Genehmigung hinzufügen</h5>
          </div>
        </div>
      </div>

      <div v-if="showAddForm" class="modal-backdrop">
        <div class="modal-card">
          <h5>Neue Genehmigung hinzufügen</h5>

          <label class="form-label">Genehmigungsnummer</label>
          <input
            v-model="newApproval.ApprovalNumber"
            type="text"
            placeholder="z. B. SDJ123"
            class="form-control mb-3"
          />

          <label class="form-label">Erstellt von</label>
          <input
            v-model="newApproval.CreatedBy"
            type="text"
            placeholder="admin oder Benutzername"
            class="form-control mb-3"
          />

          <div class="modal-actions">
            <button class="btn btn-primary" @click="createApproval">Speichern</button>
            <button class="btn btn-secondary" @click="showAddForm = false">
              Abbrechen
            </button>
          </div>
        </div>
      </div>
    </div>
  </AppLayout>
</template>

<script setup>
import AppLayout from "./AppLayout.vue"
import PageHeaderCard from "./PageHeaderCard.vue"
import { ref, onMounted } from "vue"
import { useApprovalStore } from "../stores/approvalStore"

const approvalsStore = useApprovalStore()
const showAddForm = ref(false)

const newApproval = ref({
  ApprovalNumber: "",
  CreatedBy: "admin"
})

/* function getIconUrl(path) {
  if (!path) return "/assets/default-facility.png"
  if (path.startsWith("http")) return path
} */

async function createApproval() {
  if (!newApproval.value.ApprovalNumber.trim()) {
    alert("Bitte eine Nummer eingeben.")
    return
  }

  try {
    await approvalsStore.addApproval(newApproval.value)
    alert("✅ Neue Genehmigung hinzugefügt!")
    showAddForm.value = false
    newApproval.value.ApprovalNumber = ""
    await approvalsStore.fetchApprovals()
  } catch (err) {
    console.error("❌ Fehler beim Hinzufügen:", err)
    alert("❌ Fehler beim Hinzufügen.")
  }
}

async function deleteApproval(id) {
  if (!confirm("Möchten Sie diese Genehmigung wirklich löschen?")) return
  try {
    await approvalsStore.deleteApproval(id)
    alert("✅ Genehmigung gelöscht!")
    await approvalsStore.fetchApprovals()
  } catch (err) {
    console.error("❌ Fehler beim Löschen:", err)
    alert("❌ Fehler beim Löschen der Genehmigung.")
  }
}

onMounted(async () => {
  await approvalsStore.fetchApprovals()
  console.log("🏥 Genehmigungen geladen:", approvalsStore.approvals)
})
</script>

<style scoped>
.team-card {
  background: #fff;
  border-radius: 10px;
  cursor: pointer;
  border: 2px solid transparent;
  transition: transform 0.3s ease, border-color 0.3s ease;
  box-shadow: 0 2px 6px rgba(0,0,0,0.1);
  position: relative;
}
.team-card:hover {
  background: #f0f8ff;
  transform: scale(1.02);
}
.add-card {
  border: 2px dashed #004264;
  background: #f9f9f9;
}

.icon-wrapper {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 80px;
}
.facility-icon {
  width: 64px;
  height: 64px;
  object-fit: contain;
}

.delete-btn {
  position: absolute;
  top: 8px;
  right: 8px;
  border: none;
  background: transparent;
  color: #b00020;
  font-size: 20px;
  font-weight: bold;
  cursor: pointer;
  line-height: 1;
  transition: color 0.2s ease;
}
.delete-btn:hover {
  color: #ff1744;
}

.modal-backdrop {
  position: fixed;
  top: 0; left: 0;
  width: 100vw; height: 100vh;
  background: rgba(0,0,0,0.4);
  display: flex;
  justify-content: center;
  align-items: center;
}
.modal-card {
  background: white;
  border-radius: 10px;
  padding: 20px;
  width: 400px;
  box-shadow: 0 4px 10px rgba(0,0,0,0.2);
}
.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}
</style>
