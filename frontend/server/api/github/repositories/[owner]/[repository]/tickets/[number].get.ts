export default defineEventHandler(async (event) => {
  const config = useRuntimeConfig(event)
  const owner = getRouterParam(event, 'owner')
  const repository = getRouterParam(event, 'repository')
  const number = getRouterParam(event, 'number')

  if (!owner || !repository || !number) {
    throw createError({ statusCode: 400, statusMessage: 'Le dépôt et le numéro du ticket sont obligatoires.' })
  }

  const cookie = getRequestHeader(event, 'cookie')
  const path = `/api/github/repositories/${encodeURIComponent(owner)}/${encodeURIComponent(repository)}/tickets/${encodeURIComponent(number)}`

  return await $fetch(`${config.backendApiBase}${path}`, {
    headers: cookie ? { cookie } : {}
  })
})
