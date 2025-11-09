import { defineStore } from "pinia"
import axios from "axios"

export const useApprovalStore = defineStore("approvalStore", {
  state: () => ({
    approvals: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchApprovals() {
      try {
        this.loading = true
        const { data } = await axios.get("/Approvals")
        this.approvals = data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Genehmigungen:", err)
      } finally {
        this.loading = false
      }
    },

    async addApproval(newApproval) {
      try {
        const payload = {
          ApprovalNumber: newApproval.ApprovalNumber,
          CreatedBy: newApproval.CreatedBy
        }

        const res = await axios.post("/Approvals", payload)

        this.approvals.push(res.data)
        return res.data

      } catch (err) {
        console.error("❌ Fehler beim Hinzufügen:", err)
        throw err
      }
    },

    async deleteApproval(id) {
      try {
        await axios.delete(`/Approvals/${id}`)
        this.approvals = this.approvals.filter(a => a.ApprovalId !== id)
      } catch (err) {
        console.error("❌ Fehler beim Löschen der Genehmigung:", err)
        throw err
      }
    }
  }
})
