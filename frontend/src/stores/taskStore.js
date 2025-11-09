import { defineStore } from "pinia"
import axios from "axios"


export const useTaskStore = defineStore("task", {
  state: () => ({
    tasks: [],
    loading: false,
    error: null,
    lastFetchRange: null
  }),

  getters: {
    tasksByDate: (state) => {
      const grouped = {}
      for (const t of state.tasks) {
        const dateKey = (t.date || "").slice(0, 10)
        if (!grouped[dateKey]) grouped[dateKey] = []
        grouped[dateKey].push(t)
      }
      return grouped
    }
  },

  actions: {
    async fetchTasks() {
      try {
        const response = await axios.get("/WorkTasks")
        const items = Array.isArray(response.data)
          ? response.data
          : Array.isArray(response.data?.items)
          ? response.data.items
          : []

        this.tasks = items.filter(a => a && typeof a === "object")      
      } catch (err) {
        console.error("❌ Fehler beim Laden der Aufgaben:", err)
        this.tasks = []
      }
    },

    async fetchTasksByRange(start, end, force = false) {
      const key = `${start}_${end}`
      if (!force && this.lastFetchRange === key && this.tasks.length) return

      try {
        const { data } = await axios.get(`/WorkTasks/by-range?start=${start}&end=${end}`)
        this.tasks = data
        this.lastFetchRange = key
        console.log(this.tasks)
      } catch (err) {
        console.error("❌ Fehler beim Laden der Aufgaben im Zeitraum:", err)
        this.error = "Aufgaben im Zeitraum konnten nicht geladen werden"
      }
    },

    async getTask(taskId) {
      try {
        const { data } = await axios.get(`/WorkTasks/${taskId}`)
        return data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Aufgabe:", err)
        throw err
      }
    },

    async getTaskHistory() {
      try {
        const { data } = await axios.get("/WorkTasks/history")
        return data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Historie:", err)
        throw err
      }
    },

    async deleteTask(taskId) {
      try {
        await axios.delete(`/WorkTasks/${taskId}`)
        this.tasks = this.tasks.filter(t => t.WorkTaskId !== taskId)
      } catch (err) {
        console.error("❌ Fehler beim Löschen der Aufgabe:", err)
        this.error = "Aufgabe konnte nicht gelöscht werden"
      }
    },

    async updateStatusTask(taskId) {
      try {
        const { data: updated } = await axios.post(`/WorkTasks/${taskId}/toggle`)
        const idx = this.tasks.findIndex(t => t.WorkTaskId === taskId)
        if (idx !== -1) {
          this.tasks[idx].IsCompleted = updated.IsCompleted
          this.tasks[idx].DateCompleted = updated.DateCompleted
          this.tasks[idx].DoneBy = updated.DoneBy
        }
      } catch (err) {
        console.error("❌ Fehler beim Umschalten der Aufgabe:", err)
        throw err
      }
    },

    async updateTask(task) {
      const id = task.workTaskId || task.WorkTaskId
      if (!id) throw new Error("Task ID fehlt")

      try {
        await axios.put(`/WorkTasks/${id}`, task)
        const idx = this.tasks.findIndex(t => t.workTaskId === id)
        if (idx !== -1) this.tasks[idx] = { ...this.tasks[idx], ...task }
      } catch (err) {
        console.error("❌ Fehler beim Aktualisieren der Aufgabe:", err)
        throw err
      }
    },

    async addTask(task) {
      try {
        const { data } = await axios.post("/WorkTasks", task)
        this.tasks.push(data)
      } catch (err) {
        console.error("❌ Fehler beim Hinzufügen der Aufgabe:", err)
        this.error = "Aufgabe konnte nicht hinzugefügt werden"
        throw err
      }
    },

    async addMultipleTasks(request) {
      try {
        console.log("📤 Sende an Backend:", request)
        const res = await axios.post(`/WorkTasks/multiple`, request)
        return res.data
      } catch (err) {
        console.error("🧾 Backend-Fehler:", err.response?.data || err)
        throw err
      }
    }
  }
})
