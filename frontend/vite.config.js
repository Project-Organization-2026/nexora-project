import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      // Nexora.API, see backend/Nexora.API/Properties/launchSettings.json
      '/api': {
        target: 'http://localhost:5109',
        changeOrigin: true,
      },
    },
  },
})
