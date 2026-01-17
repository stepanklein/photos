import axios from "axios";
import {authState} from "./auth"

export const UrlBase = import.meta.env.VITE_API_BASE_URL;

const api = axios.create({
  baseURL: UrlBase,
});

api.interceptors.request.use((config) => {
  const token = authState.getToken();
  if (token) {
    config.headers = config.headers || {};
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  (r) => r,
  (err) => {
    if (err?.response?.status === 401) {
      authState.logout();
    }
    return Promise.reject(err);
  }
);

export default api;
