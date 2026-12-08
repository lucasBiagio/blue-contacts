import { describe, expect, it } from 'vitest'
import { formatBrazilianPhone, normalizeBrazilianPhone } from './phone'

describe('Brazilian phone helpers', () => {
  it('formats valid landline and mobile values', () => {
    expect(formatBrazilianPhone('1933334444')).toBe('(19) 3333-4444')
    expect(formatBrazilianPhone('19999999999')).toBe('(19) 99999-9999')
  })

  it('normalizes only supported phone punctuation and rejects invalid characters', () => {
    expect(normalizeBrazilianPhone('(19) 99999-9999')).toBe('19999999999')
    expect(normalizeBrazilianPhone('19 3333-4444')).toBe('1933334444')
    expect(normalizeBrazilianPhone('19 9999a9999')).toBeNull()
  })
})
