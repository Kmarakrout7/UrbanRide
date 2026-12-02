
import { TestBed } from '@angular/core/testing';

import {
  Router,
  provideRouter
} from '@angular/router';

import {
  HttpErrorResponse
} from '@angular/common/http';

import { of, throwError } from 'rxjs';

import { vi } from 'vitest';

import { LoginComponent } from './login.component';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  LoginDTO,
  AuthResponseDTO
} from '../../../core/models/auth.model';

describe('LoginComponent', () => {

  let loginCalled: boolean;

  let loginFailed: boolean;

  let destination: string[] | null;

  const response: AuthResponseDTO = {

    userId: 'test-admin-id',
    email: 'admin@urbanride.test',
    prenom: 'Admin',
    nom: 'UrbanRide',
    roles: ['Admin'],
    token: 'test-token',
    expiration: '2099-01-01T00:00:00Z'

  };

  beforeEach(async () => {

    loginCalled = false;

    loginFailed = false;

    destination = null;

    await TestBed.configureTestingModule({

      imports: [LoginComponent],

      providers: [

        // Configuration complete du Router Angular
        provideRouter([]),

        // Simulation du service d'authentification
        {
          provide: AuthService,

          useValue: {

            getSession: () => null,

            getRoles: () => [],

            logout: () => {},

            login: (_dto: LoginDTO) => {

              loginCalled = true;

              if (loginFailed) {

                return throwError(
                  () => new HttpErrorResponse({
                    status: 401,
                    statusText: 'Unauthorized'
                  })
                );

              }

              return of(response);

            }

          }

        }

      ]

    }).compileComponents();

    // Intercepter uniquement la methode navigate
    // sans remplacer le Router Angular

    vi.spyOn(
      TestBed.inject(Router),
      'navigate'
    ).mockImplementation(commands => {

      destination = commands as string[];

      return Promise.resolve(true);

    });

  });

  afterEach(() => {

    vi.restoreAllMocks();

  });

  // ==========================================
  // Fonction utilitaire
  // ==========================================

  function remplirFormulaire(
    element: HTMLElement,
    emailValue: string,
    passwordValue: string
  ): void {

    const email =
      element.querySelector<HTMLInputElement>(
        '#email'
      )!;

    const password =
      element.querySelector<HTMLInputElement>(
        '#password'
      )!;

    email.value = emailValue;

    email.dispatchEvent(
      new Event('input', {
        bubbles: true
      })
    );

    password.value = passwordValue;

    password.dispatchEvent(
      new Event('input', {
        bubbles: true
      })
    );

    element.querySelector('form')!
      .dispatchEvent(
        new Event('submit', {
          bubbles: true,
          cancelable: true
        })
      );

  }

  // ==========================================
  // Test 1 : Creation du composant
  // ==========================================

  it('should create login component', () => {

    const fixture =
      TestBed.createComponent(LoginComponent);

    expect(
      fixture.componentInstance
    ).toBeTruthy();

  });

  // ==========================================
  // Test 2 : Affichage du titre
  // ==========================================

  it('should render login title', () => {

    const fixture =
      TestBed.createComponent(LoginComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    expect(
      element.querySelector('h2')?.textContent
    ).toContain('Bon retour !');

  });

  // ==========================================
  // Test 3 : Formulaire vide
  // ==========================================

  it('should reject an empty form', () => {

    const fixture =
      TestBed.createComponent(LoginComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    element.querySelector('form')!
      .dispatchEvent(
        new Event('submit', {
          bubbles: true,
          cancelable: true
        })
      );

    fixture.detectChanges();

    expect(loginCalled).toBe(false);

    expect(
      element.querySelectorAll('.field-error').length
    ).toBe(2);

  });

  // ==========================================
  // Test 4 : Connexion administrateur
  // ==========================================

  it('should redirect Admin after login', () => {

    const fixture =
      TestBed.createComponent(LoginComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    remplirFormulaire(
      element,
      'admin@urbanride.test',
      'TestPassword123!'
    );

    expect(loginCalled).toBe(true);

    expect(destination).toEqual(['/admin']);

  });

  // ==========================================
  // Test 5 : Identifiants incorrects
  // ==========================================

  it('should display an error after HTTP 401', () => {

    loginFailed = true;

    const fixture =
      TestBed.createComponent(LoginComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    remplirFormulaire(
      element,
      'admin@urbanride.test',
      'incorrect'
    );

    fixture.detectChanges();

    expect(destination).toBeNull();

    expect(
      element.querySelector('.error-alert')?.textContent
    ).toContain(
      'Adresse email ou mot de passe incorrect.'
    );

  });

});
