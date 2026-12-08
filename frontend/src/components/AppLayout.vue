<script setup lang="ts">
import Button from 'primevue/button'
defineProps<{ email: string }>()
const emit = defineEmits<{ logout: [] }>()
</script>
<template>
  <div class="app-shell">
    <aside class="sidebar">
      <RouterLink class="brand brand--on-dark" to="/contacts"
        ><i class="pi pi-address-book" /> Blue Contacts</RouterLink
      ><RouterLink class="nav-link" to="/contacts"
        ><i class="pi pi-users" /> Meus contatos</RouterLink
      >
    </aside>
    <main class="main">
      <header class="topbar">
        <div>
          <span class="eyebrow">GERENCIAMENTO PESSOAL</span
          ><strong>{{ email }}</strong>
        </div>
        <Button
          label="Sair"
          icon="pi pi-sign-out"
          severity="secondary"
          text
          @click="emit('logout')"
        />
      </header>
      <slot />
    </main>
  </div>
</template>
