<template>
  <AppLayout>
    <PageHeaderCard
      title="Behandlung innerhalb eines Projekt/Versuchs anlegen"
      subtitle="Neue Behandlung innerhalb eines Projekt/Versuchs hinzufügen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Behandlungen', to: '/treatments' },
        { label: 'Behandlungen innerhalb eines Projekt/Versuchs', to: '/treatmentsintern' },
        { label: 'Neue Behandlung' }
      ]"
    />

    <div class="content card mx-auto">
      <div class="card-section header">
        <h2>Behandlungsplan (intern)</h2>
        <p class="text-sm text-gray-600">
          Einzeldokumentation bei Auffälligkeiten – Zentrale Versuchstierhaltung der Freien Universität Berlin
        </p>
      </div>

      <form @submit.prevent="submitForm">
        <div class="form-grid">
          <div class="form-item">
            <label>Tierart (Linie):</label>
            <input v-model="form.tierart" type="text" required />
          </div>

          <div class="form-item">
            <label>Versuchsnummer:</label>
            <input v-model="form.versuchsnummer" type="text" />
          </div>

          <div class="form-item">
            <label>Versuchsleiter:</label>
            <input v-model="form.versuchsleiter" type="text" />
          </div>

          <div class="form-item">
            <label>Tel. (Versuchsleiter):</label>
            <input v-model="form.tel_versuchsleiter" type="tel" />
          </div>

          <div class="form-item">
            <label>Verantwortlicher:</label>
            <input v-model="form.verantwortlicher" type="text" />
          </div>

          <div class="form-item">
            <label>Tel. (Verantwortlicher):</label>
            <input v-model="form.tel_verantwortlicher" type="tel" />
          </div>

          <div class="form-item">
            <label>Tiernummer:</label>
            <input v-model="form.tiernummer" type="text" />
          </div>

          <div class="form-item">
            <label>Geburtsdatum:</label>
            <input v-model="form.geburtsdatum" type="date" />
          </div>

          <div class="form-item">
            <label>ggf. Ankunftsdatum:</label>
            <input v-model="form.ankunftsdatum" type="date" />
          </div>

          <div class="form-item">
            <label>Geschlecht:</label>
            <div class="sex-radio">
              <label><input type="radio" value="männlich" v-model="form.geschlecht" /> ♂</label>
              <label><input type="radio" value="weiblich" v-model="form.geschlecht" /> ♀</label>
            </div>
          </div>

          <div class="form-item full">
            <label>Bemerkungen (Infektion, vorangegangenes Bluten …):</label>
            <textarea v-model="form.bemerkungen" rows="2"></textarea>
          </div>

          <div class="form-item full">
            <label>Auffälligkeit / Symptome:</label>
            <textarea v-model="form.symptome" rows="2"></textarea>
          </div>

          <div class="form-item">
            <label>Behandelnder Tierarzt:</label>
            <input v-model="form.tierarzt" type="text" />
          </div>

          <div class="form-item">
            <label>Diagnose:</label>
            <input v-model="form.diagnose" type="text" />
          </div>

          <div class="form-item full">
            <label>Behandlungsanordnung:</label>
            <textarea v-model="form.behandlungsanordnung" rows="3"></textarea>
          </div>

          <div class="form-item full">
            <label>Abschlussuntersuchung:</label>
            <textarea v-model="form.abschlussuntersuchung" rows="3"></textarea>
          </div>
        </div>

        <div class="treatment-table">
          <h3>Behandlungsverlauf</h3>
          <table>
            <thead>
              <tr>
                <th>Datum</th>
                <th>Behandlung & Kürzel</th>
                <th>Bemerkungen</th>
                <th>Morgens</th>
                <th>Mittags</th>
                <th>Abends</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(entry, index) in form.behandlungen" :key="index">
                <td><input type="date" v-model="entry.datum" /></td>
                <td><input type="text" v-model="entry.behandlung" /></td>
                <td><input type="text" v-model="entry.bemerkung" /></td>
                <td><input type="checkbox" v-model="entry.morgens" /></td>
                <td><input type="checkbox" v-model="entry.mittags" /></td>
                <td><input type="checkbox" v-model="entry.abends" /></td>
              </tr>
            </tbody>
          </table>

          <button class="btn add-row" type="button" @click="addRow">+ Zeile hinzufügen</button>
        </div>

        <div class="form-actions">
          <button class="btn save" type="submit">💾 Speichern</button>
          <button class="btn cancel" type="button" @click="resetForm">🔄 Zurücksetzen</button>
        </div>
      </form>
    </div>
  </AppLayout>
