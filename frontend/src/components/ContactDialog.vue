<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import InputText from 'primevue/inputtext'
import Message from 'primevue/message'
import type { Contact, ContactInput } from '@/types/api'
import { formatBrazilianPhone, normalizeBrazilianPhone } from '@/utils/phone'
import {
  contactNameError,
  contactPhoneError,
  emailError,
} from '@/utils/validation'

const props = defineProps<{
  visible: boolean
  contact?: Contact | null
  loading: boolean
  error?: string
}>()
const emit = defineEmits<{
  'update:visible': [boolean]
  submit: [ContactInput]
}>()
const form = reactive<ContactInput>({ name: '', email: '', phone: '' })
const submitted = ref(false)
const nameTouched = ref(false)
const emailTouched = ref(false)
const phoneTouched = ref(false)
const isEdit = computed(() => Boolean(props.contact))
const nameFeedback = computed(() =>
  submitted.value || nameTouched.value ? contactNameError(form.name) : '',
)
const emailFeedback = computed(() =>
  submitted.value || emailTouched.value ? emailError(form.email) : '',
)
const phoneFeedback = computed(() =>
  submitted.value || phoneTouched.value ? contactPhoneError(form.phone) : '',
)
const valid = computed(
  () =>
    !contactNameError(form.name) &&
    !emailError(form.email) &&
    !contactPhoneError(form.phone),
)
const phoneInput = computed({
  get: () =>
    /^[\d\s()-]*$/.test(form.phone)
      ? formatBrazilianPhone(form.phone)
      : form.phone,
  set: (value: string) => {
    form.phone = /^[\d\s()-]*$/.test(value)
      ? formatBrazilianPhone(value)
      : value
  },
})

watch(
  () => [props.visible, props.contact] as const,
  () => {
    if (props.visible) {
      submitted.value = false
      nameTouched.value = false
      emailTouched.value = false
      phoneTouched.value = false
      Object.assign(
        form,
        props.contact
          ? {
              name: props.contact.name,
              email: props.contact.email,
              phone: props.contact.phone,
            }
          : { name: '', email: '', phone: '' },
      )
    }
  },
  { immediate: true },
)

function submit() {
  submitted.value = true
  if (!valid.value) return

  const phone = normalizeBrazilianPhone(form.phone)
  if (!phone) return

  emit('submit', {
    name: form.name.trim(),
    email: form.email.trim(),
    phone,
  })
}
</script>
<template>
  <Dialog
    :visible="visible"
    modal
    :header="isEdit ? 'Editar contato' : 'Novo contato'"
    :style="{ width: 'min(92vw, 34rem)' }"
    @update:visible="emit('update:visible', $event)"
    ><form class="contact-form" novalidate @submit.prevent="submit">
      <Message v-if="error" severity="error">{{ error }}</Message><label
        for="contact-name"
        >Nome</label
      ><InputText
        id="contact-name"
        v-model="form.name"
        autocomplete="name"
        placeholder="Ex.: Ana Silva"
        :disabled="loading"
        :invalid="Boolean(nameFeedback)"
        :aria-invalid="Boolean(nameFeedback)"
        :aria-describedby="nameFeedback ? 'contact-name-error' : undefined"
        @blur="nameTouched = true"
      /><small
        v-if="nameFeedback"
        id="contact-name-error"
        class="field-error"
        >{{ nameFeedback }}</small
      ><label for="contact-email">E-mail</label
      ><InputText
        id="contact-email"
        v-model="form.email"
        type="email"
        autocomplete="email"
        placeholder="Ex.: ana@exemplo.com"
        :disabled="loading"
        :invalid="Boolean(emailFeedback)"
        :aria-invalid="Boolean(emailFeedback)"
        :aria-describedby="emailFeedback ? 'contact-email-error' : undefined"
        @blur="emailTouched = true"
      /><small
        v-if="emailFeedback"
        id="contact-email-error"
        class="field-error"
        >{{ emailFeedback }}</small
      ><label for="contact-phone">Telefone</label
      ><InputText
        id="contact-phone"
        v-model="phoneInput"
        inputmode="tel"
        autocomplete="tel"
        placeholder="Ex.: (19) 99999-9999"
        :disabled="loading"
        :invalid="Boolean(phoneFeedback)"
        :aria-invalid="Boolean(phoneFeedback)"
        :aria-describedby="
          phoneFeedback
            ? 'contact-phone-error contact-phone-help'
            : 'contact-phone-help'
        "
        @blur="phoneTouched = true"
      /><small id="contact-phone-help"
        >Informe o DDD e o telefone, totalizando 10 ou 11 dígitos.</small
      ><small
        v-if="phoneFeedback"
        id="contact-phone-error"
        class="field-error"
        >{{ phoneFeedback }}</small
      >
      <div class="dialog-actions">
        <Button
          label="Cancelar"
          severity="secondary"
          text
          :disabled="loading"
          @click="emit('update:visible', false)"
        /><Button
          type="submit"
          :label="isEdit ? 'Salvar alterações' : 'Criar contato'"
          :loading="loading"
        />
      </div></form
  ></Dialog>
</template>
