import { useEffect, useState } from 'react';
import { lireFichiersPartages } from '../lib/partage';
import { Lien, useRoute } from '../lib/routeur';

/**
 * Étape suivante : formulaire de classement complet.
 * Pour l'instant, cet écran sert à vérifier que le partage depuis WhatsApp arrive bien jusqu'ici.
 */
export function Envoyer() {
  const { params } = useRoute();
  const [fichiers, setFichiers] = useState<File[]>([]);

  useEffect(() => {
    if (params.has('partage')) lireFichiersPartages().then(setFichiers);
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  return (
    <main className="page">
      <header className="entete">
        <Lien vers="/app" className="marque"><img src="/icons/icon-192.png" alt="" />Impressions</Lien>
      </header>
      <h1>Envoyer un document</h1>

      {fichiers.length > 0 ? (
        <section className="carte">
          <div className="message info">{fichiers.length} fichier{fichiers.length > 1 ? 's' : ''} reçu{fichiers.length > 1 ? 's' : ''} par le partage.</div>
          <ul className="fichiers">
            {fichiers.map(f => <li key={f.name + f.size}><span>{f.name}</span><small>{Math.round(f.size / 1024)} Ko</small></li>)}
          </ul>
        </section>
      ) : (
        <section className="carte">
          <p>Le formulaire d'envoi arrive à la prochaine étape.</p>
          <p style={{ color: 'var(--doux)' }}>Pour tester dès maintenant : installez l'app, ouvrez une image dans WhatsApp, touchez « Partager », puis choisissez Impressions École. Le fichier doit apparaître ici.</p>
        </section>
      )}
    </main>
  );
}
