// Catch-all route: relays every /api/auth/* request (login, callback, me, logout) to the backend.
// The browser only knows the Nuxt address, so the whole GitHub sign-in flow goes through here.
export default defineEventHandler((event) => {
  const config = useRuntimeConfig(event)

  // Keep the path AND the query string, e.g. /api/auth/callback?code=...&state=...
  const target = `${config.backendApiBase}${event.path}`

  return proxyRequest(event, target, {
    headers: {
      // Tell the backend which address the browser really used (e.g. localhost:3000),
      // so the redirect_uri it sends to GitHub is the frontend one, not the backend one.
      'x-forwarded-host': getRequestHost(event),
      'x-forwarded-proto': getRequestProtocol(event)
    },
    // Do not follow redirects ourselves: the browser must be the one going to GitHub.
    fetchOptions: { redirect: 'manual' }
  })
})