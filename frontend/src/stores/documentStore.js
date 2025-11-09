import { defineStore } from "pinia"
import axios from "axios"

export const useDocumentStore = defineStore("documentStore", {
  state: () => ({
    animalDocs: [],
    projectDocs: [],
    roomDocs: [],
    generalDocs: [],
    docTypeOptions: {
      0: "Approval",
      1: "SOP",
      2: "TreatmentRecord",
      3: "WeighingProtocol",
      4: "PathologyHistology",
      5: "ImportTransport",
      6: "Image",
      7: "Placeholder",
      8: "Template",
      9: "General"
    },
    loading: false,
    error: null,
    uploadProgress: 0,
  }),

  actions: {
    async fetchDocuments() {
      try {
        const res = await axios.get("/documents")
        console.log(res)

        const docs = Array.isArray(res.data?.items) ? res.data.items : []

        this.projectDocs = docs.filter(d => d.ProjectId != null || d.ProjectId === undefined)
        this.animalDocs = docs.filter(d => d.AnimalId != null || d.AnimalId === undefined)
        this.roomDocs = docs.filter(d => d.RoomId != null || d.RoomId === undefined)
        this.generalDocs = docs.filter(d => !d.ProjectId && !d.AnimalId && !d.RoomId || d.ProjectId === undefined && d.AnimalId === undefined && d.RoomId === undefined)
      } catch (err) {
        console.error("❌ Fehler beim Laden der Dokumente:", err)
        this.error = err
      }
    },

    async fetchDocumentsOfAnimals(animalId) {
      if (animalId === null || animalId === undefined) return []
      try {
        const res = await axios.get(`/documents/animal/${animalId}`)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Dokumente (Tier):", err)
        return []
      }
    },

    async fetchDocumentsOfProject(projectId) {
      if (projectId === null || projectId === undefined) return []
      try {
        const res = await axios.get(`/documents/project/${projectId}`)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Dokumente (Projekt):", err)
        return []
      }
    },

    async fetchDocumentsOfRoom(roomId) {
      if (roomId === null || roomId === undefined) return []
      try {
        const res = await axios.get(`/documents/room/${roomId}`)
        return res.data
      } catch (err) {
        console.error("❌ Fehler beim Laden der Dokumente (Projekt):", err)
        return []
      }
    },

    async uploadDocument(file, docType = 0, animalId = null, projectId = null, roomId = null) {
      if (!file) throw new Error("Keine Datei angegeben")

      const formData = new FormData()
      formData.append("file", file)
      formData.append("title", file.name)
      formData.append("docType", docType)

      if (projectId !== null && projectId !== undefined)
        formData.append("ProjectId", projectId)

      if (animalId !== null && animalId !== undefined)
        formData.append("AnimalId", animalId)

      if (roomId !== null && roomId !== undefined)
        formData.append("RoomId", roomId)

      this.loading = true
      this.uploadProgress = 0

      try {
        await axios.post("/documents/upload", formData, {
          headers: { "Content-Type": "multipart/form-data" },
          onUploadProgress: (e) => {
            if (e.total) {
              this.uploadProgress = Math.round((e.loaded * 100) / e.total)
            }
          },
        })
      } catch (err) {
        console.error("❌ Upload fehlgeschlagen:", err)
        console.error(err.response?.data)
        throw err
      } finally {
        this.loading = false
        this.uploadProgress = 0
      }
    },

    async openDocument(documentId) {
      try {
        const res = await axios.get(`/documents/${documentId}`, {
          responseType: "blob"
        })

        const blob = new Blob([res.data], { type: res.headers["content-type"] })
        const url = URL.createObjectURL(blob)

        window.open(url, "_blank")
      } catch (err) {
        console.error("❌ Fehler beim Öffnen des Dokuments:", err)
        alert("Dokument konnte nicht geöffnet werden.")
      }
    },

    async downloadDocument(documentId, keepMime = true) {
      try {
        const res = await axios.get(
          `/documents/${documentId}?disposition=attachment&forceOctet=${keepMime ? "false" : "true"}`,
          { responseType: "blob" }
        );

        const mimeToExt = {
          "application/pdf": ".pdf",
          "image/jpeg": ".jpg",
          "image/png": ".png",
          "text/plain": ".txt",
          "application/msword": ".doc",
          "application/vnd.openxmlformats-officedocument.wordprocessingml.document": ".docx",
          "application/vnd.ms-excel": ".xls",
          "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet": ".xlsx",
          "application/vnd.ms-powerpoint": ".ppt",
          "application/vnd.openxmlformats-officedocument.presentationml.presentation": ".pptx",
          "application/octet-stream": "",
        };
        
        const mimeType = res.headers["content-type"];
        const ext = mimeToExt[mimeType] || "";

        let fileName = res.headers["xfilename"] || "dokument";

        if (!fileName.includes(".") && ext) {
          fileName += ext;
        }

        console.log("📄 Datei:", fileName, "MIME:", mimeType);

        const blob = new Blob([res.data], {
          type: mimeType || "application/octet-stream",
        });

        const url = URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = fileName;
        a.click();
        URL.revokeObjectURL(url);

      } catch (err) {
        console.error("❌ Fehler beim Download:", err);
        alert("Dokument konnte nicht heruntergeladen werden.");
      }
    },

    async printDocument(documentId) {
      try {
        const res = await axios.get(`/documents/${documentId}`, {
          responseType: "blob"
        })

        const blob = new Blob([res.data], { type: res.headers["content-type"] })
        const url = URL.createObjectURL(blob)

        const win = window.open(url, "_blank")
        win?.addEventListener("load", () => win.print())

      } catch (err) {
        console.error("❌ Fehler beim Drucken:", err)
        alert("Dokument konnte nicht gedruckt werden.")
      }
    },

    async deleteDocument(documentId, title = "") {
      if (!documentId) return

      if (!confirm(`Soll Dokument "${title}" wirklich gelöscht werden?`)) return

      try {
        await axios.delete(`/documents/${documentId}`)
        alert("🗑️ Dokument gelöscht")

        if (this.fetchDocuments) {
          await this.fetchDocuments()
        }

      } catch (err) {
        console.error("❌ Fehler beim Löschen:", err)
        alert("Dokument konnte nicht gelöscht werden.")
      }
    }
  },
})
