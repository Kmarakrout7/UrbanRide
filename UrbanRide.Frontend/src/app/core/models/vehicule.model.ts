
// ==========================================
// Vehicule - Lecture
// ==========================================

export interface VehiculeDTO {
  vehiculeId: number;
  marque: string;
  modele: string;
  matricule: string;
  couleur: string;
  nombrePlaces: number;
  conducteurId: number;
}

// ==========================================
// Vehicule - Creation et modification
// ==========================================

export interface VehiculeInputDTO {
  marque: string;
  modele: string;
  matricule: string;
  couleur: string;
  nombrePlaces: number;
  conducteurId: number;
}
