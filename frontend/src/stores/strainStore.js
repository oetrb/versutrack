import { defineStore } from "pinia"
import axios from "axios"

export const useStrainStore = defineStore("strainStore", {
  state: () => ({
    strains: [],
    loading: false,
    error: null
  }),
  actions: {
    async fetchStrains() {
      try {
        this.loading = true
        const res = await axios.get("/Strains")
        this.strains = res.data
        console.log("🧫 Strains geladen:", this.strains)
      } catch (err) {
        console.error("❌ Fehler beim Laden der Stämme:", err)
        this.error = err
      } finally {
        this.loading = false
      }
    },

    async addStrain(newStrain) {
      try {
        const payload = {
          Name: newStrain.StrainName,
          CreatedBy: newStrain.CreatedBy
        }

        const res = await axios.post("/Strains", payload)

        this.strains.push(res.data)
        return res.data

      } catch (err) {
        console.error("❌ Fehler beim Hinzufügen:", err)
        throw err
      }
    },

    async deleteStrain(id) {
      try {
        await axios.delete(`/Strains/${id}`)
        this.strains = this.strains.filter(l => l.StrainId !== id)
      } catch (err) {
        console.error("❌ Fehler beim Löschen des Stammes:", err)
        throw err
      }
    }
  }
})
