import { defineStore } from "pinia"
import axios from "axios"

export const useSpeciesStore = defineStore("speciesStore", {
  state: () => ({
    species: [],
    loading: false,
    error: null
  }),
  actions: {
    async fetchSpecies() {
      try {
        this.loading = true
        const res = await axios.get("/Species")
        this.species = res.data
        console.log("🧬 Species geladen:", this.species)
      } catch (err) {
        console.error("❌ Fehler beim Laden der Species:", err)
        this.error = err
      } finally {
        this.loading = false
      }
    },

    async addSpecies(newSpecies) {
      try {
        const payload = {
          Name: newSpecies.SpeciesName,
          CreatedBy: newSpecies.CreatedBy
        }

        const res = await axios.post("/species", payload)

        this.species.push(res.data)
        return res.data

      } catch (err) {
        console.error("❌ Fehler beim Hinzufügen:", err)
        throw err
      }
    },

    async deleteSpecies(id) {
      try {
        await axios.delete(`/species/${id}`)
        this.species = this.species.filter(l => l.SpeciesId !== id)
      } catch (err) {
        console.error("❌ Fehler beim Löschen der Spezie:", err)
        throw err
      }
    }
  }
})