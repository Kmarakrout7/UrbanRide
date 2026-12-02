
import {
  Component,
  inject,
  signal
} from '@angular/core';


import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  HttpErrorResponse
} from '@angular/common/http';

import { finalize } from 'rxjs';

import {
  GatewayService,
  GatewayConnectionResult
} from '../../../core/services/gateway.service';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  UtilisateurDTO
} from '../../../core/models/auth.model';

@Component({
  selector: 'app-auth-test',
  standalone: true,

  imports: [
    ReactiveFormsModule
  ],

  templateUrl: './auth-test.component.html',
  styleUrl: './auth-test.component.scss'
})
export class AuthTestComponent {

  protected readonly title = 'UrbanRide';

  private readonly gatewayService =
    inject(GatewayService);

  protected readonly authService =
    inject(AuthService);

  private readonly fb = inject(FormBuilder);

  // ==========================================
  // Test de connexion au Gateway
  // ==========================================

  protected readonly loading = signal(false);

  protected readonly connexion =
    signal<GatewayConnectionResult | null>(null);

  protected testerConnexion(): void {

    this.loading.set(true);

    this.connexion.set(null);

    this.gatewayService
      .verifierConnexion()
      .subscribe(result => {

        this.connexion.set(result);

        this.loading.set(false);

      });

  }

  // ==========================================
  // Formulaire d'authentification
  // ==========================================

  protected readonly loginForm =
    this.fb.nonNullable.group({

      email: [
        '',
        [
          Validators.required,
          Validators.email
        ]
      ],

      password: [
        '',
        Validators.required
      ]

    });

  protected readonly authLoading =
    signal(false);

  protected readonly authError =
    signal('');

  protected readonly authMessage =
    signal('');

  protected readonly profil =
    signal<UtilisateurDTO | null>(null);

  // ==========================================
  // Tester la connexion avec Identity
  // ==========================================

  protected testerLogin(): void {

    this.authError.set('');

    this.authMessage.set('');

    this.profil.set(null);

    if (this.loginForm.invalid) {

      this.loginForm.markAllAsTouched();

      this.authError.set(
        'Veuillez renseigner un email valide et un mot de passe.'
      );

      return;

    }

    this.authLoading.set(true);

    const dto = this.loginForm.getRawValue();

    this.authService.login({

      email: dto.email.trim(),

      password: dto.password

    }).pipe(

      finalize(() => {
        this.authLoading.set(false);
      })

    ).subscribe({

      next: () => {

        this.authMessage.set(
          'Authentification réussie. JWT reçu.'
        );

        this.loginForm.reset();

      },

      error: (error: HttpErrorResponse) => {

        this.afficherErreur(error);

      }

    });

  }

  // ==========================================
  // Tester le profil avec JWT
  // ==========================================

  protected testerProfil(): void {

    this.authError.set('');

    this.authMessage.set('');

    this.profil.set(null);

    if (!this.authService.isAuthenticated()) {

      this.authError.set(
        'Session expirée ou utilisateur non connecté.'
      );

      return;

    }

    this.authLoading.set(true);

    this.authService.getProfil()
      .pipe(

        finalize(() => {
          this.authLoading.set(false);
        })

      )
      .subscribe({

        next: response => {

          this.profil.set(response);

          this.authMessage.set(
            'Profil récupéré avec succès. JWT accepté.'
          );

        },

        error: (error: unknown) => {

          if (
            error instanceof HttpErrorResponse
            && error.status === 401
          ) {
            this.authService.logout();
          }

          this.afficherErreur(error);

        }

      });

  }

  // ==========================================
  // Deconnexion
  // ==========================================

  protected testerLogout(): void {

    this.authService.logout();

    this.profil.set(null);

    this.authError.set('');

    this.authMessage.set(
      'Déconnexion réussie.'
    );

    this.loginForm.reset();

  }

  // ==========================================
  // Gestion des erreurs HTTP
  // ==========================================

  private afficherErreur(error: unknown): void {

    if (!(error instanceof HttpErrorResponse)) {

      this.authError.set(
        'Une erreur est survenue.'
      );

      return;

    }

    if (error.status === 0) {

      this.authError.set(
        'Gateway inaccessible. Vérifiez le Backend.'
      );

    } else if (error.status === 401) {

      this.authError.set(
        'Identifiants incorrects ou authentification refusée.'
      );

    } else if (error.status === 403) {

      this.authError.set(
        'Accès non autorisé.'
      );

    } else if (error.status === 400) {

      this.authError.set(
        'Les informations saisies sont invalides.'
      );

    } else {

      this.authError.set(
        `Une erreur est survenue (HTTP ${error.status}).`
      );

    }

  }

}
