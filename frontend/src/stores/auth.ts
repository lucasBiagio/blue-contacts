import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { sessionIdStorageKey, http } from '@/services/http'
import type { AuthResponse, AuthUser } from '@/types/api'

const tokenKey = 'blue-contacts.token'
const userKey = 'blue-contacts.user'

function createSessionId() {
  return globalThis.crypto?.randomUUID?.() ?? `${Date.now()}-${Math.random()}`
}

export const useAuthStore = defineStore('auth', () => {
  const token = ref(sessionStorage.getItem(tokenKey) ?? '')
  const user = ref<AuthUser | null>(
    JSON.parse(sessionStorage.getItem(userKey) ?? 'null'),
  )
  const ready = ref(false)
  if (token.value && !sessionStorage.getItem(sessionIdStorageKey))
    sessionStorage.setItem(sessionIdStorageKey, createSessionId())
  let sessionGeneration = 0
  const isAuthenticated = computed(() => Boolean(token.value && user.value))

  function saveSession(response: AuthResponse) {
    sessionGeneration++
    token.value = response.accessToken
    user.value = response.user
    sessionStorage.setItem(tokenKey, response.accessToken)
    sessionStorage.setItem(userKey, JSON.stringify(response.user))
    sessionStorage.setItem(sessionIdStorageKey, createSessionId())
  }

  function clearSession() {
    sessionGeneration++
    token.value = ''
    user.value = null
    sessionStorage.removeItem(tokenKey)
    sessionStorage.removeItem(userKey)
    sessionStorage.removeItem(sessionIdStorageKey)
  }

  async function login(email: string, password: string) {
    const { data } = await http.post<AuthResponse>('/api/auth/login', {
      email,
      password,
    })
    saveSession(data)
  }

  async function register(email: string, password: string) {
    const { data } = await http.post<AuthResponse>('/api/auth/register', {
      email,
      password,
    })
    saveSession(data)
  }

  async function restore() {
    const generation = sessionGeneration
    try {
      if (token.value) {
        const { data } = await http.get<AuthUser>('/api/auth/me')
        if (generation !== sessionGeneration) return
        user.value = data
        sessionStorage.setItem(userKey, JSON.stringify(data))
      }
    } catch {
      if (generation === sessionGeneration) clearSession()
    } finally {
      if (generation === sessionGeneration) ready.value = true
    }
  }
  return {
    token,
    user,
    ready,
    isAuthenticated,
    login,
    register,
    restore,
    clearSession,
  }
})
