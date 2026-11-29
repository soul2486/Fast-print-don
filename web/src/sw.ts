/// <reference lib="webworker" />
import { cleanupOutdatedCaches, createHandlerBoundToURL, precacheAndRoute } from 'workbox-precaching';
import { NavigationRoute, registerRoute } from 'workbox-routing';
import { CACHE_PARTAGE, PREFIXE_PARTAGE } from './lib/partage-commun';

declare let self: ServiceWorkerGlobalScope;

// L'app elle-même est disponible hors ligne. Les appels à l'API ne sont jamais mis en cache.
precacheAndRoute(self.__WB_MANIFEST);
cleanupOutdatedCaches();
registerRoute(new NavigationRoute(createHandlerBoundToURL('/index.html'), { denylist: [/^\/partage/] }));

self.addEventListener('install', () => self.skipWaiting());
self.addEventListener('activate', e => e.waitUntil(self.clients.claim()));

// Réception d'un partage Android (WhatsApp, galerie…) : on range les fichiers dans un cache
// local, puis on ouvre l'écran d'envoi qui les relira. Rien ne part sur internet à ce stade.
self.addEventListener('fetch', event => {
  const url = new URL(event.request.url);
  if (event.request.method !== 'POST' || url.pathname !== '/partage') return;

  event.respondWith((async () => {
    const form = await event.request.formData();
    const fichiers = form.getAll('fichiers').filter((f): f is File => f instanceof File && f.size > 0);

    const cache = await caches.open(CACHE_PARTAGE);
    for (const cle of await cache.keys()) await cache.delete(cle); // un seul partage à la fois
    await Promise.all(fichiers.map((f, i) => cache.put(`${PREFIXE_PARTAGE}${i}`, new Response(f, {
      headers: {
        'Content-Type': f.type || 'application/octet-stream',
        'X-Nom': encodeURIComponent(f.name),
        'X-Date': String(f.lastModified)
      }
    }))));

    const titre = form.get('titre') ?? form.get('texte') ?? '';
    return Response.redirect(`/app/envoyer?partage=${fichiers.length}&titre=${encodeURIComponent(String(titre))}`, 303);
  })());
});
