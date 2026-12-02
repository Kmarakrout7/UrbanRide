
export type RoleUtilisateur =
  | 'Admin'
  | 'Passager'
  | 'Conducteur';

// ==========================================
// Connexion
// ==========================================

export interface LoginDTO {
  email: string;
  password: string;
}

// ==========================================
// Inscription
// ==========================================

export interface RegisterDTO {
  prenom: string;
  nom: string;
  email: string;
  password: string;
}

// ==========================================
// Profil utilisateur connecte
// ==========================================

export interface UtilisateurDTO {
  userId: string;
  email: string | null;
  prenom: string;
  nom: string;
  roles: RoleUtilisateur[];
}

// ==========================================
// Reponse apres authentification
// ==========================================

export interface AuthResponseDTO
  extends UtilisateurDTO {

  email: string;
  token: string;
  expiration: string;
}

// ==========================================
// Reponse apres inscription
// ==========================================

export interface RegisterResponseDTO {
  message: string;
  userId: string;
  email: string | null;
  role: 'Passager';
}
