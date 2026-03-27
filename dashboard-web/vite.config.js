import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    proxy: {
      '/api': {
        target: 'http://localhost:5224', // Sesuaikan dengan port dotnet run Anda
        changeOrigin: true,
        secure: false
      }
    }
  }
})