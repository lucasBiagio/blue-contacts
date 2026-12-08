import axios, { type AxiosError } from 'axios'
import type { ApiProblem } from '@/types/api'

export const http = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000',
  headers: { Accept: 'application/json' },
})

let onUnauthorized: (() => void) | undefined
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
  const token = sessionStorage.getItem('blue-contacts.token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})
http.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    if (
      error.response?.status === 401 &&
      sessionStorage.getItem('blue-contacts.token')
    )
      onUnauthorized?.()
    return Promise.reject(error)
  },
)
