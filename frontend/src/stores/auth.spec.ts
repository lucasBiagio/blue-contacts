import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { http } from '@/services/http'
import { useAuthStore } from './auth'

vi.mock('@/services/http', () => ({
  http: {
    get: vi.fn(),
    post: vi.fn(),
  },
  sessionIdStorageKey: 'blue-contacts.session-id',
}))

const mockedHttp = vi.mocked(http)
const session = {
  accessToken: 'test-token',
  expiresAtUtc: '2026-12-08T00:00:00Z',
  user: { id: 'user-1', email: 'person@example.test' },
}

describe('auth store', () => {
  beforeEach(() => {
    sessionStorage.clear()
    setActivePinia(createPinia())
    vi.clearAllMocks()
  })

  it('persists a login and clears all session data on logout', async () => {
    mockedHttp.post.mockResolvedValueOnce({ data: session } as never)
    const auth = useAuthStore()

    await auth.login('person@example.test', 'Password123')

    expect(auth.isAuthenticated).toBe(true)
    expect(sessionStorage.getItem('blue-contacts.token')).toBe('test-token')
    expect(
      JSON.parse(sessionStorage.getItem('blue-contacts.user') ?? '{}'),
    ).toEqual(session.user)
    expect(sessionStorage.getItem('blue-contacts.session-id')).not.toBeNull()

    auth.clearSession()

    expect(auth.isAuthenticated).toBe(false)
    expect(sessionStorage.getItem('blue-contacts.token')).toBeNull()
    expect(sessionStorage.getItem('blue-contacts.user')).toBeNull()
    expect(sessionStorage.getItem('blue-contacts.session-id')).toBeNull()
  })

  it('does not restore a stale response after logout', async () => {
    mockedHttp.post.mockResolvedValueOnce({ data: session } as never)
    let resolveMe: ((value: unknown) => void) | undefined
    mockedHttp.get.mockImplementationOnce(
      () =>
        new Promise((resolve) => {
          resolveMe = resolve
        }) as never,
    )
    const auth = useAuthStore()
    await auth.login('person@example.test', 'Password123')

    const pendingRestore = auth.restore()
    auth.clearSession()
    resolveMe?.({ data: session.user })
    await pendingRestore

    expect(auth.isAuthenticated).toBe(false)
    expect(auth.user).toBeNull()
    expect(sessionStorage.getItem('blue-contacts.token')).toBeNull()
    expect(sessionStorage.getItem('blue-contacts.user')).toBeNull()
  })
})
