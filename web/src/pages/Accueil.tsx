import { Lien } from '../lib/routeur';
import { useSession } from '../auth/session';
import { PiedDePage } from './PiedDePage';

/** Page publique : présentation de l'app (sert aussi de page d'accueil déclarée à Google). */
export function Accueil() {
  const { session } = useSession();
  return (
    <main className="page">
      <header className="entete">
        <Lien vers="/" className="marque"><img src="/icons/icon-192.png" alt="" />Impressions École</Lien>
      </header>

      <section className="hero">
        <h1>Les documents à imprimer, rangés et suivis.</h1>
        <p>Les enseignants envoient leurs épreuves, cours et fiches depuis leur téléphone. Chaque document arrive classé par classe et par matière, et son statut se suit jusqu'à l'impression.</p>
        <Lien vers={session ? '/app' : '/connexion'} className="btn clair">
          {session ? `Continuer, ${session.nom}` : 'Se connecter'}
        </Lien>
      </section>

      <section className="carte">
        <ol className="etapes">
          <li><span className="num">1</span><div><strong>Partager</strong><span>Depuis WhatsApp ou la galerie, choisissez « Partager », puis Impressions École.</span></div></li>
          <li><span className="num">2</span><div><strong>Classer</strong><span>Classe, matière, nombre de copies : quelques touches suffisent.</span></div></li>
          <li><span className="num">3</span><div><strong>Suivre</strong><span>Envoyé, vu, prêt, imprimé : vous savez où en est votre document.</span></div></li>
        </ol>
      </section>

      <PiedDePage />
    </main>
  );
}
