<template>
  <div class="page-container" :style="{ backgroundImage: `url(${bg})` }">
    <div class="overlay"></div>
    <div class="card">
      <img
        class="card-img-top"
        src="../assets/versutrack_logo.png"
        alt="VersuTrack Logo"
        style="width:100px; height:100px; margin: 10px auto 0 auto; display: block;"
      />
      <p class="text-center" style="font-size: 24px; font-weight: 600; color: #004264;">
        Willkommen bei VersuTrack
      </p>

      <div class="card-body">
        <p v-if="errorMessage" class="text-danger error-box mt-2" style="text-align: center;">{{ errorMessage }}</p>
        <form @submit.prevent="handleLogin">
          <div class="form-group position-relative">
            <img src="../assets/user.png" alt="User Icon" style="width:24px; height:24px; position: absolute; margin: 7px 10px 10px 10px;">
            <input
              v-model="username"
              type="text"
              class="form-control"
              placeholder="Benutzername"
              required
            />
          </div>
          <div class="form-group position-relative">
            <img src="../assets/padlock.png" alt="Password Icon" style="width:24px; height:24px; position: absolute; margin: 7px 10px 10px 10px;">
            <input
              v-model="password"
              :type="passwordFieldType"
              class="form-control"
              placeholder="Passwort"
              required
            />
            <img
              :src="passwordFieldType === 'password' ? eyeOpen : eyeClosed"
              class="password_toggle_img"
              @click="changeVisibility"
            />          
          </div>
          <button type="submit" class="loginbutton btn">Anmelden</button>
        </form>

        <div class="shibbolethlogin mt-3">
          <a>Oder:</a>
          <button type="button" class="shibbolethbutton btn" @click="handleSSOLogin">
            mit SSO anmelden
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from "vue"
import { useRouter } from "vue-router"
import AuthService from "../services/auth.service"
import bg from "../assets/versutrack_logo.png"

import eyeOpen from "../assets/eye.png"
import eyeClosed from "../assets/eyeclosed.png"

const username = ref("")
const password = ref("")
const errorMessage = ref("")
const router = useRouter()

const handleLogin = async () => {
  errorMessage.value = ""
  try {
    const res = await AuthService.login(username.value, password.value)
    console.log("Login erfolgreich:", res)
    router.push("/dashboard")
  } catch (err) {
      console.error(err)
      if (err.response?.status === 401) {
        errorMessage.value = "❌ Benutzername oder Passwort ist falsch."
      } else if (err.message.includes("Token")) {
        errorMessage.value = "⚠️ Token konnte nicht abgerufen werden."
      } else {
        errorMessage.value = "Fehler bei der Anmeldung. Bitte später erneut versuchen."
      }
  }
}

const handleSSOLogin = async () => {
  try {
    const ssoRes = await AuthService.loginWithSSO()
    const token = ssoRes?.token || ssoRes?.accessToken

    if (token) {
      router.push("/dashboard")
    } else {
      console.warn("⚠️ Kein Token erhalten:", ssoRes)
      errorMessage.value = "SSO-Authentifizierung fehlgeschlagen."
    }
  } catch (err) {
    console.error("SSO login failed:", err)
    errorMessage.value = "Fehler bei der SSO-Anmeldung."
  }
}

const passwordFieldType = ref("password")
const passwordToggleStyle = ref("password_toggle_img")

function changeVisibility() {
  if (passwordFieldType.value === "password") {
    passwordFieldType.value = "text"
    passwordToggleStyle.value = "password_toggle_img password_toggle_img_active"
  } else {
    passwordFieldType.value = "password"
    passwordToggleStyle.value = "password_toggle_img"
  }
}
</script>

<style scoped>
.page-container {
  display: flex;
  justify-content: center;
  align-items: center;
  height: 100vh;
  background-color: #f8f9fa;
  padding: 20px;
  background-image: url('@/assets/versutrack_logo.png');
  background-size: 70%;
  background-position: center;
  background-repeat: no-repeat;
}

.overlay {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 1;
}

.card {
  position: relative;
  z-index: 2;
  width: 100%;
  max-width: 400px;
  background: rgba(255, 255, 255, 255);
  border-radius: 12px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
}

.card-body {
  padding: 20px;
}

.form-group {
  margin-bottom: 15px;
  position: relative;
}

input.form-control::placeholder {
  color: #004264;
}

input.form-control {
  padding-left: 40px;
  border: #004264 2px solid;
}

.password_toggle_img {
  position: absolute;
  top: 50%;
  right: 10px;
  transform: translateY(-50%);
  cursor: pointer;
  width: 24px;
  height: 24px;
}

.loginbutton {
  background-color: #004264;
  color: white;
  width: 100%;
  margin-top: 10px;
  padding: 10px;
  border-radius: 6px;
  font-weight: 500;
}
.loginbutton:hover {
  background-color: white;
  color: #004264;
  border: 2px solid #004264;
}

.shibbolethbutton {
  background-color: #D9D9D9;
  color: #004264;
  width: 100%;
  padding: 10px;
  border-radius: 6px;
  font-weight: 500;
  margin-top: 25px;
}
.shibbolethbutton:hover {
  background-color: white;
  color: #004264;
  border: 2px solid #D9D9D9;
}

.error-box {
  background-color: #ffe6e6;
  color: #b30000;
  border: 2px solid #b30000;
  padding: 10px;
  border-radius: 6px;
  text-align: center;
  margin-top: 10px;
  font-weight: 500;
}
</style>
