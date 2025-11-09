import { defineStore } from "pinia"
import axios from "axios"

export const useRoomBookingStore = defineStore("roomBookingStore", {
  state: () => ({
    bookings: [],
    loading: false,
    error: null,
  }),

  actions: {
    async fetchBookingsByRange(start, end) {
      try {

        console.log(`📅 Lade Buchungen von ${start} bis ${end} ...`)

        const res = await axios.get(`/RoomBookings/by-range`, {
          params: { start: start, end: end }
        })

        console.log("✅ Buchungen geladen:", res.data)
        this.bookings = Array.isArray(res.data) ? res.data : []

      } catch (err) {
        console.error("❌ Fehler beim Laden der Buchungen:", err)
        if (err.response) {
          console.error("🧾 Status:", err.response.status)
          console.error("🧾 Daten:", err.response.data)
        }
        this.bookings = []
      }
    },

    async fetchBookingById(id) {
      try {
        const res = await axios.get(`/roombookings/${id}`)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Buchung:", err)
        throw err
      }
    },

    async createBooking(booking) {
      try {
        this.loading = true

        const payload = {
          RoomId: booking.RoomId,
          FacilityId: booking.FacilityId,
          ProjectId: booking.ProjectId,
          AnimalId: booking.AnimalId,
          StartTime: booking.StartTime,
          EndTime: booking.EndTime,
          UserId: booking.UserId,
          Comment: booking.Comment || "",
          Color: booking.Color || "#004264",
        }
        console.log("📤 Erstelle Buchung mit Payload:", payload)

        const res = await axios.post("/RoomBookings", payload)

        console.log("✅ Buchung erstellt:", res.data)

        this.bookings.push(res.data)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Erstellen der Buchung:", err)
        this.error = err
        throw err
      } finally {
        this.loading = false
      }
    },

    async updateBooking(id, payload) {
      try {
        const res = await axios.put(`/RoomBookings/${id}`, payload)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Aktualisieren der Buchung:", err)
        throw err
      }
    },

    async deleteBooking(id) {
      try {
        await axios.delete(`/RoomBookings/${id}`)
        this.bookings = this.bookings.filter(b => b.RoomBookingId !== id)
      } catch (err) {
        console.error("❌ Fehler beim Löschen der Buchung:", err)
        throw err
      }
    }
  },
})
