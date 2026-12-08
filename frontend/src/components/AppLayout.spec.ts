import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'
import AppLayout from './AppLayout.vue'

const RouterLinkStub = { template: '<a><slot /></a>' }
const ButtonStub = { template: '<button><slot /></button>' }

describe('AppLayout', () => {
  it('marks the sidebar brand as a dark-surface variant', () => {
    const wrapper = mount(AppLayout, {
      props: { email: 'lucas@example.test' },
      global: {
        stubs: {
          Button: ButtonStub,
          RouterLink: RouterLinkStub,
        },
      },
    })

    expect(wrapper.get('.brand--on-dark').text()).toContain('Blue Contacts')
  })
})
