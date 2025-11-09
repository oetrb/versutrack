import { defineStore } from "pinia"
import axios from "axios"

export const useFacilityStore = defineStore("facilityStore", {
  state: () => ({
    facilities: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchFacilities() {
      this.loading = true
      try {
        const response = await axios.get("/facilities")
        this.facilities = (response.data || []).filter(a => a && typeof a === "object")
      } catch (err) {
        console.error("❌ Fehler beim Laden der Einrichtungen:", err)
        this.facilities = []
      } finally {
        this.loading = false
      }
    },

    async addFacility(newFacility) {
      try {
        const payload = {
          facilityName: newFacility.value.FacilityName,
          createdBy: newFacility.value.CreatedBy
        }

        const res = await axios.post("/facilities", payload)
        this.facilities.push(res.data)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Hinzufügen:", err)
        this.error = err
        throw err
      }
    },

    async deleteFacility(id) {
      try {
        await axios.delete(`/facilities/${id}`)
        this.facilities = this.facilities.filter(f => f.facilityId !== id)
      } catch (err) {
        console.error("❌ Fehler beim Löschen der Einrichtung:", err)
        throw err
      }
    }
  },
})
