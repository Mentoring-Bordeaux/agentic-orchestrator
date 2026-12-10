<script setup lang="ts">
definePageMeta({ middleware: 'auth' })

interface WorkflowRunResponse {
  analysis: { summary: string, questions: string[] }
  plan: { steps: string[] }
  implementation: { summary: string, filesChanged: string[] }
  review: { verdict: string, summary: string }
}

const title = ref('')
const description = ref('')
const criteriaText = ref('')
const isLoading = ref(false)
const errorMessage = ref('')
const result = ref<WorkflowRunResponse | null>(null)

async function submitTicket() {
  errorMessage.value = ''
  result.value = null

  if (!title.value.trim()) {
    errorMessage.value = 'Écris un titre avant de lancer le traitement.'
    return
  }

  isLoading.value = true

  try {
    result.value = await $fetch<WorkflowRunResponse>('/api/workflow/run', {
      method: 'POST',
      body: {
        title: title.value.trim(),
        description: description.value.trim(),
        acceptanceCriteria: criteriaText.value
          .split('\n')
          .map(criterion => criterion.trim())
          .filter(Boolean)
      }
    })
  } catch (error) {
    const requestError = error as { data?: { statusMessage?: string }, message?: string }
    errorMessage.value = requestError.data?.statusMessage
      ?? requestError.message
      ?? 'Une erreur est survenue pendant le traitement du ticket.'
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <main class="container ticket-page">
    <h1>Tester le workflow d'un ticket</h1>
    <p class="intro">
      Écris une demande, puis lance les quatre étapes simulées du workflow.
    </p>

    <form class="ticket-form" @submit.prevent="submitTicket">
      <label for="ticket-title">Titre <span>(obligatoire)</span></label>
      <input
        id="ticket-title"
        v-model="title"
        type="text"
        required
        placeholder="Ex. Ajouter un endpoint utilisateur"
      >

      <label for="ticket-description">Description</label>
      <textarea
        id="ticket-description"
        v-model="description"
        rows="4"
        placeholder="Décris le changement attendu."
      />

      <label for="ticket-criteria">Critères d'acceptation</label>
      <textarea
        id="ticket-criteria"
        v-model="criteriaText"
        rows="4"
        placeholder="Écris un critère par ligne."
      />

      <button type="submit" :disabled="isLoading">
        {{ isLoading ? 'Traitement en cours…' : 'Lancer le traitement' }}
      </button>
    </form>

    <p v-if="errorMessage" class="error-message" role="alert">
      {{ errorMessage }}
    </p>

    <section v-if="result" class="results" aria-live="polite">
      <h2>Résultat du ticket</h2>

      <article class="result-card">
        <h3>1. Analyse</h3>
        <p>{{ result.analysis.summary }}</p>
        <ul v-if="result.analysis.questions.length">
          <li v-for="question in result.analysis.questions" :key="question">{{ question }}</li>
        </ul>
      </article>

      <article class="result-card">
        <h3>2. Plan</h3>
        <ol>
          <li v-for="step in result.plan.steps" :key="step">{{ step }}</li>
        </ol>
      </article>

      <article class="result-card">
        <h3>3. Implémentation</h3>
        <p>{{ result.implementation.summary }}</p>
        <ul v-if="result.implementation.filesChanged.length">
          <li v-for="file in result.implementation.filesChanged" :key="file">{{ file }}</li>
        </ul>
      </article>

      <article class="result-card">
        <h3>4. Revue : {{ result.review.verdict }}</h3>
        <p>{{ result.review.summary }}</p>
      </article>

      <p class="simulation-note">
        Ces réponses sont simulées : aucun agent IA n'a modifié le code.
      </p>
    </section>
  </main>
</template>

<style scoped>
.ticket-page { max-width: 760px; }
.intro { margin-bottom: 1.5rem; }
.ticket-form { display: grid; gap: 0.65rem; }
.ticket-form label { margin-top: 0.6rem; font-weight: 600; }
.ticket-form label span { font-size: 0.85rem; font-weight: 400; }
.ticket-form input,
.ticket-form textarea {
  width: 100%;
  padding: 0.7rem;
  border: 1px solid var(--color-border);
  border-radius: 0.35rem;
  font: inherit;
}
.ticket-form button {
  justify-self: start;
  margin-top: 0.8rem;
  padding: 0.7rem 1rem;
  border: 0;
  border-radius: 0.35rem;
  color: white;
  background: var(--color-primary);
  font: inherit;
  font-weight: 600;
  cursor: pointer;
}
.ticket-form button:disabled { opacity: 0.65; cursor: wait; }
.results { display: grid; gap: 1rem; margin-top: 2rem; }
.results h2 { margin-bottom: 0; }
.result-card { padding: 1rem; border: 1px solid var(--color-border); border-radius: 0.5rem; }
.result-card h3 { margin-top: 0; }
.error-message { margin-top: 1rem; color: #b42318; }
.simulation-note { font-size: 0.9rem; }
</style>
