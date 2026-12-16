export interface CurrentUser {
  id: string
  login: string
  name: string | null
  avatarUrl: string | null
}

export function useAuth() {
  // useState: same value in every component, and shared from server render to browser.
  const user = useState<CurrentUser | null>('auth:user', () => null)

  // On the server, forward the browser cookies so /api/auth/me sees the session.
  const requestFetch = useRequestFetch()

  const isAuthenticated = computed(() => user.value !== null)

  async function fetchUser() {
    try {
      user.value = await requestFetch<CurrentUser>('/api/auth/me')
    } catch {
      // 401 simply means "nobody is signed in": not an error for the UI.
      user.value = null
    }
  }

  function login(returnUrl = '/') {
    // Full browser navigation (external): the browser must follow the redirect to GitHub.
    return navigateTo(`/api/auth/login?returnUrl=${encodeURIComponent(returnUrl)}`, { external: true })
  }

  async function logout() {
    await $fetch('/api/auth/logout', { method: 'POST' })
    user.value = null
    await navigateTo('/login')
  }

  return { user, isAuthenticated, fetchUser, login, logout }
}