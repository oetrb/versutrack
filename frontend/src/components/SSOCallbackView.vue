<template>
  <div class="callback">
    <h2>🔐 Anmeldung wird verarbeitet...</h2>
  </div>
</template>

<script setup>
import { useRouter, useRoute } from "vue-router"

const router = useRouter()
const route = useRoute()

const token = route.query.token

if (token) {
  localStorage.setItem("token", token)
} else {
  alert("❌ Kein Token erhalten – Login fehlgeschlagen.")
  router.push("/login")
}
</script>
