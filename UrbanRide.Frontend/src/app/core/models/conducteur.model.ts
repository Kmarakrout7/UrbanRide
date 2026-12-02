
// ==========================================
// Conducteur - Lecture
// ==========================================

export interface ConducteurDTO {
  conducteurId: number;
  utilisateurId: string;
  nom: string;
  prenom: string;
  telephone: string;
  numeroPermis: string;
  disponible: boolean;
}

// ==========================================
// Conducteur - Creation et modification
// ==========================================

export interface ConducteurInputDTO {
  utilisateurId: string;
  nom: string;
  prenom: string;
  telephone: string;
  numeroPermis: string;
}

// ==========================================
// Modification de la disponibilite
// ==========================================

export interface DisponibiliteDTO {
  disponible: boolean;
}
