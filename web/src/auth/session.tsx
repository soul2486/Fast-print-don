import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { configurerClient, postJson } from '../api/client';
import type { ConnexionResultat, Role } from '../api/types';

export interface Session { jeton: string; nom: string; role: Role }

const CLE = 'impressions.session';

// localStorage peut être indisponible (navigation privée) : l'app marche quand même, sans mémoire.
function lire(): Session | null {
  try { const s = localStorage.getItem(CLE); return s ? JSON.parse(s) as Session : null; } catch { return null; }
}
function ecrire(s: Session | null) {
  try { if (s) localStorage.setItem(CLE, JSON.stringify(s)); else localStorage.removeItem(CLE); } catch { /* ignoré */ }
}

interface Ctx {
  session: Session | null;
  connecter: (telephone: string, pin: string) => Promise<ConnexionResultat>;
  deconnecter: () => void;
}
const SessionCtx = createContext<Ctx | null>(null);

export function SessionProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(lire);

  const deconnecter = useCallback(() => { ecrire(null); setSession(null); }, []);

  useEffect(() => { configurerClient(() => lire()?.jeton ?? null, deconnecter); }, [deconnecter]);

  const connecter = useCallback(async (telephone: string, pin: string) => {
    const r = await postJson<ConnexionResultat>('/api/auth/connexion', { telephone, pin });
    const s = { jeton: r.jeton, nom: r.nom, role: r.role };
    ecrire(s);
    setSession(s);
    return r;
  }, []);

  const valeur = useMemo(() => ({ session, connecter, deconnecter }), [session, connecter, deconnecter]);
  return <SessionCtx.Provider value={valeur}>{children}</SessionCtx.Provider>;
}

export function useSession() {
  const c = useContext(SessionCtx);
  if (!c) throw new Error('useSession hors de SessionProvider');
  return c;
}
