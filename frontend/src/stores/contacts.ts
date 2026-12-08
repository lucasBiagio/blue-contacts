import { defineStore } from 'pinia'
import { ref } from 'vue'
import { http } from '@/services/http'
import type {
  Contact,
  ContactInput,
  ContactPage,
  ContactQuery,
} from '@/types/api'

export const useContactsStore = defineStore('contacts', () => {
  const page = ref<ContactPage | null>(null)
  const loading = ref(false)
  const error = ref('')
  let controller: AbortController | undefined
  let requestId = 0
  async function load(query: ContactQuery) {
    controller?.abort()
    controller = new AbortController()
    const current = ++requestId
    loading.value = true
    error.value = ''
    try {
      const { data } = await http.get<ContactPage>('/api/contacts', {
        params: query,
        signal: controller.signal,
      })
      if (current === requestId) page.value = data
    } catch (caught: unknown) {
      if (
        (caught as { code?: string }).code !== 'ERR_CANCELED' &&
        current === requestId
      )
        error.value = 'Não foi possível carregar os contatos.'
    } finally {
      if (current === requestId) loading.value = false
    }
  }
  async function create(input: ContactInput) {
    return (await http.post<Contact>('/api/contacts', input)).data
  }
  async function update(id: string, input: ContactInput) {
    return (await http.put<Contact>(`/api/contacts/${id}`, input)).data
  }
  async function remove(id: string) {
    await http.delete(`/api/contacts/${id}`)
  }
  async function favorite(id: string, isFavorite: boolean) {
    return (
      await http.patch<Contact>(`/api/contacts/${id}/favorite`, { isFavorite })
    ).data
  }
  function clear() {
    controller?.abort()
    page.value = null
    error.value = ''
    loading.value = false
    requestId++
  }
  return { page, loading, error, load, create, update, remove, favorite, clear }
})
