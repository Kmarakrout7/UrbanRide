
import {
  Component,
  DestroyRef,
  OnInit,
  inject,
  signal
} from '@angular/core';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import {
  BehaviorSubject,
  EMPTY,
  timer,
  switchMap,
  exhaustMap,
  catchError,
  finalize
} from 'rxjs';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import { AuthService } from '../../../core/services/auth.service';
import { CourseService } from '../../../core/services/course.service';
import { PricingService } from '../../../core/services/pricing.service';
import { PaiementService } from '../../../core/services/paiement.service';

import { ZoneDTO } from '../../../core/models/zone.model';

import {
  CourseDTO,
  CourseInputDTO
} from '../../../core/models/course.model';

import {
  EstimationDTO
} from '../../../core/models/tarif.model';

import {
  PaiementDTO
} from '../../../core/models/paiement.model';

@Component({
  selector: 'app-passenger-courses',
  standalone: true,
  imports: [
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './passenger-courses.component.html',
  styleUrl: './passenger-courses.component.scss'
})
export class PassengerCoursesComponent implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly courseService = inject(CourseService);
  private readonly pricing = inject(PricingService);
  private readonly paiementService = inject(PaiementService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  // ==========================================
  // 1. Configuration de la page
  // ==========================================

  protected readonly mode =
    this.route.snapshot.data['mode'] as
      'nouvelle-course' | 'historique' | 'paiements';

  protected readonly isNew =
    this.mode === 'nouvelle-course';

  protected readonly isPayment =
    this.mode === 'paiements';

  protected readonly titre = this.isNew
    ? 'Demander une course'
    : this.isPayment
      ? 'Mes paiements'
      : 'Historique et suivi des courses';

  // ==========================================
  // 2. Etat de l'interface
  // ==========================================

  protected readonly zones = signal<ZoneDTO[]>([]);
  protected readonly courses = signal<CourseDTO[]>([]);

  protected readonly estimation =
    signal<EstimationDTO | null>(null);

  protected readonly paiement =
    signal<PaiementDTO | null>(null);

  protected readonly paiementCourseId =
    signal<number | null>(null);

  protected readonly paiementMessage = signal('');
  protected readonly paiementLoading = signal(false);

  protected readonly loading = signal(false);
  protected readonly estimating = signal(false);
  protected readonly saving = signal(false);

  protected readonly errorMessage = signal('');

  protected readonly page = signal(1);
  protected readonly pageSize = 10;
  protected readonly total = signal(0);
  protected readonly totalPages = signal(0);

  private readonly pageRequests =
    new BehaviorSubject<number>(1);

  // ==========================================
  // 3. Formulaire de reservation
  // ==========================================

  protected readonly form =
    this.fb.nonNullable.group({

      zoneId: [
        0,
        [Validators.required, Validators.min(1)]
      ],

      adresseDepart: [
        '',
        [
          Validators.required,
          Validators.maxLength(200),
          Validators.pattern(/\S/)
        ]
      ],

      adresseArrivee: [
        '',
        [
          Validators.required,
          Validators.maxLength(200),
          Validators.pattern(/\S/)
        ]
      ],

      distanceKm: [
        1,
        [Validators.required, Validators.min(0.1)]
      ],

      dureeMinutes: [
        1,
        [Validators.required, Validators.min(1)]
      ]

    });

  // ==========================================
  // 4. Initialisation
  // ==========================================

  ngOnInit(): void {

    if (this.isNew) {

      this.chargerZones();

      // Toute modification annule l'ancienne estimation
      this.form.valueChanges.pipe(
        takeUntilDestroyed(this.destroyRef)
      ).subscribe(() => {

        this.estimation.set(null);
        this.errorMessage.set('');

      });

    } else {

      this.initialiserHistorique();

    }

  }

  // ==========================================
  // 5. Recuperer les zones
  // ==========================================

  protected chargerZones(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.pricing.getToutesZones().pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.loading.set(false))

    ).subscribe({

      next: zones => {

        this.zones.set(zones);

      },

      error: error => {

        this.errorMessage.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 6. Valider les donnees de reservation
  // ==========================================

  private formulaireValide(): boolean {

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      this.errorMessage.set(
        'Veuillez compléter correctement le formulaire.'
      );

      return false;

    }

    const values = this.form.getRawValue();

    if (
      !this.zones().some(
        zone => zone.zoneId === values.zoneId
      )
      || !Number.isFinite(values.distanceKm)
      || !Number.isFinite(values.dureeMinutes)
    ) {

      this.errorMessage.set(
        'Zone, distance ou durée invalide.'
      );

      return false;

    }

    return true;

  }

  // ==========================================
  // 7. Calculer le prix estime
  // ==========================================

  protected estimer(): void {

    if (this.estimating() || this.saving()) {
      return;
    }

    this.errorMessage.set('');
    this.estimation.set(null);

    if (!this.formulaireValide()) {
      return;
    }

    const values = this.form.getRawValue();

    const snapshot = JSON.stringify(values);

    this.estimating.set(true);

    this.pricing.estimerCourse({

      zoneId: values.zoneId,
      distanceKm: values.distanceKm,
      dureeMinutes: values.dureeMinutes

    }).pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.estimating.set(false))

    ).subscribe({

      next: result => {

        // Ignorer une estimation devenue obsolete
        if (
          snapshot ===
          JSON.stringify(this.form.getRawValue())
        ) {

          this.estimation.set(result);

        }

      },

      error: error => {

        this.errorMessage.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 8. Demander une course
  // ==========================================

  protected demanderCourse(): void {

    if (this.saving() || this.estimating()) {
      return;
    }

    this.errorMessage.set('');

    if (!this.formulaireValide()) {
      return;
    }

    if (!this.estimation()) {

      this.errorMessage.set(
        'Veuillez calculer le prix avant de demander la course.'
      );

      return;

    }

    const passagerId = this.auth.getUserId();

    if (!passagerId) {

      this.auth.logout();

      void this.router.navigate(['/login']);

      return;

    }

    const values = this.form.getRawValue();

    const dto: CourseInputDTO = {

      passagerId,

      zoneId: values.zoneId,

      adresseDepart: values.adresseDepart.trim(),

      adresseArrivee: values.adresseArrivee.trim(),

      distanceKm: values.distanceKm,

      dureeMinutes: values.dureeMinutes

    };

    this.saving.set(true);

    this.courseService.createCourse(dto).pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.saving.set(false))

    ).subscribe({

      next: () => {

        this.estimation.set(null);

        void this.router.navigate(
          ['/passager/historique']
        );

      },

      error: error => {

        this.errorMessage.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 9. Historique et actualisation automatique
  // ==========================================

  private initialiserHistorique(): void {

    const passagerId = this.auth.getUserId();

    if (!passagerId) {

      this.auth.logout();

      void this.router.navigate(['/login']);

      return;

    }

    this.loading.set(true);

    this.pageRequests.pipe(

      switchMap(page =>

        timer(0, 5000).pipe(

          exhaustMap(() =>

            this.courseService.getCoursesPassager(
              passagerId,
              page,
              this.pageSize
            ).pipe(

              catchError(error => {

                this.errorMessage.set(
                  this.messageErreur(error)
                );

                this.loading.set(false);

                return EMPTY;

              })

            )

          )

        )

      ),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe(result => {

      this.courses.set(result.data);

      this.total.set(result.total);

      this.totalPages.set(result.totalPages);

      this.errorMessage.set('');

      this.loading.set(false);

    });

  }

  protected actualiser(): void {

    this.loading.set(true);

    this.pageRequests.next(this.page());

  }

  // ==========================================
  // 10. Pagination
  // ==========================================

  protected changerPage(page: number): void {

    if (
      this.loading()
      || page < 1
      || page > this.totalPages()
    ) {
      return;
    }

    this.page.set(page);

    this.fermerPaiement();

    this.actualiser();

  }

  // ==========================================
  // 11. Consulter le paiement d'une course
  // ==========================================

  protected consulterPaiement(course: CourseDTO): void {

    const id = course.courseId;

    this.paiementCourseId.set(id);
    this.paiement.set(null);
    this.paiementMessage.set('');
    this.paiementLoading.set(true);

    this.paiementService.getPaiementParCourse(id).pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => {

        if (this.paiementCourseId() === id) {

          this.paiementLoading.set(false);

        }

      })

    ).subscribe({

      next: paiement => {

        if (this.paiementCourseId() === id) {

          this.paiement.set(paiement);

        }

      },

      error: error => {

        if (this.paiementCourseId() !== id) {
          return;
        }

        if (
          error instanceof HttpErrorResponse
          && error.status === 404
        ) {

          this.paiementMessage.set(
            'Aucun paiement enregistré pour cette course.'
          );

        } else {

          this.paiementMessage.set(
            this.messageErreur(error)
          );

        }

      }

    });

  }

  protected fermerPaiement(): void {

    this.paiementCourseId.set(null);
    this.paiement.set(null);
    this.paiementMessage.set('');
    this.paiementLoading.set(false);

  }

  // ==========================================
  // 12. Formatage
  // ==========================================

  protected montant(value: number): string {

    return Number.isFinite(value)

      ? value.toLocaleString('fr-FR', {
          minimumFractionDigits: 3,
          maximumFractionDigits: 3
        }) + ' DT'

      : '—';

  }

  protected date(value: string | null): string {

    if (!value) {
      return '—';
    }

    const date = new Date(value);

    return Number.isFinite(date.getTime())
      ? date.toLocaleString('fr-FR')
      : value;

  }

  protected statut(value: string): string {

    switch (value) {

      case 'EnAttente':
        return 'En attente';

      case 'Acceptee':
        return 'Acceptée';

      case 'EnCours':
        return 'En cours';

      case 'Terminee':
        return 'Terminée';

      case 'Annulee':
        return 'Annulée';

      default:
        return String(value);

    }

  }

  // ==========================================
  // 13. Gestion des erreurs
  // ==========================================

  private messageErreur(error: unknown): string {

    if (!(error instanceof HttpErrorResponse)) {
      return 'Une erreur inattendue est survenue.';
    }

    if (error.status === 0) {
      return 'Le Gateway est inaccessible.';
    }

    if (error.status === 401) {
      return 'Votre session a expiré.';
    }

    if (error.status === 403) {
      return 'Accès non autorisé.';
    }

    if ([400, 404, 409].includes(error.status)) {

      if (
        typeof error.error === 'string'
        && error.error.trim()
      ) {

        return error.error;

      }

      if (typeof error.error?.message === 'string') {

        return error.error.message;

      }

    }

    return `Opération impossible (HTTP ${error.status}).`;

  }

}
