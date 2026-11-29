// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  compatibilityDate: '2025-07-15',
  devtools: { enabled: true },
  nitro: {
    azure: {
      config: {
        platform: { apiRuntime: 'node:22' }
      }
    }
  },
  runtimeConfig: {
    backendApiBase: '',
    public: { apiBase: '' }
  }
})
