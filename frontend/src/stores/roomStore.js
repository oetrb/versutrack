import { defineStore } from "pinia"
import axios from "axios"

export const useRoomStore = defineStore("roomStore", {
  state: () => ({
    rooms: [],
    loading: false,
    error: null
  }),

  actions: {
    async fetchRooms() {
      try {
        this.loading = true
        const res = await axios.get("/Rooms")
        this.rooms = res.data
        console.log("🏠 Räume geladen:", this.rooms)
      } catch (err) {
        console.error("❌ Fehler beim Laden der Räume:", err)
        this.error = err
      } finally {
        this.loading = false
      }
    },

    async createRoom(newRoom) {
      try {
        const payload = {
          Name: newRoom.Name,
          Description: newRoom.Description,
          LocationId: newRoom.LocationId,
          Infos: newRoom.Infos || "",
          CameraLinks: newRoom.CameraLinks || "",
          Characteristics: newRoom.Characteristics || "",
          CreatedBy: newRoom.CreatedBy || "admin",
          CreatedAt: newRoom.CreatedAt || new Date().toISOString()
        }

        console.log("➡️ POST /Rooms", payload)
        const res = await axios.post("/Rooms", payload)
        if (res?.data) {
          this.rooms.push(res.data)
          console.log("✅ Raum erstellt:", res.data)
        }
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Erstellen des Raums:", err)
        this.error = err
        throw err
      }
    },

    async deleteRoom(roomId) {
      try {
        console.log(`🗑️ DELETE /Rooms/${roomId}`)
        await axios.delete(`/Rooms/${roomId}`)
        this.rooms = this.rooms.filter(r => r.RoomId !== roomId)
        console.log(`✅ Raum ${roomId} gelöscht`)
      } catch (err) {
        console.error("❌ Fehler beim Löschen des Raums:", err)
        this.error = err
        throw err
      }
    },

    async updateRoom(room) {
      try {
        const payload = {
          RoomId: room.RoomId,
          Name: room.Name,
          Description: room.Description,
          LocationId: room.LocationId,
          Infos: room.Infos || null,
          CameraLinks: room.CameraLinks || null,
          Characteristics: room.Characteristics || null,
          ModifiedBy: "admin",
          ModifiedAt: new Date().toISOString(),
          RowVersion: room.RowVersion

        }

        console.log("🔁 PUT /Rooms", payload)
        const res = await axios.put(`/Rooms/${room.RoomId}`, payload)
        console.log("✅ Raum aktualisiert:", res.data)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Aktualisieren des Raums:", err)
        throw err
      }
    }

  }
})
