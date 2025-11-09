import { defineStore } from "pinia"
import axios from "axios"

export const useProcedureStore = defineStore("procedureStore", {
  state: () => ({
    procedures: []
  }),

  actions: {
    async fetchProcedures() {
      const res = await axios.get("/Procedures")
      this.procedures = res.data
    }
  }
})