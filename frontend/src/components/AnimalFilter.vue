<template>
  <div class="af" :style="gridStyle">
    <div class="af-group">
      <label for="afSex">Geschlecht</label>
      <select id="afSex" :value="local.sex" @change="update('sex', $event.target.value)">
        <option value="">Alle</option>
        <option value="U">Unbekannt</option>
        <option value="M">Männlich</option>
        <option value="F">Weiblich</option>
      </select>
    </div>

    <div class="af-group">
      <label for="afLine">Linie/Stamm</label>
      <select id="afLine" :value="local.line" @change="update('line', $event.target.value)">
        <option value="">Alle Linien</option>
        <option v-for="l in availableLines" :key="l" :value="l">{{ l }}</option>
      </select>
    </div>

    <div class="af-group">
      <label for="afBirth">Geburtsdatum</label>
      <select id="afBirth" :value="local.birthDate" @change="update('birthDate', $event.target.value)">
        <option value="">Alle</option>
        <option v-for="d in availableBirthDates" :key="d" :value="d">{{ formatDateTime(d).substring(0,10) }}</option>
      </select>
    </div>

    <div class="af-group">
      <label for="afCage">Käfig</label>
      <select id="afCage" :value="local.cage" @change="update('cage', $event.target.value)">
        <option value="">Alle Käfige</option>
        <option v-for="c in availableCages" :key="c.CageId" :value="c.CageId">
              {{ c.CageNumber || `Käfig #${c.CageId}` }} - {{ c.Type || "—" }} (Raum: {{ c.Room?.RoomNumber || "—" }})
        </option>
      </select>
    </div>

    <div class="af-group">
      <label for="afSpecies">Spezies</label>
      <select id="afSpecies" :value="local.species" @change="update('species', $event.target.value)">
        <option value="">Alle Spezies</option>
        <option v-for="sp in availableSpecies" :key="sp" :value="sp">{{ sp }}</option>
      </select>
    </div>

    <div class="af-group">
      <label>&nbsp;</label>
      <button type="button" class="af-reset" @click="reset">↺ Filter zurücksetzen</button>
    </div>
  </div>
</template>

<script setup>
import { computed, ref, watch } from "vue"
import { formatDateTime } from "../services/helpers"

const props = defineProps({
  modelValue: { type: Object, required: true },
  animals: { type: Array, required: true },
  cols: { type: Number, default: 6 },
  dense: { type: Boolean, default: false },
})

const emit = defineEmits(["update:modelValue"])

const local = ref({ ...props.modelValue })

watch(
  () => props.modelValue,
  (v) => {
    local.value = { ...v }
  },
  { deep: true }
)

function update(field, value) {
  local.value[field] = value
  emit("update:modelValue", { ...local.value })
}

function reset() {
  local.value = {
    sex: "",
    line: "",
    birthDate: "",
    cage: "",
    species: "",
  }
  emit("update:modelValue", { ...local.value })
}

const availableLines = computed(() =>
  [...new Set(props.animals.map(a => a?.Line?.Name).filter(Boolean))].sort()
)

const availableBirthDates = computed(() =>
  [...new Set(props.animals.map(a => a?.BirthDate).filter(Boolean))].sort()
)

const availableCages = computed(() => {
  const cages = props.animals.map(a => a?.Cage).filter(Boolean)
  return [...new Map(cages.map(c => [c.CageId, c])).values()]
})

const availableSpecies = computed(() =>
  [...new Set(props.animals.map(a => a?.Species?.Name).filter(Boolean))].sort()
)

const gridStyle = computed(() => ({
  "--af-cols": String(Math.max(1, Math.min(props.cols, 6))),
  "--af-pad": props.dense ? "10px" : "15px",
}))
</script>

<style scoped>
.af {
  box-sizing: border-box;
  width: 100%;
  display: grid;
  grid-template-columns: repeat(var(--af-cols, 6), minmax(0, 1fr));
  gap: 16px;
  padding: var(--af-pad, 15px);
  background: #f9fbfc;
  border: 1px solid #d6e1e8;
  border-radius: 8px;
}

.af * {
  box-sizing: border-box;
}

.af-group {
  display: flex;
  flex-direction: column;
  min-width: 0;
}

.af-group label {
  font-size: 13px;
  font-weight: 600;
  color: #003a57;
  margin-bottom: 6px;
}

.af select {
  width: 100%;
  min-width: 0;
  padding: 10px;
  border: 1px solid #c4d3df;
  border-radius: 6px;
  background: #fff;
  font-size: 14px;
  outline: none;
  transition: border-color .2s, box-shadow .2s;
}

.af select:focus {
  border-color: #0074a6;
  box-shadow: 0 0 0 2px rgba(0,116,166,.15);
}

.af-reset {
  width: 100%;
  padding: 10px 12px;
  border-radius: 6px;
  border: 1px solid #b8c6d1;
  background: #ffffff;
  cursor: pointer;
  transition: .2s ease;
  color: #003a57;
  font-weight: 500;
}

.af-reset:hover {
  background: #e9f1f6;
  border-color: #89a7b9;
}

/* responsive kırılımlar */
@media (max-width: 1050px) {
  .af { grid-template-columns: repeat(3, minmax(0, 1fr)); }
}
@media (max-width: 650px) {
  .af { grid-template-columns: repeat(2, minmax(0, 1fr)); }
}
@media (max-width: 450px) {
  .af { grid-template-columns: 1fr; }
}
</style>
