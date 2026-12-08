import axios, { type AxiosError, type InternalAxiosRequestConfig } from 'axios'
import type { ApiProblem } from '@/types/api'

export const http = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000',
  headers: { Accept: 'application/json' },
})

let onUnauthorized: (() => void) | undefined
const tokenStorageKey = 'blue-contacts.token'
export const sessionIdStorageKey = 'blue-contacts.session-id'
type SessionScopedRequestConfig = InternalAxiosRequestConfig & {
  sessionId?: string
}

function isPublicAuthRequest(config: InternalAxiosRequestConfig) {
  return /^\/api\/auth\/(login|register)(?:[/?]|$)/.test(config.url ?? '')
}

export function setUnauthorizedHandler(handler: () => void) {
  onUnauthorized = handler
}
export type ProblemContext = 'login' | 'register' | 'contact' | 'generic'

export function problemMessage(
  error: unknown,
  context: ProblemContext = 'generic',
) {
  const axiosError = error as AxiosError<ApiProblem>
  const status =
    axiosError.response?.status ?? axiosError.response?.data?.status

  if (!axiosError.response) return 'Não foi possível conectar ao servidor.'

  if (status === 401)
    return context === 'login'
      ? 'E-mail ou senha incorretos.'
      : 'Sua sessão expirou. Entre novamente.'
  if (status === 404) return 'Não foi possível encontrar este contato.'
  if (status === 409)
    return context === 'register'
      ? 'Já existe uma conta cadastrada com este e-mail.'
      : 'Já existe um contato com este e-mail na sua agenda.'
  if (status === 503)
    return 'Serviço temporariamente indisponível. Tente novamente.'
  if (status && status >= 500)
    return 'Ocorreu um erro inesperado. Tente novamente.'

  return 'Não foi possível concluir a operação.'
}
http.interceptors.request.use((config) => {
  const token = sessionStorage.getItem(tokenStorageKey)
  const sessionId = sessionStorage.getItem(sessionIdStorageKey)
  if (token && sessionId && !isPublicAuthRequest(config)) {
    const sessionScopedConfig = config as SessionScopedRequestConfig
    config.headers.Authorization = `Bearer ${token}`
    sessionScopedConfig.sessionId = sessionId
  }
  return config
})
http.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    const requestSessionId = (
      error.config as SessionScopedRequestConfig | undefined
    )?.sessionId
    if (
      error.response?.status === 401 &&
      requestSessionId &&
      sessionStorage.getItem(sessionIdStorageKey) === requestSessionId
    )
      onUnauthorized?.()
    return Promise.reject(error)
  },
)
