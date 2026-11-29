import { createContext, useContext, useEffect, useState, type AnchorHTMLAttributes, type ReactNode } from 'react';

// Petit routeur maison (History API) : pas de dépendance de plus pour quatre ou cinq écrans.
const Ctx = createContext<{ chemin: string; aller: (vers: string, remplacer?: boolean) => void }>({
  chemin: '/', aller: () => {}
});

export function Routeur({ children }: { children: ReactNode }) {
  const [chemin, setChemin] = useState(() => location.pathname + location.search);

  useEffect(() => {
    const surRetour = () => setChemin(location.pathname + location.search);
    addEventListener('popstate', surRetour);
    return () => removeEventListener('popstate', surRetour);
  }, []);

  const aller = (vers: string, remplacer = false) => {
    if (remplacer) history.replaceState(null, '', vers); else history.pushState(null, '', vers);
    setChemin(vers);
    scrollTo(0, 0);
  };

  return <Ctx.Provider value={{ chemin, aller }}>{children}</Ctx.Provider>;
}

export const useRoute = () => {
  const { chemin, aller } = useContext(Ctx);
  const url = new URL(chemin, location.origin);
  return { chemin: url.pathname, params: url.searchParams, aller };
};

export function Lien({ vers, ...props }: { vers: string } & AnchorHTMLAttributes<HTMLAnchorElement>) {
  const { aller } = useContext(Ctx);
  return (
    <a
      href={vers}
      {...props}
      onClick={e => {
        if (e.metaKey || e.ctrlKey || e.button !== 0) return;
        e.preventDefault();
        aller(vers);
      }}
    />
  );
}
