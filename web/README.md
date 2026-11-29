# Impressions École — PWA

React 19 + TypeScript + Vite, installable sur le téléphone (vite-plugin-pwa / Workbox).
Aucune dépendance d'interface en plus : routeur maison, CSS simple avec mode sombre.

## Démarrer en local

```bash
cd web
cp .env.example .env        # VITE_API_URL=http://localhost:5000
npm install
npm run dev                 # http://localhost:5173 (origine déjà autorisée par l'API)
```

Le service worker (installation, réception des partages) ne tourne qu'avec le build :
`npm run build && npm run preview`. Le partage depuis WhatsApp se teste sur le téléphone,
une fois l'app déployée en HTTPS.

## Écrans de cette étape

| Route | Rôle |
| --- | --- |
| `/` | Présentation (page d'accueil déclarée à Google) |
| `/confidentialite` | Politique de confidentialité (exigée par Google) |
| `/connexion` | Téléphone + PIN ; le premier PIN choisi devient le code |
| `/app` | Tableau de bord selon le rôle |
| `/app/envoyer` | Affiche les fichiers reçus par « Partager » (le formulaire arrive à l'étape suivante) |

## Déployer sur Cloudflare Pages (gratuit)

1. Cloudflare → Workers & Pages → Créer → Pages → connecter le dépôt GitLab.
2. Réglages de build :
   - Répertoire racine : `web`
   - Commande : `npm run build`
   - Répertoire de sortie : `dist`
   - Variables : `VITE_API_URL=https://<ton-api>.onrender.com`, `VITE_CONTACT=<email de l'école>`, `NODE_VERSION=22`
3. Une fois déployé (`https://<projet>.pages.dev`), sur Render : `Front__Origine=https://<projet>.pages.dev`.

`public/_redirects` renvoie toutes les routes vers l'app, `public/_headers` empêche la mise en cache du service worker.

## Publier l'application Google (fin du mode Test)

1. Google Auth Platform → **Branding** :
   - Page d'accueil : `https://<projet>.pages.dev/`
   - Politique de confidentialité : `https://<projet>.pages.dev/confidentialite`
   - Domaine autorisé : `<projet>.pages.dev`
   - **Pas de logo** (un logo déclenche une vérification de marque de plusieurs jours).
2. Si Google demande de prouver la propriété du domaine : Search Console → « Préfixe d'URL » →
   méthode « Fichier HTML ». Dépose le fichier fourni dans `web/public/`, pousse, puis valide.
3. **Audience** → « Publier l'application ».
4. Régénère le jeton dans l'OAuth Playground (celui du mode Test ne devient pas permanent) et
   mets-le dans `GoogleDrive__RefreshToken` sur Render.

## Tester le partage depuis WhatsApp

1. Sur Android, ouvre `https://<projet>.pages.dev` dans Chrome → menu ⋮ → « Installer l'application ».
2. Dans WhatsApp, ouvre une image → Partager → **Impressions École**.
3. L'app s'ouvre sur « Envoyer un document » et liste le fichier reçu. Si tu n'es pas connecté,
   elle passe par la connexion puis revient sur cet écran.

Sur iPhone, le menu « Partager » ne propose pas les PWA : le bouton d'ajout de fichier (étape suivante) prendra le relais.
