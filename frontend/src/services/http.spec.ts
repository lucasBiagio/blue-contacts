import { describe, expect, it } from 'vitest'
import { problemMessage } from './http'

describe('problemMessage', () => {
  it('localizes conflicts and invalid credentials by operation context', () => {
    const conflict = {
      response: {
        status: 409,
        data: {
          status: 409,
          title: 'Conflict.',
          detail:
            'A contact with this email already exists in your address book.',
        },
      },
    }
    const credentials = {
      response: {
        status: 401,
        data: { status: 401, title: 'Invalid credentials.' },
      },
    }

    expect(problemMessage(conflict, 'contact')).toBe(
      'Já existe um contato com este e-mail na sua agenda.',
    )
    expect(problemMessage(conflict, 'register')).toBe(
      'Já existe uma conta cadastrada com este e-mail.',
    )
    expect(problemMessage(credentials, 'login')).toBe(
      'E-mail ou senha incorretos.',
    )
  })

  it('uses safe infrastructure messages without exposing response detail', () => {
    expect(problemMessage(new Error('network'), 'contact')).toBe(
      'Não foi possível conectar ao servidor.',
    )
    expect(
      problemMessage(
        { response: { status: 503, data: { detail: 'Internal' } } },
        'contact',
      ),
    ).toBe('Serviço temporariamente indisponível. Tente novamente.')
  })
})
