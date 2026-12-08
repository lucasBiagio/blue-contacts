import { definePreset } from '@primeuix/themes'
import Aura from '@primeuix/themes/aura'

export const BlueContactsPreset = definePreset(Aura, {
  semantic: {
    primary: {
      50: '{blue.50}',
      100: '{blue.100}',
      200: '{blue.200}',
      300: '{blue.300}',
      400: '{blue.400}',
      500: '#2563EB',
      600: '#1D4ED8',
      700: '#1E40AF',
      800: '{blue.800}',
      900: '{blue.900}',
      950: '{blue.950}',
    },
  },
})
