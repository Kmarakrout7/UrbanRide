
import { environment } from '../../../environments/environment';

const API_URL = environment.apiUrl;

export const API_ENDPOINTS = {

  // ==========================================
  // Authentication - Gateway
  // ==========================================

  AUTH: {
    LOGIN: `${API_URL}/Auth/login`,
    REGISTER: `${API_URL}/Auth/register`,
    ME: `${API_URL}/Auth/me`
  },

  // ==========================================
  // DriverService - Conducteurs
  // ==========================================

  CONDUCTEURS: {
    BASE: `${API_URL}/Conducteur`,

    BY_ID: (id: number) =>
      `${API_URL}/Conducteur/${id}`,

    DISPONIBLES:
      `${API_URL}/Conducteur/disponibles`,

    DISPONIBILITE: (id: number) =>
      `${API_URL}/Conducteur/${id}/disponibilite`
  },

  // ==========================================
  // DriverService - Vehicules
  // ==========================================

  VEHICULES: {
    BASE: `${API_URL}/Vehicule`,

    BY_ID: (id: number) =>
      `${API_URL}/Vehicule/${id}`
  },

  // ==========================================
  // PricingService - Zones
  // ==========================================

  ZONES: {
    BASE: `${API_URL}/Zone`,

    BY_ID: (id: number) =>
      `${API_URL}/Zone/${id}`
  },

  // ==========================================
  // PricingService - Tarifs
  // ==========================================

  TARIFS: {
    BASE: `${API_URL}/Tarif`,

    BY_ID: (id: number) =>
      `${API_URL}/Tarif/${id}`,

    ESTIMATION:
      `${API_URL}/Tarif/estimation`
  },

  // ==========================================
  // RideService - Courses
  // ==========================================

  COURSES: {
    BASE: `${API_URL}/Course`,

    BY_ID: (id: number) =>
      `${API_URL}/Course/${id}`,

    PAR_PASSAGER: (id: string) =>
      `${API_URL}/Course/passager/${encodeURIComponent(id)}`,

    PAR_CONDUCTEUR: (id: number) =>
      `${API_URL}/Course/conducteur/${id}`,

    DEMARRER: (id: number) =>
      `${API_URL}/Course/${id}/demarrer`,

    TERMINER: (id: number) =>
      `${API_URL}/Course/${id}/terminer`,

    ANNULER: (id: number) =>
      `${API_URL}/Course/${id}/annuler`
  },

  // ==========================================
  // PaymentService - Paiements
  // ==========================================

  PAIEMENTS: {
    BASE: `${API_URL}/Paiement`,

    BY_ID: (id: number) =>
      `${API_URL}/Paiement/${id}`,

    PAR_COURSE: (id: number) =>
      `${API_URL}/Paiement/course/${id}`
  }

} as const;
