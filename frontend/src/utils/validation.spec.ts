import { describe, expect, it } from 'vitest'
import {
  emailError,
  passwordError,
  contactNameError,
  contactPhoneError,
} from './validation'

describe('form validation helpers', () => {
  it('returns a specific error for invalid email and clears it after correction', () => {
    expect(emailError('')).toBe('Informe seu e-mail.')
    expect(emailError('ana@')).toBe('Informe um e-mail válido.')
    expect(emailError('ana@example.com')).toBe('')
  })

  it('matches the password requirements enforced by the API', () => {
    expect(passwordError('')).toBe('Informe sua senha.')
    expect(passwordError('ab1')).toBe(
      'A senha precisa ter pelo menos 8 caracteres.',
    )
    expect(passwordError('abcdefgh1')).toBe(
      'A senha precisa conter uma letra maiúscula.',
    )
    expect(passwordError('ABCDEFGH1')).toBe(
      'A senha precisa conter uma letra minúscula.',
    )
    expect(passwordError('Abcdefgh')).toBe('A senha precisa conter um número.')
    expect(passwordError('Abcdefg1')).toBe('')
  })

  it('validates contact name and Brazilian phone values', () => {
    expect(contactNameError('A')).toBe(
      'Informe um nome com pelo menos 2 caracteres.',
    )
    expect(contactNameError('A'.repeat(101))).toBe(
      'O nome deve ter no máximo 100 caracteres.',
    )
    expect(contactNameError('Ana Silva')).toBe('')
    expect(contactPhoneError('199999999')).toBe(
      'Informe um telefone válido com DDD.',
    )
    expect(contactPhoneError('19999999999')).toBe('')
  })
})
