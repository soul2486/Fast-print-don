import { CACHE_PARTAGE, PREFIXE_PARTAGE } from './partage-commun';

/** Relit les fichiers déposés par le service worker lors d'un partage, puis les efface. */
export async function lireFichiersPartages(): Promise<File[]> {
  if (!('caches' in window)) return [];
  const cache = await caches.open(CACHE_PARTAGE);
  const cles = (await cache.keys()).filter(r => new URL(r.url).pathname.startsWith(PREFIXE_PARTAGE));
  const fichiers: File[] = [];
  for (const cle of cles) {
    const res = await cache.match(cle);
    if (!res) continue;
    const nom = decodeURIComponent(res.headers.get('X-Nom') ?? 'fichier');
    const date = Number(res.headers.get('X-Date')) || Date.now();
    fichiers.push(new File([await res.blob()], nom, { type: res.headers.get('Content-Type') ?? '', lastModified: date }));
    await cache.delete(cle);
  }
  return fichiers;
}
