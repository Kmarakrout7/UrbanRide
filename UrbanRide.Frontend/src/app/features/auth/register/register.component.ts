
import {
  Component,
  inject,
  signal
} from '@angular/core';

import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';

import { RouterLink } from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import { finalize } from 'rxjs';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  RegisterDTO
} from '../../../core/models/auth.model';

// Verifier la correspondance des mots de passe
function passwordsMatch(
  control: AbstractControl
): ValidationErrors | null {

  const password =
    control.get('password')?.value;

  const confirmation =
    control.get('confirmPassword')?.value;

  return password === confirmation
    ? null
    : { passwordMismatch: true };

}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {

  // ==========================================
  // 1. Injection des dependances
  // ==========================================

  private readonly fb = inject(FormBuilder);

  private readonly authService =
    inject(AuthService);

  // ==========================================
  // 2. Etat de l'interface
  // ==========================================

  protected readonly loading = signal(false);

  protected readonly success = signal(false);

  protected readonly errorMessage = signal('');

  protected readonly passwordVisible = signal(false);

  // ==========================================
  // 3. Formulaire d'inscription
  // ==========================================

  protected readonly registerForm =
    this.fb.nonNullable.group({

      prenom: [
        '',
        [
          Validators.required,
          Validators.maxLength(50),
          Validators.pattern(/\S/)
        ]
      ],

      nom: [
        '',
        [
          Validators.required,
          Validators.maxLength(50),
          Validators.pattern(/\S/)
        ]
      ],

      email: [
        '',
        [
          Validators.required,
          Validators.email
        ]
      ],

      password: [
        '',
        [
          Validators.required,
          Validators.minLength(8),
          Validators.pattern(
            /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9])[\s\S]+$/
          )
        ]
      ],

      confirmPassword: [
        '',
        Validators.required
      ]

    }, {
      validators: passwordsMatch
    });

  // ==========================================
  // 4. Afficher ou masquer le mot de passe
  // ==========================================

  protected togglePassword(): void {

    this.passwordVisible.update(value => !value);

  }

  // ==========================================
  // 5. Creer le compte
  // ==========================================

  protected register(): void {

    if (this.loading() || this.success()) {
      return;
    }

    this.errorMessage.set('');

    if (this.registerForm.invalid) {

      this.registerForm.markAllAsTouched();

      return;

    }

    const values = this.registerForm.getRawValue();

    const dto: RegisterDTO = {

      prenom: values.prenom.trim(),

      nom: values.nom.trim(),

      email: values.email.trim(),

      password: values.password

    };

    this.loading.set(true);

    this.authService.register(dto)
      .pipe(

        finalize(() => {

          this.loading.set(false);

        })

      )
      .subscribe({

        next: () => {

          this.success.set(true);

          this.registerForm.reset();

        },

        error: (error: unknown) => {

          this.gererErreur(error);

        }

      });

  }

  // ==========================================
  // 6. Gestion des erreurs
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
          'Le serveur est inaccessible. Vérifiez votre connexion.'
        );

        break;

      case 400:

        this.errorMessage.set(
          'Les informations saisies ne respectent pas les conditions de création du compte.'
        );

        break;

      case 409:

        this.errorMessage.set(
          'Cette adresse email est déjà utilisée.'
        );

        break;

      case 429:

        this.errorMessage.set(
          'Trop de tentatives. Veuillez réessayer ultérieurement.'
        );

        break;

      default:

        this.errorMessage.set(
          'Impossible de créer votre compte. Veuillez réessayer.'
        );

        break;

    }

  }

}
