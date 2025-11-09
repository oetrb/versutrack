import { defineStore } from "pinia"
import axios from "axios"

export const useLitterStore = defineStore("litterStore", {
  state: () => ({
    litters: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchLitters() {
      try {
        this.loading = true
        const { data } = await axios.get("/litters")
        this.litters = data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Würfe:", err)
      } finally {
        this.loading = false
      }
    },

    async addLitter(newLitter) {
      try {
        const payload = {
          CreatedBy: newLitter.CreatedBy,
          FatherId: newLitter.FatherId,
          MotherId: newLitter.MotherId,
          FemaleCount: newLitter.FemaleCount,
          MaleCount: newLitter.MaleCount
        }

        const res = await axios.post("/litters", payload)

        this.litters.push(res.data)
        return res.data

      } catch (err) {
        console.error("❌ Fehler beim Hinzufügen:", err)
        throw err
      }
    },

    async deleteLitter(id) {
      try {
        await axios.delete(`/litters/${id}`)
        this.litters = this.litters.filter(l => l.LitterId !== id)
      } catch (err) {
        console.error("❌ Fehler beim Löschen des Wurfs:", err)
        throw err
      }
    }
  }
})
