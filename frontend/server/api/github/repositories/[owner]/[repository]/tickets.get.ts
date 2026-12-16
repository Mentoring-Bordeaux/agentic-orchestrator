export default defineEventHandler(async (event) => {
  const config = useRuntimeConfig(event)
  const owner = getRouterParam(event, 'owner')
  const repository = getRouterParam(event, 'repository')

  if (!owner || !repository) {
    throw createError({ statusCode: 400, statusMessage: 'Le propriétaire et le dépôt sont obligatoires.' })
  }

  const cookie = getRequestHeader(event, 'cookie')
  const path = `/api/github/repositories/${encodeURIComponent(owner)}/${encodeURIComponent(repository)}/tickets`

  return await $fetch(`${config.backendApiBase}${path}`, {
    query: getQuery(event),
    headers: cookie ? { cookie } : {}
  })
})
