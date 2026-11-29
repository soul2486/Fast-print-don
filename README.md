# Impressions École — API

API .NET 10 de l'application de gestion des demandes d'impression (voir le cahier des charges v3).
Clean Architecture, dispatcher CQRS maison (sans MediatR), PostgreSQL via EF Core, fichiers sur Google Drive.

## Structure

| Projet | Rôle |
| --- | --- |
| `src/Domain` | Entités et règles métier, sans aucune dépendance |
| `src/Application` | Commandes et requêtes (CQRS), interfaces |
| `src/Infrastructure` | EF Core / Npgsql, Google Drive, PIN, JWT, doublons, recherche |
| `src/Api` | Minimal APIs, authentification, OpenAPI + Scalar, démarrage |
| `tests/Domain.Tests` | Tests unitaires de l'agrégat `Demande`, du téléphone et du calendrier |
| `tools/test-envoi-drive.html` | Page de test du parcours d'envoi complet |

## Démarrer en local

```bash
docker compose -f docker-compose.dev.yml up -d
dotnet tool install --global dotnet-ef
dotnet build
dotnet test
dotnet ef migrations add Initial -p src/ImpressionsEcole.Infrastructure -s src/ImpressionsEcole.Api -o Persistence/Migrations
dotnet run --project src/ImpressionsEcole.Api
```

- Documentation interactive : `http://localhost:5000/scalar` (en développement, ou avec `Docs__Activer=true`).
  Connecte-toi avec `POST /api/auth/connexion`, puis colle le jeton dans « Authentication ».
- Au premier démarrage, l'API applique la migration et crée les sections, niveaux, classes, matières,
  types de document et le compte imprimeur (`Admin:Telephone`). Le premier PIN saisi devient le PIN du compte.

## Endpoints

| Méthode | Route | Qui |
| --- | --- | --- |
| POST | `/api/auth/connexion` | Tous (limité à 10 essais/min) |
| GET | `/api/referentiels/choix` | Connecté — toutes les classes, les siennes marquées `suggeree` |
| POST | `/api/doublons/verifier` | Connecté — avant l'envoi |
| POST | `/api/fichiers/session` | Connecté — URL d'envoi Drive |
| POST | `/api/demandes` | Connecté — une ou plusieurs classes |
| GET | `/api/demandes` | Enseignant : les siennes ; imprimeur/directeur : toutes (par défaut, « à faire ») |
| GET | `/api/demandes/{id}` | Détail + historique ; passe à « Vu » quand l'imprimeur l'ouvre |
| POST | `/api/demandes/{id}/statut` | Imprimeur |
| PUT | `/api/demandes/{id}/classement` | Imprimeur |
| POST | `/api/demandes/{id}/mise-en-page` | Imprimeur — joint sa version retravaillée |
| GET/POST/PUT | `/api/admin/utilisateurs…` | Imprimeur — comptes, affectations, PIN oublié, activation |
| GET/POST | `/api/admin/referentiels`, `/niveaux/{id}/classes`, `/sections/{id}/matieres`… | Imprimeur — listes |

Le téléphone est enregistré au format `+237XXXXXXXXX` : « 677 12 34 56 » et « +237 677-12-34-56 » désignent le même compte.

## Obtenir l'accès Google Drive (gratuit)

1. Crée un compte Gmail dédié à l'école, puis un dossier « ImpressionsEcole » dans son Drive. L'identifiant du dossier est la fin de son URL → `GoogleDrive__DossierId`.
2. Sur console.cloud.google.com, avec ce compte : crée un projet, active **Google Drive API**.
3. Écran de consentement OAuth : type « Externe », ajoute le compte de l'école comme utilisateur, portée `.../auth/drive.file`.
   **Passe ensuite l'application en « En production »** : en mode « Test », le jeton expire au bout de 7 jours.
   La portée `drive.file` ne demande pas de vérification par Google.
4. Identifiants → « ID client OAuth », type « Application Web », URI de redirection `https://developers.google.com/oauthplayground` → `ClientId`, `ClientSecret`.
5. Sur l'OAuth Playground (roue dentée → « Use your own OAuth credentials »), autorise la portée `https://www.googleapis.com/auth/drive.file` avec le compte de l'école, puis « Exchange authorization code for tokens » → `RefreshToken`.

En local, mets les identifiants sensibles dans les *user secrets* plutôt que dans `appsettings` :
`dotnet user-secrets set "GoogleDrive:ClientSecret" "COLLER_ICI_LE_CLIENT_SECRET" --project src/ImpressionsEcole.Api`
`dotnet user-secrets set "GoogleDrive:RefreshToken" "COLLER_ICI_LE_REFRESH_TOKEN" --project src/ImpressionsEcole.Api`

## Tester l'envoi direct vers Drive (à faire avant le front)

1. Lance l'API comme ci-dessus, avec les secrets Google renseignés.
2. Sers la page de test sur l'origine autorisée (`Front:Origine`, par défaut le port 5173) :
   `npx serve -l 5173 tools` ou `python -m http.server 5173 -d tools`
3. Ouvre `http://localhost:5173/test-envoi-drive.html`, connecte-toi, choisis une image, envoie.

Si le journal affiche « Parcours complet validé », l'envoi direct fonctionne et le front suivra ce schéma.
Si l'envoi vers Google échoue avec une erreur CORS (visible dans la console du navigateur), envoie-moi le message :
on basculera sur un plan B (envoi via l'API avec images compressées, ou autre stockage).

Refais aussi le test depuis ton téléphone, sur le même Wi-Fi (adresse IP du PC à la place de `localhost`, et ajoute-la à `Front:Origine`).

## Variables d'environnement sur Render

| Variable | Exemple |
| --- | --- |
| `ConnectionStrings__Default` | Chaîne Npgsql de Neon (`Host=...;SSL Mode=Require`) |
| `Jwt__Cle` | Chaîne aléatoire de 32 caractères ou plus |
| `Front__Origine` | `https://<projet>.pages.dev` |
| `Admin__Nom`, `Admin__Telephone` | `Souley`, `+2376XXXXXXXX` |
| `GoogleDrive__ClientId`, `__ClientSecret`, `__RefreshToken`, `__DossierId` | Compte Gmail de l'école |
| `Docs__Activer` | `false` en service, `true` le temps d'un test |

Chemin de santé à déclarer à Render et à cron-job.org : `/sante`.

## Parcours d'envoi d'un fichier (pour le front)

1. Le téléphone calcule le SHA-256 et le dHash (le dHash est envoyé **en texte** : c'est un entier 64 bits), puis appelle `POST /api/doublons/verifier`.
2. Il demande une URL d'envoi : `POST /api/fichiers/session`.
3. Il envoie le fichier à cette URL (`PUT`), directement chez Google Drive, et récupère son `id`.
4. Il enregistre la demande : `POST /api/demandes` avec les classes, les copies et les identifiants Drive.

## Points à valider aux premiers tests

- L'envoi direct navigateur → Drive (page de test ci-dessus).
- Le seuil de distance des doublons visuels (6 bits sur 64 au départ, dans `VerifierDoublons`).
- Les versions des paquets : passer au dernier patch dans `Directory.Packages.props` (garde ta version de Scalar).
- Le découpage des trimestres dans `Domain/Common/Calendrier.cs`.
- Les liens Drive du détail d'une demande ne s'ouvrent que pour le compte de l'école ; l'aperçu dans l'app viendra avec le front.
