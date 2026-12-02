
import { inject } from '@angular/core';

import {
  HttpInterceptorFn,
  HttpErrorResponse
} from '@angular/common/http';

import {
  catchError,
  throwError
} from 'rxjs';

import { AuthService } from '../services/auth.service';

import { environment } from '../../../environments/environment';

export const jwtInterceptor: HttpInterceptorFn =
  (req, next) => {

    // ==========================================
    // 1. Verifier la destination de la requete
    // ==========================================

    const apiUrl = new URL(
      environment.apiUrl,
      document.baseURI
    );

    const requestUrl = new URL(
      req.url,
      document.baseURI
    );

    const apiPath =
      apiUrl.pathname.replace(/\/+$/, '');

    const isGatewayRequest =
      requestUrl.origin === apiUrl.origin
      && (
        requestUrl.pathname === apiPath
        || requestUrl.pathname.startsWith(
          `${apiPath}/`
        )
      );

    if (!isGatewayRequest) {
      return next(req);
    }

    // ==========================================
    // 2. Exclure les endpoints publics
    // ==========================================

    const path =
      requestUrl.pathname
        .replace(/\/+$/, '')
        .toLowerCase();

    const isPublicAuthRequest =
      path === `${apiPath}/auth/login`.toLowerCase()
      || path === `${apiPath}/auth/register`.toLowerCase();

    if (isPublicAuthRequest) {
      return next(req);
    }

    // ==========================================
    // 3. Recuperer le token JWT
    // ==========================================

    const authService = inject(AuthService);

    const token = authService.getToken();

    // ==========================================
    // 4. Ajouter le token a la requete
    // ==========================================

    const authRequest = token
      ? req.clone({
          setHeaders: {
            Authorization: `Bearer ${token}`
          }
        })
      : req;

    // ==========================================
    // 5. Gestion des erreurs d'authentification
    // ==========================================

    return next(authRequest).pipe(

      catchError((error: HttpErrorResponse) => {

        if (
          error.status === 401
          && token
          && authService.getToken() === token
        ) {

          authService.logout();

        }

        return throwError(() => error);

      })

    );

  };
