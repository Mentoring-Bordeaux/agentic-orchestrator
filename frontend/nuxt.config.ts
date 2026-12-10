// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  compatibilityDate: '2025-07-15',
  devtools: { enabled: true },
  css: ['~/assets/css/reset.css', '~/assets/css/main.css'],
  nitro: {
    preset: 'azure_swa',
    azure: { config: { platform: { apiRuntime: 'node:22' } } }
  },
  runtimeConfig: {
    backendApiBase: '',
    public: { apiBase: '' }
  }
})