import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import { VitePWA } from 'vite-plugin-pwa';

export default defineConfig({
  server: {
    host: '0.0.0.0'
  },
  plugins: [
    react(),
    VitePWA({
      // Service worker écrit à la main (src/sw.ts) : il doit recevoir les fichiers partagés depuis WhatsApp.
      strategies: 'injectManifest',
      srcDir: 'src',
      filename: 'sw.ts',
      registerType: 'autoUpdate',
      injectRegister: 'auto', 
      manifest: {
        name: 'Impressions École',
        short_name: 'Impressions',
        description: "Envoyer, ranger et suivre les documents à imprimer de l'école.",
        lang: 'fr',
        start_url: '/app',
        scope: '/',
        display: 'standalone',
        background_color: '#f6f5f1',
        theme_color: '#14532d',
        icons: [
          { src: '/icons/icon-192.png', sizes: '192x192', type: 'image/png' },
          { src: '/icons/icon-512.png', sizes: '512x512', type: 'image/png' },
          { src: '/icons/icon-maskable-512.png', sizes: '512x512', type: 'image/png', purpose: 'maskable' }
        ],
        // L'app apparaît dans le menu « Partager » d'Android (WhatsApp, galerie, fichiers).
        share_target: {
          action: '/partage',
          method: 'POST',
          enctype: 'multipart/form-data',
          params: {
            title: 'titre',
            text: 'texte',
            files: [{ name: 'fichiers', accept: ['image/*', 'application/pdf', '.doc', '.docx', '.pub'] }]
          }
        }
      }
    })
  ]
});
