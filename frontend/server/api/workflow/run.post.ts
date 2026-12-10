interface WorkflowTicketRequest {
  title: string
  description: string
  acceptanceCriteria: string[]
}

export default defineEventHandler(async (event) => {
  const config = useRuntimeConfig(event)
  const ticket = await readBody<WorkflowTicketRequest>(event)

  try {
    return await $fetch(`${config.backendApiBase}/api/workflow/run`, {
      method: 'POST',
      body: ticket
    })
  } catch {
    throw createError({
      statusCode: 502,
      statusMessage: 'Le backend ne peut pas traiter le ticket pour le moment.'
    })
  }
})
