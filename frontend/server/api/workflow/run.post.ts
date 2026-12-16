interface WorkflowTicketRequest {
  title: string
  description: string
  acceptanceCriteria: string[]
}

export default defineEventHandler(async (event) => {
  const config = useRuntimeConfig(event)
  const ticket = await readBody<WorkflowTicketRequest>(event)

  // $fetch does not forward the browser cookies on its own:
  // copy the session cookie so the backend knows who is signed in.
  const cookie = getRequestHeader(event, 'cookie')

  try {
    return await $fetch(`${config.backendApiBase}/api/workflow/run`, {
      method: 'POST',
      body: ticket,
      headers: cookie ? { cookie } : {}
    })
  } catch (error) {
    // Not signed in (or session expired): this is not an outage, let the UI know.
    if ((error as { statusCode?: number }).statusCode === 401) {
      throw createError({
        statusCode: 401,
        statusMessage: 'Vous devez être connecté avec GitHub pour lancer un ticket.'
      })
    }

    throw createError({
      statusCode: 502,
      statusMessage: 'Le backend ne peut pas traiter le ticket pour le moment.'
    })
  }
})