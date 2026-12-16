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

const route = useRoute()
const owner = computed(() => String(route.params.owner))
const repository = computed(() => String(route.params.repository))
const number = computed(() => String(route.params.number))
const apiUrl = computed(() =>
  `/api/github/repositories/${encodeURIComponent(owner.value)}/${encodeURIComponent(repository.value)}` +
  `/tickets/${encodeURIComponent(number.value)}`
)

const { data: ticket, pending, error, refresh } = await useFetch<GitHubTicket>(apiUrl)

const listPath = computed(() =>
  `/repositories/${encodeURIComponent(owner.value)}/${encodeURIComponent(repository.value)}/tickets`
)
</script>

<template>
  <main class="container ticket-details">
    <NuxtLink :to="listPath" class="back-link">← Retour aux tickets</NuxtLink>

    <p v-if="pending" class="state-message" role="status">Chargement du ticket…</p>

    <section v-else-if="error" class="state-message error-message" role="alert">
      <p>Impossible de charger ce ticket. Il est peut-être fermé, introuvable ou inaccessible.</p>
      <button type="button" @click="refresh()">Réessayer</button>
    </section>

    <article v-else-if="ticket" class="ticket-card">
      <p class="repository-name">{{ owner }}/{{ repository }} · #{{ ticket.number }}</p>
      <h1>{{ ticket.title }}</h1>
      <p class="ticket-state">État : {{ ticket.state === 'open' ? 'Ouvert' : ticket.state }}</p>

      <h2>Description</h2>
      <p class="description">{{ ticket.description || 'Aucune description.' }}</p>

      <h2>Étiquettes</h2>
      <ul v-if="ticket.labels.length" class="labels">
        <li v-for="label in ticket.labels" :key="label" class="label">{{ label }}</li>
      </ul>
      <p v-else>Aucune étiquette.</p>

      <a :href="ticket.htmlUrl" target="_blank" rel="noopener noreferrer">
        Ouvrir ce ticket sur GitHub
      </a>
    </article>
  </main>
</template>

<style scoped>
.ticket-details { max-width: 900px; }
.back-link { display: inline-block; margin-bottom: 1rem; }
.ticket-card,
.state-message { padding: 1.25rem; border: 1px solid var(--color-border); border-radius: 0.5rem; }
.repository-name { color: var(--color-text); opacity: 0.75; }
.ticket-state { color: var(--color-primary); }
.description { white-space: pre-wrap; overflow-wrap: anywhere; }
.labels { display: flex; flex-wrap: wrap; gap: 0.4rem; padding: 0; list-style: none; }
.label { padding: 0.2rem 0.55rem; border: 1px solid var(--color-border); border-radius: 999px; font-size: 0.85rem; }
.error-message { color: #b42318; }
.state-message button { padding: 0.65rem 0.9rem; border: 1px solid var(--color-primary); border-radius: 0.35rem; color: white; background: var(--color-primary); font: inherit; cursor: pointer; }
</style>
