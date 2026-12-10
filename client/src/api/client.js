import axios from "axios";
import { useAuthStore } from "../store/authStore";

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || "/api",
});

api.interceptors.request.use((config) => {
  const token = useAuthStore.getState().token;
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error?.response?.status;
    if (status === 401) {
      useAuthStore.getState().logout();
    }
    if (status === 451) {
      // License not activated — surface a dedicated flag the UI can react to.
      error.licenseRequired = true;
      error.machineFingerprint = error?.response?.data?.machineFingerprint;
    }
    return Promise.reject(error);
  },
);

export function apiErrorMessage(
  error,
  fallback = "Something went wrong. Please try again.",
) {
  return error?.response?.data?.message || fallback;
}
