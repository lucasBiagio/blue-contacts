const allowedPhoneCharacters = /^[\d\s()-]*$/

export function normalizeBrazilianPhone(value: string): string | null {
  if (!allowedPhoneCharacters.test(value)) return null

  const digits = value.replace(/\D/g, '')
  if (digits.length !== 10 && digits.length !== 11) return null
  if (digits.startsWith('0')) return null

  return digits
}

export function formatBrazilianPhone(value: string): string {
  const digits = value.replace(/\D/g, '').slice(0, 11)
  if (digits.length <= 2) return digits ? `(${digits}` : ''
  if (digits.length <= 6) return `(${digits.slice(0, 2)}) ${digits.slice(2)}`
  if (digits.length <= 10)
    return `(${digits.slice(0, 2)}) ${digits.slice(2, 6)}-${digits.slice(6)}`

  return `(${digits.slice(0, 2)}) ${digits.slice(2, 7)}-${digits.slice(7)}`
}
