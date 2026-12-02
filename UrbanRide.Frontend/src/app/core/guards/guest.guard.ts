
import { inject } from '@angular/core';

import {
  CanActivateFn,
  Router
} from '@angular/router';

import { AuthService } from '../services/auth.service';

import {
  NavigationService
} from '../services/navigation.service';

export const guestGuard: CanActivateFn = () => {

  const authService = inject(AuthService);

  const navigationService =
    inject(NavigationService);

  const router = inject(Router);

  // Utilisateur non connecte : acces autorise

  if (!authService.isAuthenticated()) {

    return true;

  }

  // Recuperer l'espace correspondant au role

  const destination =
    navigationService.getDestination(
      authService.getRoles()
    );

  // Session sans role reconnu

  if (!destination) {

    authService.logout();

    return true;

  }

  // Utilisateur deja connecte

  return router.createUrlTree([destination]);

};
