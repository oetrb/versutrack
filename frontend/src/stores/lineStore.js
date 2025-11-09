import { defineStore } from "pinia"
import axios from "axios"

export const useLineStore = defineStore("lineStore", {
  state: () => ({
    lines: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchLines() {
      try {
        this.loading = true
        const { data } = await axios.get("/lines")
        this.lines = data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Linien:", err)
      } finally {
        this.loading = false
      }
    },

    async addLine(newLine) {
      try {
        const payload = {
          Name: newLine.LineName,
          CreatedBy: newLine.CreatedBy
        }

        const res = await axios.post("/lines", payload)

        this.lines.push(res.data)
        return res.data

      } catch (err) {
        console.error("❌ Fehler beim Hinzufügen:", err)
        throw err
      }
    },

    async deleteLine(id) {
      try {
        await axios.delete(`/lines/${id}`)
        this.lines = this.lines.filter(l => l.LineId !== id)
      } catch (err) {
        console.error("❌ Fehler beim Löschen der Linie:", err)
        throw err
      }
    }
  }
})
