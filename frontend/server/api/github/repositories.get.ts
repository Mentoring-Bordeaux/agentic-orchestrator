export default defineEventHandler(async (event) => {
  const config = useRuntimeConfig(event)
  const cookie = getRequestHeader(event, 'cookie')

  return await $fetch(`${config.backendApiBase}/api/github/repositories`, {
    query: getQuery(event),
    headers: cookie ? { cookie } : {}
  })
})
