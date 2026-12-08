<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRouter } from 'vue-router'
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Password from 'primevue/password'
import Message from 'primevue/message'
import { useAuthStore } from '@/stores/auth'
import { problemMessage } from '@/services/http'
import { emailError, passwordError } from '@/utils/validation'

const auth = useAuthStore()
const router = useRouter()
const email = ref('')
const password = ref('')
const loading = ref(false)
const error = ref('')
const submitted = ref(false)
const emailTouched = ref(false)
const passwordTouched = ref(false)
const emailFeedback = computed(() =>
  submitted.value || emailTouched.value ? emailError(email.value) : '',
)
const passwordFeedback = computed(() =>
  submitted.value || passwordTouched.value ? passwordError(password.value) : '',
)
const valid = computed(
  () => !emailError(email.value) && !passwordError(password.value),
)

async function submit() {
  submitted.value = true
  if (!valid.value) return

  loading.value = true
  error.value = ''
  try {
    await auth.register(email.value.trim(), password.value)
    await router.replace('/contacts')
  } catch (caught) {
    error.value = problemMessage(caught, 'register')
  } finally {
    loading.value = false
  }
}
</script>
<template>
  <main class="auth-page">
    <section class="auth-card" aria-labelledby="register-title">
      <div class="auth-brand">
        <i class="pi pi-address-book" aria-hidden="true" /><span
          >Blue Contacts</span
        >
      </div>
      <h1 id="register-title">Crie sua conta</h1>
      <p>Comece a organizar seus contatos em poucos segundos.</p>
      <Message v-if="error" severity="error">{{ error }}</Message>
      <form novalidate @submit.prevent="submit">
        <label for="register-email">E-mail</label>
        <InputText
          id="register-email"
          v-model="email"
          type="email"
          autocomplete="email"
          placeholder="seuemail@exemplo.com"
          :invalid="Boolean(emailFeedback)"
          :aria-invalid="Boolean(emailFeedback)"
          :aria-describedby="emailFeedback ? 'register-email-error' : undefined"
          @blur="emailTouched = true"
        />
        <small
          v-if="emailFeedback"
          id="register-email-error"
          class="field-error"
          >{{ emailFeedback }}</small
        >
        <label for="register-password">Senha</label>
        <Password
          id="register-password"
          v-model="password"
          toggle-mask
          autocomplete="new-password"
          placeholder="Crie uma senha"
          :invalid="Boolean(passwordFeedback)"
          :aria-invalid="Boolean(passwordFeedback)"
          :aria-describedby="
            passwordFeedback
              ? 'register-password-error register-password-help'
              : 'register-password-help'
          "
          @blur="passwordTouched = true"
        />
        <small id="register-password-help"
          >A senha precisa ter pelo menos 8 caracteres, incluindo uma letra
          maiúscula, uma minúscula e um número.</small
        >
        <small
          v-if="passwordFeedback"
          id="register-password-error"
          class="field-error"
          >{{ passwordFeedback }}</small
        >
        <Button
          class="full-button"
          type="submit"
          label="Criar conta"
          :loading="loading"
        />
        <RouterLink to="/login">Já tem uma conta? Entrar</RouterLink>
      </form>
    </section>
  </main>
</template>
