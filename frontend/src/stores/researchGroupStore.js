import { defineStore } from "pinia"
import axios from "axios"

export const useResearchGroupStore = defineStore("researchGroupStore", {
  state: () => ({
    researchGroups: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchResearchGroups() {
      this.loading = true
      try {
        const response = await axios.get("/ResearchGroups")
        this.researchGroups = (response.data || []).filter(r => r && typeof r === "object")
      } catch (err) {
        console.error("❌ Fehler beim Laden der Forschungsgruppen:", err)
        this.researchGroups = []
      } finally {
        this.loading = false
      }
    },
  },
})
