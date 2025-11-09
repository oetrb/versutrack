import { defineStore } from "pinia"
import axios from "axios"

export const useProjectMemberStore = defineStore("projectMemberStore", {
  state: () => ({
    projectMembers: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchProjectMembers() {
      this.loading = true
      try {
        const response = await axios.get("/ProjectMembers")
        this.projectMembers = (response.data || []).filter(r => r && typeof r === "object")
      } catch (err) {
        console.error("❌ Fehler beim Laden der Forschungsgruppen:", err)
        this.projectMembers = []
      } finally {
        this.loading = false
      }
    },
  },
})
