<script setup lang="ts">
const { isAuthenticated, login } = useAuth()
const route = useRoute()

// Where to go after signing in (set by the auth middleware). Only same-site paths are accepted.
const redirectTo = computed(() => {
  const target = route.query.redirect
  const isLocalPath = typeof target === 'string' && target.startsWith('/') && !target.startsWith('//')
  return isLocalPath ? target : '/'
})

// The backend redirects here with ?error=github when the GitHub sign-in is cancelled or fails.
const hasError = computed(() => route.query.error === 'github')

// Already signed in: nothing to do on this page.
if (isAuthenticated.value) {
  await navigateTo(redirectTo.value)
}
</script>

<template>
  <section class="login-page">
    <h1>Connexion</h1>
    <p>Connecte-toi avec ton compte GitHub pour lancer le traitement de tes tickets.</p>

    <p v-if="hasError" class="error-message" role="alert">
      La connexion avec GitHub a échoué ou a été annulée. Tu peux réessayer.
    </p>

    <button type="button" class="login-button" @click="login(redirectTo)">
      Se connecter avec GitHub
    </button>
  </section>
</template>

<style scoped>
.login-page { max-width: 480px; display: grid; gap: 1rem; }
.error-message { color: #b42318; }
.login-button {
  justify-self: start;
  padding: 0.7rem 1rem;
  border: 0;
  border-radius: 0.35rem;
  color: white;
  background: var(--color-primary);
  font: inherit;
  font-weight: 600;
  cursor: pointer;
}
</style>