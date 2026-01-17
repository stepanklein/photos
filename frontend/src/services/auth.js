import { reactive } from "vue";
import axios from "axios";

const KEY = "photos_host_token";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
});

export const authState = reactive({
  token: localStorage.getItem(KEY) || "",

  isAuthenticated() {
    return !!this.token;
  },

  getToken() {
    return this.token;
  },

  setToken(token) {
    this.token = token || "";
    if (this.token) localStorage.setItem(KEY, this.token);
    else localStorage.removeItem(KEY);
  },

  logout() {
    this.setToken("");
  },
});

export async function login(username, password) {
  try{
    const res = await api.post("/api/Auth", { username, password });
    if(res.status === 200){
      const token = res.data.trim();
      authState.setToken(token);
      return true;
    } 
  }
  catch(err)
  {
    console.log(err);
    return false;
  }
   return false;
}
