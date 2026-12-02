
import { TestBed } from '@angular/core/testing';

import { provideRouter } from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import { of, throwError } from 'rxjs';

import { RegisterComponent } from './register.component';

import {
  AuthService
} from '../../../core/services/auth.service';

import {
  RegisterDTO
} from '../../../core/models/auth.model';

describe('RegisterComponent', () => {

  let dtoEnvoye: RegisterDTO | null;

  let emailExistant: boolean;

  beforeEach(async () => {

    dtoEnvoye = null;

    emailExistant = false;

    await TestBed.configureTestingModule({

      imports: [RegisterComponent],

      providers: [

        provideRouter([]),

        {
          provide: AuthService,

          useValue: {

            register: (dto: RegisterDTO) => {

              dtoEnvoye = dto;

              if (emailExistant) {

                return throwError(
                  () => new HttpErrorResponse({
                    status: 409,
                    statusText: 'Conflict'
                  })
                );

              }

              return of({

                message: 'Compte cree avec succes.',

                userId: 'test-user-id',

                email: dto.email,

                role: 'Passager'

              });

            }

          }

        }

      ]

    }).compileComponents();

  });

  function remplirFormulaire(
    element: HTMLElement,
    confirmation = 'TestUrban@2026'
  ): void {

    const valeurs: Record<string, string> = {

      prenom: 'Ahmed',

      nom: 'Test',

      email: 'test@urbanride.test',

      password: 'TestUrban@2026',

      confirmPassword: confirmation

    };

    for (const [id, valeur] of Object.entries(valeurs)) {

      const input =
        element.querySelector<HTMLInputElement>(
          `#${id}`
        )!;

      input.value = valeur;

      input.dispatchEvent(
        new Event('input', { bubbles: true })
      );

    }

    element.querySelector('form')!
      .dispatchEvent(
        new Event('submit', {
          bubbles: true,
          cancelable: true
        })
      );

  }

  it('should create the register component', () => {

    const fixture =
      TestBed.createComponent(RegisterComponent);

    expect(fixture.componentInstance).toBeTruthy();

  });

  it('should register a valid passenger', () => {

    const fixture =
      TestBed.createComponent(RegisterComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    remplirFormulaire(element);

    fixture.detectChanges();

    expect(dtoEnvoye).toEqual({

      prenom: 'Ahmed',

      nom: 'Test',

      email: 'test@urbanride.test',

      password: 'TestUrban@2026'

    });

    expect(
      element.querySelector('.success-screen')
    ).toBeTruthy();

  });

  it('should reject different passwords', () => {

    const fixture =
      TestBed.createComponent(RegisterComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    remplirFormulaire(element, 'Different@2026');

    fixture.detectChanges();

    expect(dtoEnvoye).toBeNull();

    expect(element.textContent).toContain(
      'Les mots de passe ne correspondent pas.'
    );

  });

  it('should display duplicate email error', () => {

    emailExistant = true;

    const fixture =
      TestBed.createComponent(RegisterComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    remplirFormulaire(element);

    fixture.detectChanges();

    expect(
      element.querySelector('.error-alert')?.textContent
    ).toContain(
      'Cette adresse email est déjà utilisée.'
    );

  });

});
