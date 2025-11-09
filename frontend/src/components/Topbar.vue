<template>
  <nav class="navbar navbar-expand-lg custom-navbar">
    <div class="container-fluid d-flex justify-content-between align-items-center no-padding">

      <div class="d-flex align-items-center">
        <img 
          class="versutrack-logo me-3"
          src="../assets/versutrack_logo.png" 
          alt="VersuTrack Logo"
        >
        <RouterLink class="nav-link text-white" to="/dashboard">Startseite</RouterLink>
      </div>

      <div class="d-flex align-items-center gap-4 middle-section">

      </div>

      <div class="logout-section">
        <a class="nav-link logout-link" href="#" @click.prevent="logout">Abmelden</a>
      </div>
    </div>
  </nav>
</template>

<script setup>
import { useRouter, RouterLink } from "vue-router"
import AuthService from "../services/auth.service"

const router = useRouter()

function logout() {
  AuthService.logout()
  router.push("/login")
}
</script>

<style scoped>
.custom-navbar {
  background-color: #004264;
  padding: 0;
}

.no-padding {
  padding: 0 !important;
}

.versutrack-logo {
  max-height: 70px;
  background-color: white;
  border-radius: 4px;
}

.nav-link {
  color: white !important;
}

.middle-section {
  flex: 1;
  justify-content: center;
}

.logout-section {
  margin-right: 25px;
}

.logout-link {
  color: white !important;
  font-weight: 500;
  transition: color 0.2s ease;
}

.logout-link:hover {
  color: #bcd9eb !important;
}
</style>
