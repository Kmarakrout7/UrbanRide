
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

export interface CreateConducteurRequest {
  nom: string;
  prenom: string;
  email: string;
  password: string;
  telephone: string;
  numeroPermis: string;
}

export interface CreateConducteurResponse {
  message: string;
  utilisateurId: string;
  email: string;
  nom: string;
  prenom: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class ConducteurAccountService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiUrl}/Auth/creer-conducteur`;

  creerConducteur(
    conducteur: CreateConducteurRequest
  ): Observable<CreateConducteurResponse> {

    return this.http.post<CreateConducteurResponse>(
      this.apiUrl,
      conducteur
    );

  }
}