</template>

<script setup>
import { reactive } from "vue"
import AppLayout from "../components/AppLayout.vue"
import PageHeaderCard from "../components/PageHeaderCard.vue"

const form = reactive({
  tierart: "",
  versuchsnummer: "",
  versuchsleiter: "",
  tel_versuchsleiter: "",
  verantwortlicher: "",
  tel_verantwortlicher: "",
  tiernummer: "",
  geburtsdatum: "",
  ankunftsdatum: "",
  geschlecht: "",
  bemerkungen: "",
  symptome: "",
  tierarzt: "",
  diagnose: "",
  behandlungsanordnung: "",
  abschlussuntersuchung: "",
  behandlungen: [
    { datum: "", behandlung: "", bemerkung: "", morgens: false, mittags: false, abends: false }
  ]
})

function addRow() {
  form.behandlungen.push({ datum: "", behandlung: "", bemerkung: "", morgens: false, mittags: false, abends: false })
}

function submitForm() {
  console.log("➡️ Gesendete Daten:", JSON.stringify(form, null, 2))
  alert("Behandlungsplan erfolgreich gespeichert (siehe Konsole).")
}

function resetForm() {
  Object.keys(form).forEach(k => {
    if (k === "behandlungen") form.behandlungen = []
    else form[k] = ""
  })
}
</script>

<style scoped>
.content {
  position: relative;
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  margin: 20px auto;
}

.card-section.header {
  border-bottom: 1px solid #e0e7ef;
  margin-bottom: 12px;
}
.card-section.header h2 {
  font-size: 20px;
  color: #004264;
  font-weight: 700;
}

.form-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px 24px;
}

.form-item {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

label {
  font-size: 13px;
  font-weight: 600;
  color: #004264;
}

input,
select,
textarea {
  border: 1px solid #ccd9e2;
  border-radius: 6px;
  padding: 6px 8px;
  font-size: 13px;
  transition: border-color 0.2s, box-shadow 0.2s;
}
input:focus,
select:focus,
textarea:focus {
  outline: none;
  border-color: #004264;
  box-shadow: 0 0 0 2px rgba(0, 66, 100, 0.15);
}
textarea {
  resize: vertical;
}

.sex-radio {
  display: flex;
  gap: 12px;
  align-items: center;
}

.treatment-table {
  margin-top: 30px;
}
.treatment-table h3 {
  font-size: 15px;
  font-weight: 700;
  color: #004264;
  margin-bottom: 8px;
}
.treatment-table table {
  width: 100%;
  border-collapse: collapse;
}
.treatment-table th,
.treatment-table td {
  border: 1px solid #ccd9e2;
  padding: 6px;
  font-size: 12px;
  text-align: left;
}
.treatment-table th {
  background: #f5f8fa;
  color: #004264;
}
.treatment-table input[type="text"],
.treatment-table input[type="date"] {
  width: 100%;
  border: none;
  font-size: 12px;
  background: transparent;
}
.treatment-table input[type="checkbox"] {
  width: 16px;
  height: 16px;
}

.btn.add-row {
  margin-top: 8px;
  font-size: 13px;
  color: #004264;
  background: #f0f6f9;
  border: 1px solid #ccd9e2;
  border-radius: 6px;
  padding: 5px 10px;
  cursor: pointer;
}
.btn.add-row:hover {
  background: #004264;
  color: white;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 16px;
}

.btn {
  border: 1px solid #004264;
  border-radius: 6px;
  padding: 6px 12px;
  font-size: 13px;
  font-weight: 600;
  color: #004264;
  background: white;
  cursor: pointer;
  transition: all 0.2s;
}
.btn.save {
  background: #004264;
  color: white;
}
.btn.save:hover {
  background: #00608f;
}
.btn.cancel {
  border-color: #b00020;
  color: #b00020;
}
.btn.cancel:hover {
  background: #b00020;
  color: white;
}

@media (max-width: 768px) {
  .form-grid {
    grid-template-columns: 1fr;
  }
}
</style>
