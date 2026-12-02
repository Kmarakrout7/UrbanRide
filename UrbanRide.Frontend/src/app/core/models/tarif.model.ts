
// ==========================================
// Tarif - Lecture
// ==========================================

export interface TarifDTO {
  tarifId: number;
  prixBase: number;
  prixParKm: number;
  prixParMinute: number;
  zoneId: number;
}

// ==========================================
// Tarif - Creation et modification
// ==========================================

export interface TarifInputDTO {
  prixBase: number;
  prixParKm: number;
  prixParMinute: number;
  zoneId: number;
}

// ==========================================
// Parametres de demande d'estimation
// ==========================================

export interface EstimationParams {
  zoneId: number;
  distanceKm: number;
  dureeMinutes: number;
}

// ==========================================
// Resultat de l'estimation
// ==========================================

export interface EstimationDTO {
  zoneId: number;
  distanceKm: number;
  dureeMinutes: number;
  prixEstime: number;
}
