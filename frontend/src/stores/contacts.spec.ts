import { beforeEach, describe, expect, it, vi } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { http } from '@/services/http'
import { useContactsStore } from './contacts'

vi.mock('@/services/http', () => ({
  http: {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    patch: vi.fn(),
    delete: vi.fn(),
  },
}))

const mockedHttp = vi.mocked(http)
const query = {
  page: 1,
  pageSize: 10,
  sortBy: 'name' as const,
  sortDirection: 'asc' as const,
}
const contact = {
  id: 'contact-1',
  name: 'Ana Silva',
  email: 'ana@example.test',
  phone: '19999999999',
  isFavorite: false,
  createdAtUtc: '2026-12-07T00:00:00Z',
  updatedAtUtc: '2026-12-07T00:00:00Z',
}

describe('contacts store', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.clearAllMocks()
  })

  it('uses server-side query parameters and ignores a response that completes after clear', async () => {
    let resolveRequest: ((value: unknown) => void) | undefined
    mockedHttp.get.mockImplementationOnce(
      () =>
        new Promise((resolve) => {
          resolveRequest = resolve
        }) as never,
    )
    const contacts = useContactsStore()

    const pendingLoad = contacts.load({ ...query, search: 'Ana' })
    expect(mockedHttp.get).toHaveBeenCalledWith(
      '/api/contacts',
      expect.objectContaining({ params: { ...query, search: 'Ana' } }),
    )

    contacts.clear()
    resolveRequest?.({
      data: {
        items: [contact],
        page: 1,
        pageSize: 10,
        totalCount: 1,
        totalPages: 1,
      },
    })
    await pendingLoad

    expect(contacts.page).toBeNull()
    expect(contacts.loading).toBe(false)
  })

  it('delegates creation, editing, favorite and deletion to the real HTTP contract', async () => {
    mockedHttp.post.mockResolvedValueOnce({ data: contact } as never)
    mockedHttp.put.mockResolvedValueOnce({
      data: { ...contact, name: 'Ana Souza' },
    } as never)
    mockedHttp.patch.mockResolvedValueOnce({
      data: { ...contact, isFavorite: true },
    } as never)
    mockedHttp.delete.mockResolvedValueOnce({} as never)
    const contacts = useContactsStore()
    const input = {
      name: contact.name,
      email: contact.email,
      phone: contact.phone,
    }

    await expect(contacts.create(input)).resolves.toEqual(contact)
    await expect(
      contacts.update(contact.id, { ...input, name: 'Ana Souza' }),
    ).resolves.toEqual({ ...contact, name: 'Ana Souza' })
    await expect(contacts.favorite(contact.id, true)).resolves.toEqual({
      ...contact,
      isFavorite: true,
    })
    await expect(contacts.remove(contact.id)).resolves.toBeUndefined()

    expect(mockedHttp.post).toHaveBeenCalledWith('/api/contacts', input)
    expect(mockedHttp.put).toHaveBeenCalledWith(`/api/contacts/${contact.id}`, {
      ...input,
      name: 'Ana Souza',
    })
    expect(mockedHttp.patch).toHaveBeenCalledWith(
      `/api/contacts/${contact.id}/favorite`,
      { isFavorite: true },
    )
    expect(mockedHttp.delete).toHaveBeenCalledWith(
      `/api/contacts/${contact.id}`,
    )
  })
})
