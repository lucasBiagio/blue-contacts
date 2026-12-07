import { mount } from '@vue/test-utils'
import { createPinia } from 'pinia'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import { afterEach, describe, expect, it } from 'vitest'
import App from './App.vue'
import router from './router'

afterEach(async () => {
  await router.replace('/')
})

describe('App', () => {
  it('renders the Blue Contacts foundation home page', async () => {
    await router.push('/')
    await router.isReady()

    const wrapper = mount(App, {
      global: {
        plugins: [
          createPinia(),
          router,
          [PrimeVue, { theme: { preset: Aura } }],
        ],
      },
    })

    expect(wrapper.get('h1').text()).toBe('Blue Contacts')
    expect(wrapper.get('[data-pc-name="card"]')).toBeTruthy()
  })
})
