import { create } from 'zustand'

const STORAGE_KEY = 'centerapp.auth'

function loadInitial() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    return raw ? JSON.parse(raw) : null
  } catch {
    return null
  }
}

const initial = loadInitial()

export const useAuthStore = create((set, get) => ({
  token: initial?.token ?? null,
  user: initial?.user ?? null,

  isAuthenticated: () => !!get().token,

  login: (authResponse) => {
    const { token, user } = authResponse
    localStorage.setItem(STORAGE_KEY, JSON.stringify({ token, user }))
    set({ token, user })
  },

  updateUser: (user) => {
    const { token } = get()
    localStorage.setItem(STORAGE_KEY, JSON.stringify({ token, user }))
    set({ user })
  },

  logout: () => {
    localStorage.removeItem(STORAGE_KEY)
    set({ token: null, user: null })
  },
}))
