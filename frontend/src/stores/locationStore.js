import { defineStore } from "pinia"
import axios from "axios"

export const useLocationStore = defineStore("locationStore", {
  state: () => ({
    locations: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchLocations() {
      try {
        const response = await axios.get("/locations")
        this.locations = (response.data || []).filter(a => a && typeof a === "object")
        console.log("✅ Standorte geladen:", this.locations)
      } catch (err) {
        console.error("❌ Fehler beim Laden der Standorte:", err)
        this.locations = []
      }
      return this.locations
    },
  },
})
