
// ==========================================
// Zone - Lecture
// ==========================================

export interface ZoneDTO {
  zoneId: number;
  nom: string;
  ville: string;
  description: string;
}

// ==========================================
// Zone - Creation et modification
// ==========================================

export interface ZoneInputDTO {
  nom: string;
  ville: string;
  description: string;
}
