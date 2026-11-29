import type { Probleme } from './types';

const BASE = (import.meta.env.VITE_API_URL ?? '').replace(/\/$/, '');

export class ErreurApi extends Error {
  constructor(public status: number, message: string) { super(message); }
}

let lireJeton: () => string | null = () => null;
let surNonAutorise: () => void = () => {};

/** Branché par la session : fournit le jeton et réagit à une session expirée. */
export function configurerClient(jeton: () => string | null, nonAutorise: () => void) {
  lireJeton = jeton;
  surNonAutorise = nonAutorise;
}

export async function api<T>(chemin: string, options: RequestInit = {}): Promise<T> {
  const jeton = lireJeton();
  let res: Response;
  try {
    res = await fetch(BASE + chemin, {
      ...options,
      headers: {
        'Content-Type': 'application/json',
        ...(jeton ? { Authorization: `Bearer ${jeton}` } : {}),
        ...options.headers
      }
    });
  } catch {
    // Pas de réseau, ou l'API (Render) se réveille encore.
    throw new ErreurApi(0, 'Pas de connexion au serveur. Vérifiez internet et réessayez dans un instant.');
  }

  if (res.status === 401 && jeton) surNonAutorise();
  if (!res.ok) {
    const p = (await res.json().catch(() => null)) as Probleme | null;
    throw new ErreurApi(res.status, p?.title ?? `Erreur ${res.status}`);
  }
  return (res.status === 204 ? undefined : await res.json()) as T;
}

export const postJson = <T,>(chemin: string, corps: unknown) =>
  api<T>(chemin, { method: 'POST', body: JSON.stringify(corps) });

/** Réveille l'API dès l'ouverture : sur l'offre gratuite de Render, elle peut dormir. */
export const reveillerApi = () => fetch(BASE + '/sante').catch(() => undefined);
