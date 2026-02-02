import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import path from 'path';

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: parseInt(process.env.PORT) || 5173,
    host: true // Listen on all addresses
  },
  resolve: {
    alias: {
      '@mui/x-data-grid/index.css': path.resolve(__dirname, './src/setupTests.js') // Pointing to a valid JS file effectively mocking it
    }
  },
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: './src/setupTests.js',
    server: {
      deps: {
        inline: [/@mui\/x-data-grid/]
      }
    }
  },
  define: {
    'import.meta.env.VITE_API_URL': JSON.stringify('http://localhost:5000')
  }
})
