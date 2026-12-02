
// ==========================================
// Paiement - Lecture
// ==========================================

export interface PaiementDTO {
  paiementId: number;
  courseId: number;
  montant: number;
  datePaiement: string;
  statut: string;
  modePaiement: string;
}
