import { Lien } from '../lib/routeur';
import { PiedDePage } from './PiedDePage';

const CONTACT = import.meta.env.VITE_CONTACT ?? 'contact.ecole@gmail.com';
const MISE_A_JOUR = '19 novembre 2026';

/** Politique de confidentialité, exigée par Google pour publier l'accès à Drive. */
export function Confidentialite() {
  return (
    <main className="page">
      <header className="entete">
        <Lien vers="/" className="marque"><img src="/icons/icon-192.png" alt="" />Impressions École</Lien>
      </header>

      <article className="carte legal">
        <h1>Politique de confidentialité</h1>
        <p>Dernière mise à jour : {MISE_A_JOUR}.</p>
        <p>Impressions École est un outil interne à l'école. Il sert aux enseignants à envoyer les documents à imprimer et au responsable des impressions à les ranger et à les traiter. Il n'est ni vendu ni ouvert au public.</p>

        <h2>Données collectées</h2>
        <ul>
          <li><b>Compte</b> : nom, numéro de téléphone, rôle (enseignant, imprimeur, directeur), et un code PIN conservé uniquement sous forme chiffrée (haché), jamais en clair.</li>
          <li><b>Documents</b> : les fichiers envoyés pour impression, avec leur classement (classe, matière, type, nombre de copies, date limite, note).</li>
          <li><b>Historique</b> : les changements de statut et de classement, avec leur date et leur auteur.</li>
          <li><b>Empreintes</b> : une empreinte numérique de chaque fichier, calculée sur le téléphone, pour repérer les doublons. Elle ne permet pas de reconstituer le fichier.</li>
        </ul>
        <p>Aucune donnée de localisation, de contacts ou de publicité n'est collectée. L'app n'utilise aucun traceur publicitaire.</p>

        <h2>Utilisation des données Google</h2>
        <p>Les fichiers sont stockés dans le Google Drive d'un compte appartenant à l'école. L'app demande uniquement l'autorisation <code>drive.file</code>, qui limite son accès aux fichiers qu'elle a elle-même créés dans ce Drive. Elle ne lit pas les autres fichiers du compte.</p>
        <p>Les utilisateurs ne se connectent pas avec leur compte Google : aucune donnée de leur propre compte Google n'est consultée ni conservée.</p>
        <p>Les données obtenues via les API Google servent uniquement à stocker et à afficher les documents à imprimer. Elles ne sont ni vendues, ni transférées à des tiers, ni utilisées pour de la publicité ou pour entraîner des modèles d'intelligence artificielle, conformément à la politique Google API Services User Data Policy, y compris ses exigences d'utilisation limitée (Limited Use).</p>

        <h2>Qui voit quoi</h2>
        <ul>
          <li>Un enseignant voit uniquement les demandes qu'il a lui-même envoyées.</li>
          <li>Le responsable des impressions et le directeur voient toutes les demandes, pour les traiter et en suivre la consommation.</li>
        </ul>

        <h2>Hébergement et sécurité</h2>
        <p>L'app est hébergée chez Cloudflare (site), Render (serveur), Neon (base de données) et Google Drive (fichiers). Tous les échanges sont chiffrés (HTTPS). Une copie de sauvegarde de la base est faite chaque jour dans le Drive de l'école.</p>

        <h2>Conservation et suppression</h2>
        <p>Les documents et leur historique sont conservés tant qu'ils sont utiles à l'école, puis archivés par année scolaire. Pour faire corriger ou supprimer vos données, ou fermer votre compte, adressez-vous au responsable des impressions ou écrivez à <a href={`mailto:${CONTACT}`}>{CONTACT}</a>.</p>
      </article>

      <PiedDePage />
    </main>
  );
}
