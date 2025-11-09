import { defineStore } from "pinia"
import axios from "axios"

export const useCageStore = defineStore("cage", {
  state: () => ({
    cages: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchCages() {
      this.loading = true
      this.error = null
      try {
        const res = await axios.get("/cages")
        this.cages = res.data
      } catch (err) {
        console.error("Fehler beim Laden der Käfige:", err)
        this.error = "Daten konnten nicht geladen werden"
      } finally {
        this.loading = false
      }
    },

    async deleteCage(cageId) {
      try {
        await axios.delete(`/cages/${cageId}`)
      } catch (err) {
        console.error("Fehler beim Löschen des Käfiges:", err)
        this.error = "Käfig konnte nicht gelöscht werden"
      }
    },
  },
})
