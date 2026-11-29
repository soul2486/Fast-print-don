// Contrats de l'API (voir le README du backend).
export type Role = 'Enseignant' | 'Imprimeur' | 'Directeur';
export type Statut = 'Envoye' | 'Vu' | 'AMettreEnPage' | 'Pret' | 'Imprime' | 'Archive';

export interface ConnexionResultat { jeton: string; nom: string; role: Role; premierPin: boolean }

export interface Probleme { status: number; title: string }
