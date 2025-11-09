import { defineStore } from "pinia"
import axios from "axios"

export const useProjectStore = defineStore("project", {
  state: () => ({
    projects: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchProjects(facilityId = null) {
      try {
        const url =
          facilityId !== null && !isNaN(facilityId)
            ? `/Projects/facility/${facilityId}`
            : `/Projects`
        console.log("🌐 GET:", url)
        const res = await axios.get(url)
        console.log("✅ Backend yanıtı:", res.status, res.data)
        this.projects = res.data || []
      } catch (err) {
        console.error("❌ Fehler beim Laden der Projekte:", err.response?.status, err.response?.data)
      }
    },

    async fetchProjectById(projectId) {
      try {
        const res = await axios.get(`/Projects/${projectId}`)
        console.log("✅ Backend yanıtı:", res.status, res.data)
        this.projects = res.data || []
        return this.projects
      } catch (err) {
        console.error("❌ Fehler beim Laden des Projekts:", err.response?.status, err.response?.data)
      }
    },

    async deleteProject(projectId) {
      try {
        await axios.delete(`/Projects/${projectId}`)
      } catch (err) {
        console.error("❌ Fehler beim Löschen des Projekts:", err)
        this.error = "Projekt konnte nicht gelöscht werden"
      }
    },

    async updateProject(id, payload) {
      try {
        const res = await axios.put(`/Projects/${id}/full`, payload)

        if (!Array.isArray(this.projects)) this.projects = []

        const index = this.projects.findIndex(p => p.ProjectId === id)

        if (index !== -1) {
          this.projects[index] = res.data
        }

        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Aktualisieren des Projekts:", err)
        throw err
      }
    },

    async createProject(payload) {
      try {
        const res = await axios.post("/Projects", payload)
        console.log("✅ Projekt erstellt:", res.data)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Erstellen des Projekts:", err)
        throw err
      }
    },
  },
})
