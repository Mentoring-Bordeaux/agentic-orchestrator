<script setup lang="ts">
const { user, isAuthenticated, login, logout } = useAuth()
const route = useRoute()

function signIn() {
  // Come back to the current page after GitHub, except from /login itself.
  login(route.path === '/login' ? '/' : route.fullPath)
}
</script>

<template>
  <header class="header">
    <NuxtLink to="/" aria-label="Retour à l'accueil">
      <img src="~/assets/images/avanade-logo.png" alt="Avanade" class="logo" />
    </NuxtLink>

    <nav class="nav">
      <NuxtLink to="/" class="nav-link">Home</NuxtLink>
      <NuxtLink to="/about" class="nav-link">About</NuxtLink>
      <NuxtLink v-if="isAuthenticated" to="/repositories" class="nav-link">Repositories</NuxtLink>
      <NuxtLink to="/tickets" class="nav-link">Tickets</NuxtLink>
    </nav>

    <div class="auth">
      <template v-if="isAuthenticated && user">
        <img
          v-if="user.avatarUrl"
          :src="user.avatarUrl"
          :alt="`Avatar de ${user.login}`"
          class="avatar"
        />
        <span class="user-name">{{ user.name ?? user.login }}</span>
        <button type="button" class="auth-button auth-button--secondary" @click="logout">
          Se déconnecter
        </button>
      </template>

      <button v-else type="button" class="auth-button" @click="signIn">
        Se connecter avec GitHub
      </button>
    </div>
  </header>
</template>

<style scoped>
.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0.75rem 1.5rem;
  border-bottom: 1px solid var(--color-border);
}
.logo { height: 36px; }
.nav { display: flex; gap: 1.5rem; }
.nav-link { text-decoration: none; font-weight: 500; }
.nav-link.router-link-exact-active {
  color: var(--color-primary);
  border-bottom: 2px solid var(--color-primary);
}
.auth { display: flex; align-items: center; gap: 0.75rem; }
.avatar { width: 32px; height: 32px; border-radius: 50%; }
.user-name { font-weight: 500; }
.auth-button {
  padding: 0.5rem 0.9rem;
  border: 1px solid var(--color-primary);
  border-radius: 0.35rem;
  color: white;
  background: var(--color-primary);
  font: inherit;
  font-weight: 600;
  cursor: pointer;
}
.auth-button--secondary {
  color: var(--color-primary);
  background: transparent;
}
</style>
