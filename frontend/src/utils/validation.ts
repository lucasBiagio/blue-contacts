import { normalizeBrazilianPhone } from './phone'

const emailPattern = /^\S+@\S+\.\S+$/

export function emailError(value: string): string {
  if (!value.trim()) return 'Informe seu e-mail.'
  return emailPattern.test(value.trim()) ? '' : 'Informe um e-mail válido.'
}

export function passwordError(value: string): string {
  if (!value) return 'Informe sua senha.'
  if (value.length < 8) return 'A senha precisa ter pelo menos 8 caracteres.'
  if (!/[A-Z]/.test(value)) return 'A senha precisa conter uma letra maiúscula.'
  if (!/[a-z]/.test(value)) return 'A senha precisa conter uma letra minúscula.'
  if (!/\d/.test(value)) return 'A senha precisa conter um número.'
  return ''
}

export function contactNameError(value: string): string {
  const name = value.trim()
  if (name.length < 2) return 'Informe um nome com pelo menos 2 caracteres.'
  if (name.length > 100) return 'O nome deve ter no máximo 100 caracteres.'
  return ''
}

export function contactPhoneError(value: string): string {
  return normalizeBrazilianPhone(value)
    ? ''
    : 'Informe um telefone válido com DDD.'
}
