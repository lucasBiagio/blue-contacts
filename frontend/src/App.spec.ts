import { mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import LoginView from './views/LoginView.vue'
import { useAuthStore } from './stores/auth'

const { replace } = vi.hoisted(() => ({ replace: vi.fn() }))

vi.mock('vue-router', () => ({
  useRoute: () => ({ query: {} }),
  useRouter: () => ({ replace }),
}))

vi.mock('./services/http', () => ({
  http: { post: vi.fn(), get: vi.fn() },
  problemMessage: () => 'E-mail ou senha incorretos.',
  setUnauthorizedHandler: vi.fn(),
}))

const InputTextStub = {
  props: ['modelValue'],
  emits: ['update:modelValue'],
  template:
    '<input :value="modelValue" @input="$emit(\'update:modelValue\', $event.target.value)" />',
}

const PasswordStub = {
  props: ['modelValue'],
  emits: ['update:modelValue'],
  template:
    '<input type="password" :value="modelValue" @input="$emit(\'update:modelValue\', $event.target.value)" />',
}

describe('LoginView', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.clearAllMocks()
  })

  it('sends valid credentials and restores the authenticated state', async () => {
    const auth = useAuthStore()
    const login = vi.spyOn(auth, 'login').mockResolvedValue()
    const wrapper = mount(LoginView, {
      global: {
        stubs: {
          RouterLink: true,
          Button: true,
          InputText: InputTextStub,
          Password: PasswordStub,
          Message: true,
        },
      },
    })

    const inputs = wrapper.findAll('input')
    await inputs[0].setValue('lucas@example.test')
    await inputs[1].setValue('Abcdefg1')
    await wrapper.get('form').trigger('submit')

    expect(login).toHaveBeenCalledWith('lucas@example.test', 'Abcdefg1')
    expect(replace).toHaveBeenCalledWith('/contacts')
  })
})
