<script setup lang="ts">
definePageMeta({ middleware: 'auth' })

interface GitHubRepository {
  id: number
  name: string
  fullName: string
  description: string | null
  visibility: string
  htmlUrl: string
}

interface RepositoryPage {
  items: GitHubRepository[]
  page: number
  pageSize: number
  totalCount: number
  hasNextPage: boolean
}

const page = ref(1)
const searchInput = ref('')
const search = ref('')
const route = useRoute()

// useFetch forwards the incoming session cookie during server rendering.
const { data, pending, error, refresh } = await useFetch<RepositoryPage>(
  '/api/github/repositories',
  { query: { page, pageSize: 20, search } }
)

function submitSearch() {
  page.value = 1
  search.value = searchInput.value.trim()
}

const firstVisibleRepository = computed(() => {
  if (!data.value || data.value.totalCount === 0) return 0
  return (data.value.page - 1) * data.value.pageSize + 1
})

const lastVisibleRepository = computed(() => {
  if (!data.value) return 0
  return Math.min(data.value.page * data.value.pageSize, data.value.totalCount)
})

function ticketsPath(repository: GitHubRepository) {
  const [owner, name] = repository.fullName.split('/')
  return `/repositories/${encodeURIComponent(owner)}/${encodeURIComponent(name)}/tickets`
}
</script>

<template>
  <NuxtPage v-if="route.params.owner" />

  <main v-else class="container repositories-page">
    <h1>Choisir un dépôt GitHub</h1>
    <p class="intro">Sélectionne un dépôt pour consulter ses tickets.</p>

    <form class="search-form" role="search" @submit.prevent="submitSearch">
      <label for="repository-search">Rechercher un dépôt</label>
      <div class="search-controls">
        <input
          id="repository-search"
          v-model="searchInput"
          type="search"
          placeholder="Nom du dépôt"
        >
        <button type="submit">Rechercher</button>
      </div>
    </form>

    <p v-if="pending" class="state-message" role="status">Chargement des dépôts…</p>

    <section v-else-if="error" class="state-message error-message" role="alert">
      <p>Impossible de charger les dépôts GitHub.</p>
      <button type="button" @click="refresh()">Réessayer</button>
    </section>

    <section v-else-if="data && data.items.length === 0" class="state-message" role="status">
      <p v-if="search">Aucun dépôt ne correspond à « {{ search }} ».</p>
      <p v-else>Aucun dépôt autorisé n’est disponible pour ton compte.</p>
    </section>

    <template v-else-if="data">
      <p class="result-count" aria-live="polite">
        Dépôts {{ firstVisibleRepository }}–{{ lastVisibleRepository }} sur {{ data.totalCount }}
      </p>

      <ul class="repository-list">
        <li v-for="repository in data.items" :key="repository.id" class="repository-card">
          <div class="repository-heading">
            <h2>{{ repository.fullName }}</h2>
            <span class="visibility-badge">{{ repository.visibility }}</span>
          </div>
          <p class="description">
            {{ repository.description || 'Aucune description.' }}
          </p>
          <NuxtLink
            class="tickets-link"
            :to="ticketsPath(repository)"
          >
            Voir les tickets
          </NuxtLink>
        </li>
      </ul>

      <nav class="pagination" aria-label="Pagination des dépôts">
        <button type="button" :disabled="data.page <= 1 || pending" @click="page--">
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
.repositories-page { max-width: 900px; }
.intro { margin-bottom: 1.5rem; }
.search-form { display: grid; gap: 0.5rem; margin-bottom: 1.5rem; }
.search-form label { font-weight: 600; }
.search-controls { display: flex; gap: 0.5rem; }
.search-controls input {
  flex: 1;
  min-width: 0;
  padding: 0.7rem;
  border: 1px solid var(--color-border);
  border-radius: 0.35rem;
  font: inherit;
}
.search-controls button,
.pagination button,
.state-message button {
  padding: 0.65rem 0.9rem;
  border: 1px solid var(--color-primary);
  border-radius: 0.35rem;
  color: white;
  background: var(--color-primary);
  font: inherit;
  cursor: pointer;
}
.search-controls button:disabled,
.pagination button:disabled { opacity: 0.55; cursor: not-allowed; }
.state-message { padding: 1rem; border: 1px solid var(--color-border); border-radius: 0.5rem; }
.error-message { color: #b42318; }
.result-count { color: var(--color-text); }
.repository-list { display: grid; gap: 0.9rem; padding: 0; list-style: none; }
.repository-card { padding: 1rem; border: 1px solid var(--color-border); border-radius: 0.5rem; }
.repository-heading { display: flex; align-items: center; justify-content: space-between; gap: 1rem; }
.repository-heading h2 { margin: 0; font-size: 1.1rem; }
.visibility-badge { padding: 0.2rem 0.55rem; border: 1px solid var(--color-border); border-radius: 999px; font-size: 0.8rem; }
.description { min-height: 1.5rem; }
.tickets-link { color: var(--color-primary); font-weight: 600; }
.pagination { display: flex; align-items: center; justify-content: center; gap: 1rem; margin-top: 1.5rem; }
@media (max-width: 560px) {
  .search-controls { flex-direction: column; }
  .repository-heading { align-items: flex-start; }
}
</style>
