<template>
  <AppLayout>
    <PageHeaderCard
      title="Behandlung außerhalb eines Projekts/Versuchs anlegen"
      subtitle="Neue Behandlung hinzufügen"
      :breadcrumbs="[
        { label: 'Startseite', to: '/dashboard' },
        { label: 'Behandlungen', to: '/treatments' },
        { label: 'Behandlungen außerhalb eines Projekts/Versuchs', to: '/treatmentsextern' },
        { label: 'neue Behandlung anlegen' }
      ]"
    />

    <div class="content card mx-auto">
      <div class="card-section header">
        <h2>Arzneimittelanwendung im Therapiefall</h2>
        <p class="text-sm text-gray-600">
          Medikamentenbestand aus der TÄH 052300 (G89) – für jedes Medikament gesondert auszufüllen
        </p>
      </div>

      <form @submit.prevent="submitForm">
        <div class="form-grid">

          <div class="form-item">
            <label>Anwendende Arbeitsgruppe / Institut:</label>
            <input v-model="form.institut" type="text" required />
          </div>

          <div class="form-item">
            <label>Projektnummer:</label>
            <input v-model="form.projektnummer" type="text" />
          </div>

          <div class="form-item">
            <label>Tierart:</label>
            <input v-model="form.tierart" type="text" />
          </div>

          <div class="form-item">
            <label>Raum-Nummer / Tier-ID / Anzahl zu behandelnde Tiere:</label>
            <input v-model="form.tierinfo" type="text" />
          </div>

          <div class="form-item">
            <label>Untersuchungsdatum:</label>
            <input v-model="form.untersuchungsdatum" type="date" />
          </div>

          <div class="form-item">
            <label>Diagnose:</label>
            <textarea v-model="form.diagnose" rows="2"></textarea>
          </div>

          <div class="form-item">
            <label>Arzneimittelbezeichnung:</label>
            <input v-model="form.arzneimittel" type="text" />
          </div>

          <div class="form-item">
            <label>Inventarnummer (gelbes Klebchen):</label>
            <input v-model="form.inventarnummer" type="text" />
          </div>

          <div class="form-item">
            <label>Chargennummer / MHD / neues MHD nach Anbruch:</label>
            <input v-model="form.chargeninfo" type="text" />
          </div>

          <div class="form-item">
            <label>Umwidmungsstufe:</label>
            <select v-model="form.umwidmungsstufe">
              <option value="">Bitte auswählen</option>
              <option value="1">Stufe 1 – zugelassenes TAM aus D/EU</option>
              <option value="2">Stufe 2 – zugelassenes HM aus D/EU</option>
              <option value="3">Stufe 3 – Zubereitung nach Verschreibung</option>
              <option value="4">Stufe 4 – TAM aus Drittstaat</option>
            </select>
          </div>

          <div class="form-item full">
            <label>Behandlungsanweisung (Dosierung pro Tier/Tag, Dauer der Anwendung):</label>
            <textarea v-model="form.behandlungsanweisung" rows="3"></textarea>
          </div>

          <div class="form-item">
            <label>Entnommene Menge:</label>
            <input v-model="form.menge" type="text" />
          </div>

          <div class="form-item">
            <label>Anwendungsdatum:</label>
            <input v-model="form.anwendungsdatum" type="date" />
          </div>

          <div class="form-item full">
            <label>Name und Unterschrift (behandelnder Tierarzt):</label>
            <input v-model="form.tierarzt" type="text" />
          </div>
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
  institut: "",
  projektnummer: "",
  tierart: "",
  tierinfo: "",
  untersuchungsdatum: "",
  diagnose: "",
  arzneimittel: "",
  inventarnummer: "",
  chargeninfo: "",
  umwidmungsstufe: "",
  behandlungsanweisung: "",
  menge: "",
  anwendungsdatum: "",
  tierarzt: ""
})

function submitForm() {
  console.log("➡️ Gesendete Daten:", JSON.stringify(form, null, 2))
  alert("Formulardaten erfolgreich gespeichert (siehe Konsole).")
}

function resetForm() {
  Object.keys(form).forEach(k => (form[k] = ""))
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
.btn:hover {
  background: #004264;
  color: white;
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
