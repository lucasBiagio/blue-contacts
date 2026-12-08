import { flushPromises, mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import ContactsView from './ContactsView.vue'
import { useAuthStore } from '@/stores/auth'
import { useContactsStore } from '@/stores/contacts'

const { confirmRequire, toastAdd } = vi.hoisted(() => ({
  confirmRequire: vi.fn(),
  toastAdd: vi.fn(),
}))

vi.mock('vue-router', () => ({
  useRouter: () => ({ replace: vi.fn() }),
}))

vi.mock('primevue/useconfirm', () => ({
  useConfirm: () => ({ require: confirmRequire }),
}))

vi.mock('primevue/usetoast', () => ({
  useToast: () => ({ add: toastAdd }),
}))

const ButtonStub = {
  props: ['ariaLabel', 'disabled', 'label'],
  emits: ['click'],
  template:
    '<button :aria-label="ariaLabel" :disabled="disabled" @click="$emit(\'click\')">{{ label }}<slot /></button>',
}

const SelectStub = { template: '<div><slot /></div>' }
const CheckboxStub = { template: '<input type="checkbox" />' }
const InputTextStub = {
  props: ['modelValue'],
  emits: ['update:modelValue'],
  template:
    '<input :value="modelValue" @input="$emit(\'update:modelValue\', $event.target.value)" />',
}
const AppLayoutStub = { template: '<main><slot /></main>' }

const contact = {
  id: 'contact-1',
  name: 'Bruno Santos',
  email: 'bruno@example.test',
  phone: '19999999999',
  isFavorite: false,
  createdAtUtc: '2026-12-07T00:00:00Z',
  updatedAtUtc: '2026-12-07T00:00:00Z',
}

function mountView() {
  return mount(ContactsView, {
    global: {
      directives: {
        tooltip: {},
      },
      stubs: {
        AppLayout: AppLayoutStub,
        Button: ButtonStub,
        Checkbox: CheckboxStub,
        ContactDialog: true,
        InputText: InputTextStub,
        Select: SelectStub,
        Toast: true,
      },
    },
  })
}

function createDeferred<T>() {
  let resolve!: (value: T | PromiseLike<T>) => void
  const promise = new Promise<T>((currentResolve) => {
    resolve = currentResolve
  })

  return { promise, resolve }
}

async function requestRemoval(wrapper: ReturnType<typeof mount>) {
  await wrapper
    .get('button[aria-label="Excluir Bruno Santos"]')
    .trigger('click')
  return confirmRequire.mock.calls.at(-1)?.[0]
}

describe('ContactsView deletion confirmation', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.clearAllMocks()

    const auth = useAuthStore()
    auth.user = { id: 'user-1', email: 'lucas@example.test' }

    const contacts = useContactsStore()
    contacts.page = {
      items: [contact],
      page: 2,
      pageSize: 10,
      totalCount: 11,
      totalPages: 2,
    }
    vi.spyOn(contacts, 'load').mockResolvedValue()
    vi.spyOn(contacts, 'remove').mockResolvedValue()
  })

  afterEach(() => {
    vi.useRealTimers()
  })

  it('does not load contacts when unmounted before a pending search debounce elapses', async () => {
    vi.useFakeTimers()
    const wrapper = mountView()
    await flushPromises()
    const contacts = useContactsStore()
    vi.mocked(contacts.load).mockClear()

    await wrapper
      .get('input[aria-label="Pesquisar por nome, e-mail ou telefone"]')
      .setValue('Ana')
    wrapper.unmount()
    await vi.advanceTimersByTimeAsync(350)

    expect(contacts.load).not.toHaveBeenCalled()
  })

  it('uses the singular label when exactly one contact is displayed', async () => {
    const wrapper = mountView()
    await flushPromises()

    expect(wrapper.text()).toContain('Mostrando 1 de 11 contato')
    expect(wrapper.text()).not.toContain('Mostrando 1 de 11 contatos')
  })

  it('exposes an accessible next-page control and loads the next server page', async () => {
    const wrapper = mountView()
    await flushPromises()
    const contacts = useContactsStore()
    vi.mocked(contacts.load).mockClear()

    await wrapper.get('button[aria-label="Próxima página"]').trigger('click')

    expect(contacts.load).toHaveBeenCalledWith(
      expect.objectContaining({ page: 2 }),
    )
  })

  it('marks the page-size selector so its non-shrinking layout rule is isolated', async () => {
    const wrapper = mountView()
    await flushPromises()

    expect(wrapper.get('.page-size-select').attributes('aria-label')).toBe(
      'Itens por página',
    )
  })

  it('marks the favorite action so its 44px target rule is isolated', async () => {
    const wrapper = mountView()
    await flushPromises()

    expect(wrapper.get('.favorite-action').attributes('aria-label')).toBe(
      'Adicionar Bruno Santos aos favoritos',
    )
  })

  it('does not delete a contact when the confirmation is cancelled', async () => {
    const wrapper = mountView()
    await flushPromises()

    const options = await requestRemoval(wrapper)
    options.reject()

    expect(options.header).toBe('Excluir contato')
    expect(options.message).toBe(
      'Deseja excluir Bruno Santos? Esta ação não pode ser desfeita.',
    )
    expect(options.defaultFocus).toBe('reject')
    expect(useContactsStore().remove).not.toHaveBeenCalled()
  })

  it('deletes once when accept is invoked repeatedly while deletion is pending', async () => {
    const contacts = useContactsStore()
    const deletion = createDeferred<void>()
    vi.mocked(contacts.remove).mockImplementationOnce(() => deletion.promise)
    const wrapper = mountView()
    await flushPromises()

    const options = await requestRemoval(wrapper)
    options.accept()
    options.accept()

    expect(contacts.remove).toHaveBeenCalledTimes(1)
    deletion.resolve()
    await flushPromises()
  })

  it('does not reuse an accepted confirmation after deletion resolves', async () => {
    const wrapper = mountView()
    await flushPromises()
    const contacts = useContactsStore()

    const options = await requestRemoval(wrapper)
    options.accept()
    await flushPromises()
    options.accept()
    await flushPromises()

    expect(contacts.remove).toHaveBeenCalledTimes(1)
  })

  it('allows a new confirmation after a deletion failure', async () => {
    const contacts = useContactsStore()
    vi.mocked(contacts.remove)
      .mockRejectedValueOnce(new Error('network unavailable'))
      .mockResolvedValueOnce()
    const wrapper = mountView()
    await flushPromises()

    const firstOptions = await requestRemoval(wrapper)
    firstOptions.accept()
    await flushPromises()

    expect(toastAdd).toHaveBeenCalledWith(
      expect.objectContaining({ severity: 'error' }),
    )

    const secondOptions = await requestRemoval(wrapper)
    secondOptions.accept()
    await flushPromises()

    expect(contacts.remove).toHaveBeenCalledTimes(2)
  })

  it('deletes once and returns to the previous page when confirming its final contact', async () => {
    const wrapper = mountView()
    await flushPromises()
    const contacts = useContactsStore()
    vi.mocked(contacts.load).mockClear()

    const options = await requestRemoval(wrapper)
    options.accept()
    await flushPromises()

    expect(contacts.remove).toHaveBeenCalledTimes(1)
    expect(contacts.remove).toHaveBeenCalledWith('contact-1')
    expect(contacts.load).toHaveBeenLastCalledWith(
      expect.objectContaining({ page: 1 }),
    )
  })
})
