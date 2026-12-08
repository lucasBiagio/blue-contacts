import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import ContactDialog from './ContactDialog.vue'

const InputTextStub = {
  props: ['modelValue'],
  emits: ['update:modelValue'],
  template:
    '<input :value="modelValue" @input="$emit(\'update:modelValue\', $event.target.value)" />',
}
const DialogStub = { template: '<section><slot /></section>' }
const ButtonStub = {
  props: ['disabled', 'type'],
  emits: ['click'],
  template:
    '<button :type="type" :disabled="disabled" @click="$emit(\'click\')"><slot /></button>',
}

function mountDialog(error?: string) {
  return mount(ContactDialog, {
    props: { visible: true, loading: false, error },
    global: {
      stubs: {
        Dialog: DialogStub,
        InputText: InputTextStub,
        Button: ButtonStub,
        Message: { template: '<p><slot /></p>' },
      },
    },
  })
}

describe('ContactDialog', () => {
  it('shows specific validation feedback after an invalid submission', async () => {
    const wrapper = mountDialog()

    await wrapper.get('form').trigger('submit')

    expect(wrapper.emitted('submit')).toBeUndefined()
    expect(wrapper.text()).toContain(
      'Informe um nome com pelo menos 2 caracteres.',
    )
    expect(wrapper.text()).toContain('Informe seu e-mail.')
    expect(wrapper.text()).toContain('Informe um telefone válido com DDD.')
  })

  it('keeps submit available so an invalid form can explain what needs correction', () => {
    const wrapper = mountDialog()

    expect(
      wrapper.get('button[type="submit"]').attributes('disabled'),
    ).toBeUndefined()
  })

  it('formats the phone while editing and emits an API-compatible normalized payload', async () => {
    const wrapper = mountDialog()
    const inputs = wrapper.findAll('input')
    await inputs[0].setValue('  Ana Silva  ')
    await inputs[1].setValue(' ana@example.test ')
    await inputs[2].setValue('19999999999')

    expect(inputs[2].element.value).toBe('(19) 99999-9999')

    await wrapper.get('form').trigger('submit')

    expect(wrapper.emitted('submit')).toEqual([
      [
        {
          name: 'Ana Silva',
          email: 'ana@example.test',
          phone: '19999999999',
        },
      ],
    ])
  })

  it('renders a conflict error returned by the API', () => {
    const wrapper = mountDialog('Já existe um contato com este e-mail.')

    expect(wrapper.text()).toContain('Já existe um contato com este e-mail.')
  })
})
