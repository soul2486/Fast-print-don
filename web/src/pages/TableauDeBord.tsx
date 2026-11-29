import { useSession } from '../auth/session';
import { Lien, useRoute } from '../lib/routeur';

/** Écran d'arrivée après connexion. Les tuiles « bientôt » seront branchées aux prochaines étapes. */
export function TableauDeBord() {
  const { session, deconnecter } = useSession();
  const { params } = useRoute();
  if (!session) return null;
  const imprimeur = session.role === 'Imprimeur';

  return (
    <main className="page">
      <header className="entete">
        <Lien vers="/app" className="marque"><img src="/icons/icon-192.png" alt="" />Impressions</Lien>
        <button className="btn contour petit" onClick={deconnecter}>Déconnexion</button>
      </header>

      {params.has('bienvenue') && <div className="message info">Votre code est enregistré. Il vous sera demandé à la prochaine connexion sur un autre appareil.</div>}

      <h1>Bonjour, {session.nom}</h1>
      <p style={{ color: 'var(--doux)' }}>{imprimeur ? 'Responsable des impressions' : session.role}</p>

      <div className="tuiles">
        <Lien vers="/app/envoyer" className="tuile"><b>Envoyer un document</b><span>Épreuve, cours ou fiche</span></Lien>
        <div className="tuile bientot"><b>{imprimeur ? 'Boîte de réception' : 'Mes demandes'}</b><span>Bientôt</span></div>
        {imprimeur && <div className="tuile bientot"><b>Enseignants</b><span>Bientôt</span></div>}
        {imprimeur && <div className="tuile bientot"><b>Classes et matières</b><span>Bientôt</span></div>}
      </div>
    </main>
  );
}
