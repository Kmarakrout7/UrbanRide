
import { Injectable, inject } from '@angular/core';

import { HttpClient } from '@angular/common/http';

import {
  Observable,
  EMPTY,
  expand,
  reduce
} from 'rxjs';

import { API_ENDPOINTS } from '../config/api-endpoints';

import {
  ConducteurDTO,
  ConducteurInputDTO
} from '../models/conducteur.model';

import {
  VehiculeDTO,
  VehiculeInputDTO
} from '../models/vehicule.model';

import {
  PagedResultDTO
} from '../models/pagination.model';

@Injectable({
  providedIn: 'root'
})
export class DriverAdminService {

  private readonly http = inject(HttpClient);

  // ==========================================
  // CONDUCTEURS
  // ==========================================

  getConducteurs(
    page = 1,
    pageSize = 10
  ): Observable<PagedResultDTO<ConducteurDTO>> {

    return this.http.get<PagedResultDTO<ConducteurDTO>>(
      API_ENDPOINTS.CONDUCTEURS.BASE,
      {
        params: { page, pageSize }
      }
    );

  }

  getConducteur(id: number): Observable<ConducteurDTO> {

    return this.http.get<ConducteurDTO>(
      API_ENDPOINTS.CONDUCTEURS.BY_ID(id)
    );

  }

  createConducteur(
    dto: ConducteurInputDTO
  ): Observable<ConducteurDTO> {

    return this.http.post<ConducteurDTO>(
      API_ENDPOINTS.CONDUCTEURS.BASE,
      dto
    );

  }

  updateConducteur(
    id: number,
    dto: ConducteurInputDTO
  ): Observable<void> {

    return this.http.put<void>(
      API_ENDPOINTS.CONDUCTEURS.BY_ID(id),
      dto
    );

  }

  deleteConducteur(id: number): Observable<void> {

    return this.http.delete<void>(
      API_ENDPOINTS.CONDUCTEURS.BY_ID(id)
    );

  }

  // ==========================================
  // VEHICULES
  // ==========================================

  getVehicules(
    page = 1,
    pageSize = 10
  ): Observable<PagedResultDTO<VehiculeDTO>> {

    return this.http.get<PagedResultDTO<VehiculeDTO>>(
      API_ENDPOINTS.VEHICULES.BASE,
      {
        params: { page, pageSize }
      }
    );

  }

  getVehicule(id: number): Observable<VehiculeDTO> {

    return this.http.get<VehiculeDTO>(
      API_ENDPOINTS.VEHICULES.BY_ID(id)
    );

  }

  createVehicule(
    dto: VehiculeInputDTO
  ): Observable<VehiculeDTO> {

    return this.http.post<VehiculeDTO>(
      API_ENDPOINTS.VEHICULES.BASE,
      dto
    );

  }

  updateVehicule(
    id: number,
    dto: VehiculeInputDTO
  ): Observable<void> {

    return this.http.put<void>(
      API_ENDPOINTS.VEHICULES.BY_ID(id),
      dto
    );

  }

  deleteVehicule(id: number): Observable<void> {

    return this.http.delete<void>(
      API_ENDPOINTS.VEHICULES.BY_ID(id)
    );

  }

  // ==========================================
  // Conducteurs pour la liste deroulante
  // ==========================================

  getTousConducteurs(): Observable<ConducteurDTO[]> {

    return this.getConducteurs(1, 100).pipe(

      expand(result =>

        result.page < result.totalPages

          ? this.getConducteurs(
              result.page + 1,
              100
            )

          : EMPTY

      ),

      reduce(
        (conducteurs, result) =>
          [...conducteurs, ...result.data],

        [] as ConducteurDTO[]
      )

    );

  }

}
