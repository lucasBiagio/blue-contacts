<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Password from 'primevue/password'
import Message from 'primevue/message'
import { useAuthStore } from '@/stores/auth'
import { problemMessage } from '@/services/http'
import { emailError } from '@/utils/validation'

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()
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
  submitted.value || passwordTouched.value
    ? password.value
      ? ''
      : 'Informe sua senha.'
    : '',
)

async function submit() {
  submitted.value = true
  if (emailFeedback.value || passwordFeedback.value) return

  loading.value = true
  error.value = ''
  try {
    await auth.login(email.value.trim(), password.value)
    await router.replace(
      typeof route.query.redirect === 'string'
        ? route.query.redirect
        : '/contacts',
    )
  } catch (caught) {
    error.value = problemMessage(caught, 'login')
  } finally {
    loading.value = false
  }
}
</script>
<template>
  <main class="auth-page">
    <section class="auth-card" aria-labelledby="login-title">
      <div class="auth-brand">
        <i class="pi pi-address-book" aria-hidden="true" /><span
          >Blue Contacts</span
        >
      </div>
      <h1 id="login-title">Entre na sua conta</h1>
      <p>Gerencie seus contatos de forma simples e segura.</p>
      <Message v-if="error" severity="error">{{ error }}</Message>
      <form novalidate @submit.prevent="submit">
        <label for="email">E-mail</label>
        <InputText
          id="email"
          v-model="email"
          type="email"
          autocomplete="email"
          placeholder="seuemail@exemplo.com"
          :invalid="Boolean(emailFeedback)"
          :aria-invalid="Boolean(emailFeedback)"
          :aria-describedby="emailFeedback ? 'login-email-error' : undefined"
          @blur="emailTouched = true"
        />
        <small
          v-if="emailFeedback"
          id="login-email-error"
          class="field-error"
          >{{ emailFeedback }}</small
        >
        <label for="password">Senha</label>
        <Password
          id="password"
          v-model="password"
          :feedback="false"
          toggle-mask
          autocomplete="current-password"
          placeholder="Digite sua senha"
          :invalid="Boolean(passwordFeedback)"
          :aria-invalid="Boolean(passwordFeedback)"
          :aria-describedby="
            passwordFeedback ? 'login-password-error' : undefined
          "
          @blur="passwordTouched = true"
        />
        <small
          v-if="passwordFeedback"
          id="login-password-error"
          class="field-error"
          >{{ passwordFeedback }}</small
        >
        <Button
          class="full-button"
          type="submit"
          label="Entrar"
          :loading="loading"
        />
        <RouterLink to="/register"
          >Ainda não tem uma conta? Cadastre-se</RouterLink
        >
      </form>
    </section>
  </main>
</template>
