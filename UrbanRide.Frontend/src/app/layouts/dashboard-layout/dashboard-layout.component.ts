
import {
  Component,
  effect,
  inject,
  signal
} from '@angular/core';

import {
  ActivatedRoute,
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import {
  AuthService
} from '../../core/services/auth.service';

import {
  RoleUtilisateur
} from '../../core/models/auth.model';

@Component({
  selector: 'app-dashboard-layout',

  standalone: true,

  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],

  templateUrl: './dashboard-layout.component.html',

  styleUrl: './dashboard-layout.component.scss'
})
export class DashboardLayoutComponent {

  protected readonly auth = inject(AuthService);

  private readonly route = inject(ActivatedRoute);

  private readonly router = inject(Router);

  protected readonly role =
    this.route.snapshot.data['espace'] as RoleUtilisateur;

  protected readonly home =
    '/' + this.role.toLowerCase();

  protected readonly menuOpen = signal(false);

  protected readonly prochainsMenus:
    Record<RoleUtilisateur, string[]> = {

    Admin: [
      'Conducteurs',
      'Véhicules',
      'Zones',
      'Tarifs',
      'Paiements'
    ],

    Passager: [
      'Nouvelle course',
      'Historique',
      'Paiements'
    ],

    Conducteur: [
      'Disponibilité',
      'Mes missions',
      'Historique'
    ]

  };

  constructor() {

    effect(onCleanup => {

      const session = this.auth.session();

      if (!session) {

        void this.router.navigate(
          ['/login'],
          { replaceUrl: true }
        );

        return;

      }

      const remaining =
        Date.parse(session.expiration) - Date.now();

      const timer = setTimeout(
        () => this.auth.getSession(),

        Math.max(
          0,
          Math.min(
            Number.isFinite(remaining) ? remaining : 0,
            15000
          )
        )
      );

      const interval = setInterval(
        () => this.auth.getSession(),
        15000
      );

      onCleanup(() => {

        clearTimeout(timer);

        clearInterval(interval);

      });

    });

  }

  protected toggleMenu(): void {

    this.menuOpen.update(value => !value);

  }

  protected logout(): void {

    this.auth.logout();

  }

}
