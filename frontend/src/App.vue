<script setup lang="ts">
import { onMounted } from 'vue'
import { useAuthStore } from '@/stores/auth'
const auth = useAuthStore()
onMounted(() => void auth.restore())
</script>
<template>
  <RouterView v-if="auth.ready" />
  <div v-else class="boot">
    <i class="pi pi-spin pi-spinner" /> Carregando Blue Contacts…
  </div>
</template>
