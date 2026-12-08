import {
  AxiosError,
  type AxiosResponse,
  type InternalAxiosRequestConfig,
} from 'axios'
import { afterEach, beforeEach, describe, expect, it } from 'vitest'
import { http, problemMessage, setUnauthorizedHandler } from './http'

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

const tokenKey = 'blue-contacts.token'
const sessionKey = 'blue-contacts.session-id'
const defaultAdapter = http.defaults.adapter

function setSession(token: string, sessionId: string) {
  sessionStorage.setItem(tokenKey, token)
  sessionStorage.setItem(sessionKey, sessionId)
}

function createUnauthorizedError(config: InternalAxiosRequestConfig) {
  const response: AxiosResponse = {
    config,
    data: {},
    headers: {},
    status: 401,
    statusText: 'Unauthorized',
  }
  return new AxiosError('Unauthorized', 'ERR_BAD_REQUEST', config, {}, response)
}

function arrangePendingUnauthorizedResponse() {
  let resolveAdapterConfig!: (config: InternalAxiosRequestConfig) => void
  let rejectResponse!: () => void
  const adapterConfig = new Promise<InternalAxiosRequestConfig>((resolve) => {
    resolveAdapterConfig = resolve
  })

  http.defaults.adapter = (config) => {
    resolveAdapterConfig(config)
    return new Promise((_, reject) => {
      rejectResponse = () => reject(createUnauthorizedError(config))
    })
  }

  return { adapterConfig, rejectResponse: () => rejectResponse() }
}

describe('HTTP unauthorized session handling', () => {
  let unauthorizedCalls: number

  beforeEach(() => {
    sessionStorage.clear()
    unauthorizedCalls = 0
    setUnauthorizedHandler(() => {
      unauthorizedCalls += 1
    })
  })

  afterEach(() => {
    http.defaults.adapter = defaultAdapter
  })

  it('ends the currently originating session on HTTP 401', async () => {
    setSession('token-a', 'session-a')
    const response = arrangePendingUnauthorizedResponse()
    const request = http.get('/api/contacts')
    await response.adapterConfig

    response.rejectResponse()
    await expect(request).rejects.toBeInstanceOf(AxiosError)

    expect(unauthorizedCalls).toBe(1)
  })

  it('does not end a newer session for a HTTP 401 from an earlier session', async () => {
    setSession('token-a', 'session-a')
    const response = arrangePendingUnauthorizedResponse()
    const request = http.get('/api/contacts')
    await response.adapterConfig
    setSession('token-b', 'session-b')

    response.rejectResponse()
    await expect(request).rejects.toBeInstanceOf(AxiosError)

    expect(unauthorizedCalls).toBe(0)
  })

  it('does not end an existing session for invalid public login credentials', async () => {
    setSession('token-b', 'session-b')
    const response = arrangePendingUnauthorizedResponse()
    const request = http.post('/api/auth/login', {
      email: 'person@example.test',
      password: 'wrong',
    })
    await response.adapterConfig

    response.rejectResponse()
    await expect(request).rejects.toBeInstanceOf(AxiosError)

    expect(unauthorizedCalls).toBe(0)
  })

  it('does not end a session for a HTTP 401 from an unauthenticated request', async () => {
    const response = arrangePendingUnauthorizedResponse()
    const request = http.get('/api/public')
    await response.adapterConfig

    response.rejectResponse()
    await expect(request).rejects.toBeInstanceOf(AxiosError)

    expect(unauthorizedCalls).toBe(0)
  })
})
