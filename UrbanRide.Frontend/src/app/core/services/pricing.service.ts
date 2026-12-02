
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
  ZoneDTO,
  ZoneInputDTO
} from '../models/zone.model';

import {
  TarifDTO,
  TarifInputDTO,
  EstimationDTO,
  EstimationParams
} from '../models/tarif.model';

import {
  PagedResultDTO
} from '../models/pagination.model';

@Injectable({
  providedIn: 'root'
})
export class PricingService {

  private readonly http = inject(HttpClient);

  // ==========================================
  // 1. GESTION DES ZONES
  // ==========================================

  getZones(
    page = 1,
    pageSize = 10
  ): Observable<PagedResultDTO<ZoneDTO>> {

    return this.http.get<PagedResultDTO<ZoneDTO>>(
      API_ENDPOINTS.ZONES.BASE,
      {
        params: { page, pageSize }
      }
    );

  }

  getZone(id: number): Observable<ZoneDTO> {

    return this.http.get<ZoneDTO>(
      API_ENDPOINTS.ZONES.BY_ID(id)
    );

  }

  createZone(dto: ZoneInputDTO): Observable<ZoneDTO> {

    return this.http.post<ZoneDTO>(
      API_ENDPOINTS.ZONES.BASE,
      dto
    );

  }

  updateZone(
    id: number,
    dto: ZoneInputDTO
  ): Observable<void> {

    return this.http.put<void>(
      API_ENDPOINTS.ZONES.BY_ID(id),
      dto
    );

  }

  deleteZone(id: number): Observable<void> {

    return this.http.delete<void>(
      API_ENDPOINTS.ZONES.BY_ID(id)
    );

  }

  // ==========================================
  // 2. RECUPERER TOUTES LES ZONES
  // ==========================================

  getToutesZones(): Observable<ZoneDTO[]> {

    return this.getZones(1, 100).pipe(

      expand(result =>
        result.page < result.totalPages

          ? this.getZones(result.page + 1, 100)

          : EMPTY
      ),

      reduce(
        (zones, result) => [
          ...zones,
          ...result.data
        ],

        [] as ZoneDTO[]
      )

    );

  }

  // ==========================================
  // 3. GESTION DES TARIFS
  // ==========================================

  getTarifs(
    page = 1,
    pageSize = 10
  ): Observable<PagedResultDTO<TarifDTO>> {

    return this.http.get<PagedResultDTO<TarifDTO>>(
      API_ENDPOINTS.TARIFS.BASE,
      {
        params: { page, pageSize }
      }
    );

  }

  getTarif(id: number): Observable<TarifDTO> {

    return this.http.get<TarifDTO>(
      API_ENDPOINTS.TARIFS.BY_ID(id)
    );

  }

  createTarif(
    dto: TarifInputDTO
  ): Observable<TarifDTO> {

    return this.http.post<TarifDTO>(
      API_ENDPOINTS.TARIFS.BASE,
      dto
    );

  }

  updateTarif(
    id: number,
    dto: TarifInputDTO
  ): Observable<void> {

    return this.http.put<void>(
      API_ENDPOINTS.TARIFS.BY_ID(id),
      dto
    );

  }

  deleteTarif(id: number): Observable<void> {

    return this.http.delete<void>(
      API_ENDPOINTS.TARIFS.BY_ID(id)
    );

  }

  // ==========================================
  // 4. ESTIMATION D'UNE COURSE
  // ==========================================

  estimerCourse(
    dto: EstimationParams
  ): Observable<EstimationDTO> {

    return this.http.get<EstimationDTO>(
      API_ENDPOINTS.TARIFS.ESTIMATION,
      {
        params: {
          zoneId: dto.zoneId,
          distanceKm: dto.distanceKm,
          dureeMinutes: dto.dureeMinutes
        }
      }
    );

  }

}
