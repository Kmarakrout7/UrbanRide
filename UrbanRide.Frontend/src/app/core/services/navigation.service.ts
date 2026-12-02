
import {
  Injectable,
  inject
} from '@angular/core';

import { Router } from '@angular/router';

import {
  RoleUtilisateur
} from '../models/auth.model';

import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class NavigationService {

  private readonly router = inject(Router);

  private readonly authService = inject(AuthService);

  // ==========================================
  // 1. Determiner l'espace utilisateur
  // ==========================================

  getDestination(
    roles: RoleUtilisateur[]
  ): string | null {

    if (roles.includes('Admin')) {
      return '/admin';
    }

    if (roles.includes('Passager')) {
      return '/passager';
    }

    if (roles.includes('Conducteur')) {
      return '/conducteur';
    }

    return null;

  }

  // ==========================================
  // 2. Redirection vers son espace
  // ==========================================

  allerVersMonEspace(): Promise<boolean> {

    const destination = this.getDestination(
      this.authService.getRoles()
    );

    if (!destination) {

      this.authService.logout();

      return this.router.navigate(['/login']);

    }

    return this.router.navigate([destination]);

  }

  // ==========================================
  // 3. Deconnexion
  // ==========================================

  deconnecter(): Promise<boolean> {

    this.authService.logout();

    return this.router.navigate(
      ['/login'],
      { replaceUrl: true }
    );

  }

}
