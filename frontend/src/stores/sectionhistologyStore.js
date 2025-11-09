import { defineStore } from "pinia"
import axios from "axios"

export const useSectionHistologyStore = defineStore("sectionhistology", {
  state: () => ({
    sectionhistology: [],
    loading: false,
    error: null,
  }),

  actions: {
    
  }
})
