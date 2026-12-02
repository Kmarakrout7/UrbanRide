
import { Injectable, inject } from '@angular/core';

import {
  HttpClient,
  HttpErrorResponse
} from '@angular/common/http';

import {
  Observable,
  of,
  map,
  catchError
} from 'rxjs';

import { API_ENDPOINTS } from '../config/api-endpoints';

export interface GatewayConnectionResult {
  connected: boolean;
  status: number;
  message: string;
}

@Injectable({
  providedIn: 'root'
})
export class GatewayService {

  private readonly http = inject(HttpClient);

  verifierConnexion(): Observable<GatewayConnectionResult> {

    return this.http.get(
      API_ENDPOINTS.AUTH.ME,
      {
        observe: 'response'
      }
    ).pipe(

      map(response => ({
        connected: true,
        status: response.status,
        message: 'Connexion au Gateway réussie.'
      })),

      catchError((error: HttpErrorResponse) => {

        if (error.status === 401) {

          return of({
            connected: true,
            status: 401,
            message: 'Gateway accessible. Authentification requise.'
          });

        }

        return of({
          connected: false,
          status: error.status,
          message: 'Impossible de valider la connexion au Gateway.'
        });

      })

    );

  }

}
