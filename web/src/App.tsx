import { useEffect } from 'react';
import { useSession } from './auth/session';
import { useRoute } from './lib/routeur';
import { Accueil } from './pages/Accueil';
import { Confidentialite } from './pages/Confidentialite';
import { Connexion } from './pages/Connexion';
import { Envoyer } from './pages/Envoyer';
import { TableauDeBord } from './pages/TableauDeBord';

export function App() {
  const { chemin, params, aller } = useRoute();
  const { session } = useSession();
  const protege = chemin.startsWith('/app');

  // Écran protégé sans session → connexion, en gardant la destination (utile pour un partage).
  useEffect(() => {
    // On part de l'état du routeur, pas de window.location (déjà modifiée si l'effet est rejoué).
    const recherche = params.toString();
    if (protege && !session) aller(`/connexion?retour=${encodeURIComponent(chemin + (recherche ? '?' + recherche : ''))}`, true);
  }, [protege, session, chemin]); // eslint-disable-line react-hooks/exhaustive-deps

  if (chemin === '/confidentialite') return <Confidentialite />;
  if (chemin === '/connexion') return <Connexion />;
  if (chemin === '/app/envoyer') return session ? <Envoyer /> : null;
  if (protege) return session ? <TableauDeBord /> : null;
  return <Accueil />;
}
