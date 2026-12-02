
import { inject } from '@angular/core';

import {
  CanActivateFn,
  Router
} from '@angular/router';

import { AuthService } from '../services/auth.service';

import {
  RoleUtilisateur
} from '../models/auth.model';

export const roleGuard: CanActivateFn =
  (route, state) => {

    const authService = inject(AuthService);

    const router = inject(Router);

    // ==========================================
    // 1. Verifier l'authentification
    // ==========================================

    if (!authService.isAuthenticated()) {

      return router.createUrlTree(
        ['/login'],
        {
          queryParams: {
            returnUrl: state.url
          }
        }
      );

    }

    // ==========================================
    // 2. Recuperer les roles autorises
    // ==========================================

    const rolesAutorises =
      route.data['roles'] as
        RoleUtilisateur[] | undefined;

    // Refuser si aucun role n'est configure
    if (!rolesAutorises?.length) {

      return router.createUrlTree(
        ['/access-denied']
      );

    }

    // ==========================================
    // 3. Verifier les permissions utilisateur
    // ==========================================

    const accesAutorise =
      rolesAutorises.some(role =>
        authService.hasRole(role)
      );

    if (accesAutorise) {

      return true;

    }

    // ==========================================
    // 4. Refuser l'acces
    // ==========================================

    return router.createUrlTree(
      ['/access-denied']
    );

  };
