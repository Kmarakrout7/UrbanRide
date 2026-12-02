
import { Injectable, inject } from '@angular/core';

import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';

import { API_ENDPOINTS } from '../config/api-endpoints';

import {
  PaiementDTO
} from '../models/paiement.model';

import {
  PagedResultDTO
} from '../models/pagination.model';

@Injectable({
  providedIn: 'root'
})
export class PaiementService {

  private readonly http = inject(HttpClient);

  // Liste paginee des paiements

  getPaiements(
    page = 1,
    pageSize = 10
  ): Observable<PagedResultDTO<PaiementDTO>> {

    return this.http.get<PagedResultDTO<PaiementDTO>>(
      API_ENDPOINTS.PAIEMENTS.BASE,
      {
        params: { page, pageSize }
      }
    );

  }

  // Paiement par identifiant

  getPaiement(id: number): Observable<PaiementDTO> {

    return this.http.get<PaiementDTO>(
      API_ENDPOINTS.PAIEMENTS.BY_ID(id)
    );

  }

  // Paiement associe a une course

  getPaiementParCourse(
    courseId: number
  ): Observable<PaiementDTO> {

    return this.http.get<PaiementDTO>(
      API_ENDPOINTS.PAIEMENTS.PAR_COURSE(courseId)
    );

  }

}
