<template>
  <AppLayout>
    <div class="content card mx-auto lang-card">
      <h3 class="mb-3">{{ $t("language") }}</h3>
      <p class="mb-4">{{ $t("selectLanguage") }}</p>

      <div class="language-options">
        <label>
          <input type="radio" value="de" v-model="selectedLang" />
          {{ $t("german") }}
        </label>
        <!-- <label>
          <input type="radio" value="tr" v-model="selectedLang" />
          {{ $t("turkish") }}
        </label> -->
        <label>
          <input type="radio" value="en" v-model="selectedLang" />
          {{ $t("english") }}
        </label>
      </div>

      <button class="btn save-btn mt-4" @click="saveLanguage">{{ $t("save") }}</button>
    </div>
  </AppLayout>
</template>

<script setup>
import { ref } from "vue"
import { useI18n } from "vue-i18n"
import AppLayout from "./AppLayout.vue"

const { locale } = useI18n()
const selectedLang = ref(locale.value)

function saveLanguage() {
  locale.value = selectedLang.value
  localStorage.setItem("lang", selectedLang.value)
  alert("Sprache gespeichert! / Dil kaydedildi! / Language saved!")
}
</script>

<style scoped>
.lang-card {
  max-width: 500px;
  margin-top: 60px;
  background: #fff;
  border-radius: 10px;
  box-shadow: 0 4px 10px rgba(0, 66, 100, 0.1);
  padding: 30px;
}

.language-options {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.language-options label {
  font-size: 15px;
  color: #004264;
  font-weight: 500;
}

input[type="radio"] {
  margin-right: 8px;
  accent-color: #004264;
}

.btn.save-btn {
  border: 1px solid #004264;
  background: white;
  color: #004264;
  padding: 8px 16px;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
}
.btn.save-btn:hover {
  background: #004264;
  color: white;
}
</style>
