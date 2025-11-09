export function formatDateTime(dateStr) {
  if (!dateStr) return "-"
  const d = new Date(dateStr)
  if (isNaN(d)) return dateStr
  const day = String(d.getDate()).padStart(2, "0")
  const month = String(d.getMonth() + 1).padStart(2, "0")
  const year = d.getFullYear()
  //const hours = String(d.getHours()).padStart(2, "0")
  //const minutes = String(d.getMinutes()).padStart(2, "0")
  //return `${day}.${month}.${year} ${hours}:${minutes}`
  return `${day}.${month}.${year}`
}

export function toIsoDate(date) {
  if (!date) return null
  const d = new Date(date)
  return d.toISOString()
}

export function formatSex(value) {
  switch (Number(value)) {
    case 1: return "Männlich"
    case 2: return "Weiblich"
    case 0: return "Unbekannt"
    default: return "-"
  }
}

export function formatAnimalStatus(value){
  switch (Number(value)) {
    case 0: return "Lebend"
    case 1: return "Tot"
    case 2: return "Zucht"
    case 3: return "Haltung"
    case 4: return "Versuch"
    case 5: return "Sentinel"
    default: return "-"
  }
}

export function formatAnimalHealthStatus(value){
  switch (Number(value)) {
    case 0: return "Infiziert"
    case 1: return "Ex krank"
    case 2: return "Ex gestorben"
    case 3: return "Ex Überzählig"
    case 4: return "Abgabe"
    default: return "-"
  }
}

export function formatPriority(value) {
  switch (Number(value)) {
    case 0: return "Niedrig"
    case 1: return "Mittel"
    case 2: return "Hoch"
    default: return "-"
  }
}

export function formatStatus(value) {
  const v = typeof value === "string" ? value.trim().toLowerCase() : value
  if (v === true || v === "true" || v === 1 || v === "1" || v === "completed" || v === "erledigt") {
    return "erledigt"
  }
  if (v === false || v === "false" || v === 0 || v === "0" || v === "open" || v === "offen") {
    return "offen"
  }
  return "-"
}

export default {
  formatDateTime,
  toIsoDate,
  formatSex,
  formatStatus,
  formatAnimalHealthStatus,
  formatAnimalStatus,
  formatPriority
}
