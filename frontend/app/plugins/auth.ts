// Runs once when the app starts: loads the signed-in user so every page already knows it.
export default defineNuxtPlugin(async () => {
  const { fetchUser } = useAuth()
  await fetchUser()
})