<script setup lang="ts">
definePageMeta({ middleware: 'auth' })

interface GitHubTicket {
  id: number
  number: number
  title: string
  description: string | null
  labels: string[]
  assignees: string[]
  state: string
  htmlUrl: string
}

interface GitHubTicketPage {
  items: GitHubTicket[]
  page: number
  pageSize: number
  hasNextPage: boolean
}

const route = useRoute()
const owner = computed(() => String(route.params.owner))
const repository = computed(() => String(route.params.repository))
const page = ref(1)
const apiUrl = computed(() =>
  `/api/github/repositories/${encodeURIComponent(owner.value)}/${encodeURIComponent(repository.value)}/tickets`
)

const { data, pending, error, refresh } = await useFetch<GitHubTicketPage>(apiUrl, {
  query: { page, pageSize: 20 }
})

function ticketPath(number: number) {
  return `/repositories/${encodeURIComponent(owner.value)}/${encodeURIComponent(repository.value)}/tickets/${number}`
}
</script>

<template>
  <NuxtPage v-if="route.params.number" />

  <main v-else class="container tickets-page">
    <NuxtLink to="/repositories" class="back-link">← Retour aux dépôts</NuxtLink>
    <h1>Tickets ouverts : {{ owner }}/{{ repository }}</h1>

    <p v-if="pending" class="state-message" role="status">Chargement des tickets…</p>

    <section v-else-if="error" class="state-message error-message" role="alert">
      <p>Impossible de charger les tickets de ce dépôt.</p>
      <button type="button" @click="refresh()">Réessayer</button>
    </section>

    <section v-else-if="data && data.items.length === 0" class="state-message" role="status">
      Aucun ticket ouvert dans ce dépôt.
    </section>

    <template v-else-if="data">
      <ul class="ticket-list">
        <li v-for="ticket in data.items" :key="ticket.id" class="ticket-card">
          <div class="ticket-heading">
            <NuxtLink :to="ticketPath(ticket.number)" class="ticket-title">
              #{{ ticket.number }} · {{ ticket.title }}
            </NuxtLink>
            <span class="ticket-state">Ouvert</span>
          </div>

          <p>Assigné à : {{ ticket.assignees.length ? ticket.assignees.join(', ') : 'Personne' }}</p>

          <ul v-if="ticket.labels.length" class="labels" aria-label="Étiquettes">
            <li v-for="label in ticket.labels" :key="label" class="label">{{ label }}</li>
          </ul>
          <p v-else class="muted">Aucune étiquette</p>
        </li>
      </ul>

      <nav class="pagination" aria-label="Pagination des tickets">
        <button type="button" :disabled="page <= 1 || pending" @click="page--">
          Précédent
        </button>
        <span>Page {{ data.page }}</span>
        <button type="button" :disabled="!data.hasNextPage || pending" @click="page++">
          Suivant
        </button>
      </nav>
    </template>
  </main>
</template>

<style scoped>
.tickets-page { max-width: 900px; }
.back-link { display: inline-block; margin-bottom: 1rem; }
.ticket-list { display: grid; gap: 0.9rem; padding: 0; list-style: none; }
.ticket-card { padding: 1rem; border: 1px solid var(--color-border); border-radius: 0.5rem; }
.ticket-heading { display: flex; justify-content: space-between; gap: 1rem; }
.ticket-title { font-weight: 600; }
.ticket-state { color: var(--color-primary); }
.labels { display: flex; flex-wrap: wrap; gap: 0.4rem; padding: 0; list-style: none; }
.label { padding: 0.2rem 0.55rem; border: 1px solid var(--color-border); border-radius: 999px; font-size: 0.85rem; }
.muted { color: var(--color-text); opacity: 0.75; }
.state-message { padding: 1rem; border: 1px solid var(--color-border); border-radius: 0.5rem; }
.error-message { color: #b42318; }
.state-message button,
.pagination button { padding: 0.65rem 0.9rem; border: 1px solid var(--color-primary); border-radius: 0.35rem; color: white; background: var(--color-primary); font: inherit; cursor: pointer; }
.pagination { display: flex; align-items: center; justify-content: center; gap: 1rem; margin-top: 1.5rem; }
.pagination button:disabled { opacity: 0.55; cursor: not-allowed; }
@media (max-width: 560px) { .ticket-heading { align-items: flex-start; flex-direction: column; } }
</style>
