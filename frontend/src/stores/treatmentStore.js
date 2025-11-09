import { defineStore } from "pinia"
import axios from "axios"

export const useTreatmentStore = defineStore("treatment", {
  state: () => ({
    treatments: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchTreatments() {
      this.loading = true
      this.error = null
      try {
        const res = await axios.get("/treatments")
        this.treatments = res.data
      } catch (err) {
        console.error("Fehler beim Laden der Behandlungen:", err)
        this.error = "Daten konnten nicht geladen werden"
      } finally {
        this.loading = false
      }
    },
  

    async deleteTreatment(treatmentId) {
      try {
        await axios.delete(`/treatments/${treatmentId}`)
      } catch (err) {
        console.error("Fehler beim Löschen der Berhandlung:", err)
        this.error = "Behandlung konnte nicht gelöscht werden"
      }
    },
  },
})
