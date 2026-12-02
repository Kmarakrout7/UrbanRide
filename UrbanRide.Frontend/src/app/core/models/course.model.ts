
// ==========================================
// Statuts de la course
// ==========================================

export enum StatutCourse {
  EnAttente = 'EnAttente',
  Acceptee = 'Acceptee',
  EnCours = 'EnCours',
  Terminee = 'Terminee',
  Annulee = 'Annulee'
}

// ==========================================
// Course - Lecture
// ==========================================

export interface CourseDTO {
  courseId: number;
  passagerId: string;
  conducteurId: number | null;
  zoneId: number;

  adresseDepart: string;
  adresseArrivee: string;

  distanceKm: number;
  dureeMinutes: number;
  prixEstime: number;

  dateDemande: string;
  dateFin: string | null;

  statut: StatutCourse;
  paiementEffectue: boolean;
}

// ==========================================
// Demande de creation d'une course
// ==========================================

export interface CourseInputDTO {
  passagerId: string;
  zoneId: number;

  adresseDepart: string;
  adresseArrivee: string;

  distanceKm: number;
  dureeMinutes: number;
}
