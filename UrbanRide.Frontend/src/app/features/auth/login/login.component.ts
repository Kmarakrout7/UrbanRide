
import {
  Component,
  OnInit,
  inject,
  signal
} from '@angular/core';
import {
  NavigationService
} from '../../../core/services/navigation.service';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  HttpErrorResponse
} from '@angular/common/http';

import { Router, RouterLink } from '@angular/router';

import { finalize } from 'rxjs';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  RoleUtilisateur
} from '../../../core/models/auth.model';

@Component({
  selector: 'app-login',

  standalone: true,

  imports: [
  ReactiveFormsModule,
  RouterLink
],

  templateUrl: './login.component.html',

  styleUrl: './login.component.scss'
})
export class LoginComponent implements OnInit {

  // ==========================================
  // 1. Injection des dependances
  // ==========================================

  private readonly fb = inject(FormBuilder);

  private readonly authService =
    inject(AuthService);

  private readonly router = inject(Router);
private readonly navigationService =
  inject(NavigationService);
  // ==========================================
  // 2. Etat de l'interface
  // ==========================================

  protected readonly loading = signal(false);

  protected readonly errorMessage = signal('');

  protected readonly passwordVisible = signal(false);

  // ==========================================
  // 3. Formulaire de connexion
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

  // ==========================================
  // 4. Verification de la session existante
  // ==========================================

  ngOnInit(): void {

    const session = this.authService.getSession();

    if (session) {

      this.redirigerUtilisateur(session.roles);

    }

  }

  // ==========================================
  // 5. Afficher ou masquer le mot de passe
  // ==========================================

  protected togglePassword(): void {

    this.passwordVisible.update(value => !value);

  }

  // ==========================================
  // 6. Authentification
  // ==========================================

  protected login(): void {

    if (this.loading()) {
      return;
    }

    this.errorMessage.set('');

    if (this.loginForm.invalid) {

      this.loginForm.markAllAsTouched();

      return;

    }

    this.loading.set(true);

    const dto = this.loginForm.getRawValue();

    this.authService.login({

      email: dto.email.trim(),

      password: dto.password

    }).pipe(

      finalize(() => {

        this.loading.set(false);

      })

    ).subscribe({

      next: response => {

        this.loginForm.controls.password.reset();

        this.redirigerUtilisateur(response.roles);

      },

      error: (error: unknown) => {

        this.gererErreur(error);

      }

    });

  }

  // ==========================================
  // 7. Redirection selon le role
  // ==========================================

  
private redirigerUtilisateur(
  roles: RoleUtilisateur[]
): void {

  const destination =
    this.navigationService.getDestination(roles);

  if (!destination) {

    this.authService.logout();

    this.errorMessage.set(
      'Aucun rôle valide associé à votre compte.'
    );

    return;

  }

  void this.router.navigate(
    [destination],
    { replaceUrl: true }
  ).then(success => {

    if (!success) {

      this.errorMessage.set(
        'Impossible d’accéder à votre espace.'
      );

    }

  }).catch(() => {

    this.errorMessage.set(
      'Une erreur de navigation est survenue.'
    );

  });

}


  // ==========================================
  // 8. Gestion des erreurs HTTP
  // ==========================================

  private gererErreur(error: unknown): void {

    if (!(error instanceof HttpErrorResponse)) {

      this.errorMessage.set(
        'Une erreur inattendue est survenue.'
      );

      return;

    }

    switch (error.status) {

      case 0:

        this.errorMessage.set(
          'Le serveur est actuellement inaccessible. Veuillez réessayer.'
        );

        break;

      case 400:

        this.errorMessage.set(
          'Veuillez vérifier les informations saisies.'
        );

        break;

      case 401:

        this.errorMessage.set(
          'Adresse email ou mot de passe incorrect.'
        );

        break;

      case 403:

        this.errorMessage.set(
          'Votre compte ne peut pas accéder à cette application.'
        );

        break;

      case 429:

        this.errorMessage.set(
          'Trop de tentatives. Veuillez réessayer ultérieurement.'
        );

        break;

      default:

        this.errorMessage.set(
          'Une erreur serveur est survenue. Veuillez réessayer.'
        );

        break;

    }

  }

}
