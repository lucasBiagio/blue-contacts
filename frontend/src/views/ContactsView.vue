<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import Button from 'primevue/button'
import InputText from 'primevue/inputtext'
import Select from 'primevue/select'
import Checkbox from 'primevue/checkbox'
import Toast from 'primevue/toast'
import ConfirmDialog from 'primevue/confirmdialog'
import { useConfirm } from 'primevue/useconfirm'
import { useToast } from 'primevue/usetoast'
import AppLayout from '@/components/AppLayout.vue'
import ContactDialog from '@/components/ContactDialog.vue'
import { useAuthStore } from '@/stores/auth'
import { useContactsStore } from '@/stores/contacts'
import { problemMessage } from '@/services/http'
import { formatBrazilianPhone } from '@/utils/phone'
import type { Contact, ContactInput, ContactQuery } from '@/types/api'
const auth = useAuthStore()
const contacts = useContactsStore()
const router = useRouter()
const toast = useToast()
const confirm = useConfirm()
const search = ref('')
const favoritesOnly = ref(false)
const sortBy = ref<ContactQuery['sortBy']>('name')
const sortDirection = ref<ContactQuery['sortDirection']>('asc')
const pageNumber = ref(1)
const pageSize = ref(10)
const dialogVisible = ref(false)
const selected = ref<Contact | null>(null)
const saving = ref(false)
const submitError = ref('')
const deleting = ref<string | null>(null)
const compactSearch = ref(false)
let debounce: number | undefined
let isInactive = false
const searchPlaceholder = computed(() =>
  compactSearch.value
    ? 'Buscar contatos...'
    : 'Pesquisar por nome, e-mail ou telefone',
)
const query = computed<ContactQuery>(() => ({
  search: search.value || undefined,
  page: pageNumber.value,
  pageSize: pageSize.value,
  sortBy: sortBy.value,
  sortDirection: sortDirection.value,
  favoritesOnly: favoritesOnly.value || undefined,
}))
function load() {
  if (isInactive) return
  void contacts.load(query.value)
}
function newContact() {
  selected.value = null
  submitError.value = ''
  dialogVisible.value = true
}
function edit(contact: Contact) {
  selected.value = contact
  submitError.value = ''
  dialogVisible.value = true
}
async function submit(input: ContactInput) {
  saving.value = true
  submitError.value = ''
  try {
    if (selected.value) {
      await contacts.update(selected.value.id, input)
    } else {
      await contacts.create(input)
    }
    if (isInactive) return
    dialogVisible.value = false
    toast.add({ severity: 'success', summary: 'Contato salvo', life: 2500 })
    load()
  } catch (caught) {
    if (!isInactive) submitError.value = problemMessage(caught, 'contact')
  } finally {
    if (!isInactive) saving.value = false
  }
}
async function toggleFavorite(contact: Contact) {
  try {
    await contacts.favorite(contact.id, !contact.isFavorite)
    if (isInactive) return
    load()
  } catch (caught) {
    if (isInactive) return
    toast.add({
      severity: 'error',
      summary: problemMessage(caught, 'contact'),
      life: 3500,
    })
  }
}
const shownContactsLabel = computed(() =>
  contacts.page?.items.length === 1 ? 'contato' : 'contatos',
)

function requestRemove(contact: Contact) {
  let accepted = false

  confirm.require({
    header: 'Excluir contato',
    message: `Deseja excluir ${contact.name}? Esta ação não pode ser desfeita.`,
    icon: 'pi pi-exclamation-triangle',
    acceptLabel: 'Excluir contato',
    rejectLabel: 'Cancelar',
    acceptProps: { severity: 'danger' },
    rejectProps: { severity: 'secondary', outlined: true },
    defaultFocus: 'reject',
    accept: () => {
      if (accepted || isInactive) return

      accepted = true
      void remove(contact)
    },
    reject: () => undefined,
  })
}

async function remove(contact: Contact) {
  if (deleting.value || isInactive) return

  deleting.value = contact.id
  try {
    await contacts.remove(contact.id)
    if (isInactive) return
    if ((contacts.page?.items.length ?? 0) === 1 && pageNumber.value > 1)
      pageNumber.value--
    load()
    toast.add({ severity: 'success', summary: 'Contato excluído', life: 2500 })
  } catch (caught) {
    if (isInactive) return
    toast.add({
      severity: 'error',
      summary: problemMessage(caught, 'contact'),
      life: 3500,
    })
  } finally {
    if (!isInactive) deleting.value = null
  }
}
function previousPage() {
  pageNumber.value--
  load()
}

function nextPage() {
  pageNumber.value++
  load()
}

function logout() {
  isInactive = true
  window.clearTimeout(debounce)
  debounce = undefined
  auth.clearSession()
  contacts.clear()
  void router.replace('/login')
}
watch([favoritesOnly, sortBy, sortDirection, pageSize], () => {
  if (isInactive) return
  pageNumber.value = 1
  load()
})
watch(search, () => {
  if (isInactive) return
  window.clearTimeout(debounce)
  debounce = window.setTimeout(() => {
    if (isInactive) return
    pageNumber.value = 1
    load()
  }, 350)
})
function updateSearchPresentation() {
  compactSearch.value = window.innerWidth <= 760
}

