import { defineStore } from "pinia"
import axios from "axios"

const API_BASE = import.meta.env.VITE_API_BASE_URL

export const useAnimalStore = defineStore("animalStore", {
  state: () => ({
    animals: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchAnimals() {
      try {
        this.loading = true
        const res = await axios.get(`${API_BASE}/animals`)
        this.animals = (res.data || []).filter(a => a && typeof a === "object")
      } catch (err) {
        console.error("❌ Fehler beim Laden der Tiere:", err)
        this.animals = []
      } finally {
        this.loading = false
      }
    },

    async fetchAnimalsFiltered(roomId) {
      try {
        this.loading = true

        const params = new URLSearchParams()
        if (roomId) params.append("roomId", roomId)

        const url = `${API_BASE}/animals/filter?${params.toString()}`
        console.log("🔎 Request URL:", url)

        const res = await axios.get(url)
        this.animals = (res.data || []).filter(a => a && typeof a === "object")
      } catch (err) {
        console.error("❌ Fehler beim Filtern der Tiere:", err)
        console.log(JSON.stringify(err.response.data, null, 2))
        this.animals = []
      } finally {
        this.loading = false
      }
    },

    async fetchAnimalsByRoom(roomId) {
      try {
        this.loading = true
        const res = await axios.get(`${API_BASE}/animals/byroom/${roomId}`)
        this.animals = res.data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Tiere nach Raum:", err)
        this.animals = []
      } finally {
        this.loading = false
      }
    },

    async deleteAnimal(animalId) {
      try {
        await axios.delete(`${API_BASE}/animals/${animalId}`)
        this.animals = this.animals.filter(a => a.animalId !== animalId)
      } catch (err) {
        console.error("❌ Fehler beim Löschen des Tieres:", err)
        this.error = "Tier konnte nicht gelöscht werden"
      }
    },

    async addAnimal(animal) {
      try {
        const res = await axios.post(`${API_BASE}/animals`, animal, {
          headers: { "Content-Type": "application/json" }
        })
        this.animals.push(res.data)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Anlegen des Tiers:", err)
        this.error = err
        throw err
      }
    },

    async updateAnimal(id, animal) {
      try {
        const res = await axios.put(`${API_BASE}/animals/${id}`, animal)
        const updated = res.data
        const idx = this.animals.findIndex(a => a.animalId === id)
        if (idx !== -1) this.animals[idx] = updated
        return updated
      } catch (err) {
        console.error("❌ Fehler beim Update:", err)
        throw err
      }
    },
  },
})
