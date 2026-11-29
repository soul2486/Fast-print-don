import { Lien } from '../lib/routeur';

export function PiedDePage() {
  return (
    <footer className="pied">
      <Lien vers="/confidentialite">Politique de confidentialité</Lien> · Impressions École
    </footer>
  );
}