onMounted(() => {
  updateSearchPresentation()
  window.addEventListener('resize', updateSearchPresentation)
  load()
})
onBeforeUnmount(() => {
  isInactive = true
  window.clearTimeout(debounce)
  debounce = undefined
  window.removeEventListener('resize', updateSearchPresentation)
})
</script>
<template>
  <AppLayout :email="auth.user?.email ?? ''" @logout="logout"
    ><Toast /><ConfirmDialog
      :breakpoints="{ '640px': '92vw' }"
      :draggable="false" />
    <section class="content">
      <div class="page-heading">
        <div>
          <span class="eyebrow">AGENDA PESSOAL</span>
          <h1>Meus contatos</h1>
          <p>Encontre, organize e mantenha sua rede atualizada.</p>
        </div>
        <Button label="Novo contato" icon="pi pi-plus" @click="newContact" />
      </div>
      <div class="filters">
        <span class="search-field"
          ><i class="pi pi-search" /><InputText
            v-model="search"
            aria-label="Pesquisar por nome, e-mail ou telefone"
            :placeholder="searchPlaceholder" /></span
        ><label class="check-label"
          ><Checkbox v-model="favoritesOnly" binary /> Somente favoritos</label
        ><Select
          v-model="sortBy"
          :options="[
            { label: 'Nome', value: 'name' },
            { label: 'E-mail', value: 'email' },
            { label: 'Telefone', value: 'phone' },
            { label: 'Criação', value: 'createdAt' },
          ]"
          option-label="label"
          option-value="value"
          aria-label="Ordenar por"
        /><Button
          v-tooltip.top="
            sortDirection === 'asc'
              ? 'Ordenação crescente'
              : 'Ordenação decrescente'
          "
          :icon="
            sortDirection === 'asc'
              ? 'pi pi-sort-amount-up'
              : 'pi pi-sort-amount-down'
          "
          severity="secondary"
          text
          :aria-label="
            sortDirection === 'asc'
              ? 'Ordenação crescente'
              : 'Ordenação decrescente'
          "
          @click="sortDirection = sortDirection === 'asc' ? 'desc' : 'asc'"
        />
      </div>
      <div v-if="contacts.error" class="state-card error-state">
        <i class="pi pi-exclamation-circle" />
        <p>{{ contacts.error }}</p>
        <Button label="Tentar novamente" severity="secondary" @click="load" />
      </div>
      <div v-else-if="contacts.loading && !contacts.page" class="state-card">
        <i class="pi pi-spin pi-spinner" /> Carregando contatos…
      </div>
      <div v-else-if="!contacts.page?.items.length" class="state-card">
        <i class="pi pi-users" />
        <h2>
          {{
            search || favoritesOnly
              ? 'Nenhum resultado encontrado'
              : 'Sua agenda está vazia'
          }}
        </h2>
        <p>
          {{
            search || favoritesOnly
              ? 'Ajuste sua pesquisa ou filtros.'
              : 'Adicione seu primeiro contato para começar.'
          }}
        </p>
        <Button
          v-if="!search && !favoritesOnly"
          label="Novo contato"
          @click="newContact"
        />
      </div>
      <div v-else>
        <div class="contact-table">
          <div class="table-head">
            <span>Contato</span><span>Telefone</span><span>Favorito</span
            ><span>Ações</span>
          </div>
          <article
            v-for="contact in contacts.page.items"
            :key="contact.id"
            class="contact-row"
          >
            <div>
              <strong>{{ contact.name }}</strong><a
                :href="`mailto:${contact.email}`"
                >{{ contact.email }}</a
              >
            </div>
            <span>{{ formatBrazilianPhone(contact.phone) }}</span><Button
              v-tooltip.top="
                contact.isFavorite
                  ? 'Remover dos favoritos'
                  : 'Adicionar aos favoritos'
              "
              :icon="contact.isFavorite ? 'pi pi-star-fill' : 'pi pi-star'"
              :severity="contact.isFavorite ? 'warn' : 'secondary'"
              text
              :aria-label="
                contact.isFavorite
                  ? `Remover ${contact.name} dos favoritos`
                  : `Adicionar ${contact.name} aos favoritos`
              "
              class="favorite-action"
              @click="toggleFavorite(contact)"
            />
            <div class="row-actions">
              <Button
                v-tooltip.top="'Editar contato'"
                icon="pi pi-pencil"
                text
                severity="secondary"
                :aria-label="`Editar ${contact.name}`"
                @click="edit(contact)"
              /><Button
                v-tooltip.top="'Excluir contato'"
                icon="pi pi-trash"
                text
                severity="danger"
                :loading="deleting === contact.id"
                :aria-label="`Excluir ${contact.name}`"
                @click="requestRemove(contact)"
              />
            </div>
          </article>
        </div>
        <div class="pagination">
          <span
            >Mostrando {{ contacts.page.items.length }} de
            {{ contacts.page.totalCount }} {{ shownContactsLabel }}</span
          >
          <div>
            <Select
              v-model="pageSize"
              class="page-size-select"
              :options="[10, 25, 50]"
              aria-label="Itens por página"
            />
            <Button
              v-tooltip.top="'Página anterior'"
              icon="pi pi-chevron-left"
              text
              aria-label="Página anterior"
              :disabled="pageNumber === 1"
              @click="previousPage"
            />
            <span>
              Página {{ contacts.page.page }} de
              {{ contacts.page.totalPages || 1 }}
            </span>
            <Button
              v-tooltip.top="'Próxima página'"
              icon="pi pi-chevron-right"
              text
              aria-label="Próxima página"
              :disabled="pageNumber >= contacts.page.totalPages"
              @click="nextPage"
            />
          </div>
        </div>
      </div>
    </section>
    <ContactDialog
      v-model:visible="dialogVisible"
      :contact="selected"
      :loading="saving"
      :error="submitError"
      @submit="submit"
  /></AppLayout>
</template>
