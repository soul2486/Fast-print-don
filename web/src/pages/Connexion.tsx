import { useEffect, useState, type FormEvent } from 'react';
import { ErreurApi, reveillerApi } from '../api/client';
import { useSession } from '../auth/session';
import { Lien, useRoute } from '../lib/routeur';

export function Connexion() {
  const { connecter } = useSession();
  const { aller, params } = useRoute();
  const [telephone, setTelephone] = useState('');
  const [pin, setPin] = useState('');
  const [erreur, setErreur] = useState<string | null>(null);
  const [envoi, setEnvoi] = useState(false);

  // Réveille le serveur pendant que la personne tape son numéro.
  useEffect(() => { reveillerApi(); }, []);

  async function valider(e: FormEvent) {
    e.preventDefault();
    setErreur(null);
    if (!/^\d{4,6}$/.test(pin)) { setErreur('Le code doit contenir 4 à 6 chiffres.'); return; }
    setEnvoi(true);
    try {
      const r = await connecter(telephone, pin);
      aller(params.get('retour') ?? (r.premierPin ? '/app?bienvenue=1' : '/app'), true);
    } catch (ex) {
      setErreur(ex instanceof ErreurApi && ex.status === 401
        ? 'Numéro ou code incorrect. Si vous avez oublié votre code, demandez au responsable des impressions de le réinitialiser.'
        : ex instanceof Error ? ex.message : 'Erreur inattendue.');
    } finally {
      setEnvoi(false);
    }
  }

  return (
    <main className="page">
      <header className="entete">
        <Lien vers="/" className="marque"><img src="/icons/icon-192.png" alt="" />Impressions École</Lien>
      </header>

      <form className="carte" onSubmit={valider} noValidate>
        <h1>Connexion</h1>
        {erreur && <div className="message erreur" role="alert">{erreur}</div>}

        <label className="champ">
          <span>Numéro de téléphone</span>
          <input type="tel" inputMode="tel" autoComplete="tel" placeholder="6XX XX XX XX"
                 value={telephone} onChange={e => setTelephone(e.target.value)} required />
        </label>

        <label className="champ">
          <span>Code PIN</span>
          <input className="pin" type="password" inputMode="numeric" autoComplete="current-password"
                 maxLength={6} placeholder="••••" value={pin}
                 onChange={e => setPin(e.target.value.replace(/\D/g, ''))} required />
          <small>Première connexion ? Choisissez un code de 4 à 6 chiffres : il deviendra votre code.</small>
        </label>

        <button className="btn" disabled={envoi || !telephone || pin.length < 4}>
          {envoi ? 'Connexion…' : 'Se connecter'}
        </button>
      </form>
    </main>
  );
}
