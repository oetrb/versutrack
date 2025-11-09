import axios from "axios"

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL

class AuthService {
  async login(username, password) {
      return axios
          .post(`${API_BASE_URL}/Auth/login`, {
              Username: username,
              Password: password
          },
          /* {
            headers: {
            "Content-Type": "application/json",
            "Accept": "application/json",
            "X-Token-Issuer-Secret": "CHANGE_ME_LONG_RANDOM_AND_LONG",
            "Authorization": "Bearer CHANGE_ME_LONG_RANDOM_AND_LONG",
            },
          } */
        )
          .then(response => {
              if (response.data.AccessToken) {
                  localStorage.setItem("access_token", response.data.AccessToken)
                  axios.defaults.headers.common["Authorization"] = `Bearer ${response.data.AccessToken}`
              }

              return response.data;
          });
  }

  logout() {
    localStorage.removeItem("access_token")
    localStorage.removeItem("facility")
    localStorage.removeItem("location")
  }

  getToken() {
    return localStorage.getItem("access_token")
  }

  isAuthenticated() {
    return !!this.getToken()
  }
}

export default new AuthService()
