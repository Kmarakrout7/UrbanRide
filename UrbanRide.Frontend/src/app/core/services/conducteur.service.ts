
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

import {
  ConducteurDTO,
  DisponibiliteDTO
} from '../models/conducteur.model';

import { API_ENDPOINTS } from '../config/api-endpoints';

@Injectable({
  providedIn: 'root'
})
export class ConducteurService {

  private readonly http = inject(HttpClient);

  // Recuperer automatiquement le profil connecte

  getMonProfil(): Observable<ConducteurDTO> {

    return this.http.get<ConducteurDTO>(
      `${environment.apiUrl}/Auth/conducteur`
    );

  }

  // Modifier la disponibilite

  updateDisponibilite(
    conducteurId: number,
    disponible: boolean
  ): Observable<void> {

    const dto: DisponibiliteDTO = {
      disponible
    };

    return this.http.patch<void>(
      API_ENDPOINTS.CONDUCTEURS.DISPONIBILITE(conducteurId),
      dto
    );

  }

}
