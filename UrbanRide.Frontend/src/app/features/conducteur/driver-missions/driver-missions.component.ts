
import {
  Component,
  DestroyRef,
  OnInit,
  inject,
  signal
} from '@angular/core';

import { ActivatedRoute } from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import {
  BehaviorSubject,
  EMPTY,
  Observable,
  of,
  timer,
  switchMap,
  exhaustMap,
  catchError,
  finalize,
  map
} from 'rxjs';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  ConducteurService
} from '../../../core/services/conducteur.service';

import {
  CourseService
} from '../../../core/services/course.service';

import {
  ConducteurDTO
} from '../../../core/models/conducteur.model';

import {
  CourseDTO
} from '../../../core/models/course.model';

import {
  PagedResultDTO
} from '../../../core/models/pagination.model';

interface ResultatChargement {
  profil: ConducteurDTO;
  historique: PagedResultDTO<CourseDTO> | null;
}

type ActionCourse = 'demarrer' | 'terminer';

@Component({
  selector: 'app-driver-missions',
  standalone: true,
  imports: [],
  templateUrl: './driver-missions.component.html',
  styleUrl: './driver-missions.component.scss'
})
export class DriverMissionsComponent implements OnInit {

  private readonly conducteurService =
    inject(ConducteurService);

  private readonly courseService =
    inject(CourseService);

  private readonly route =
    inject(ActivatedRoute);

  private readonly destroyRef =
    inject(DestroyRef);

  // ==========================================
  // 1. Configuration
  // ==========================================

  protected readonly isDisponibilite =
    this.route.snapshot.data['mode'] === 'disponibilite';

  protected readonly titre =
    this.isDisponibilite
      ? 'Ma disponibilité'
      : 'Mes missions et historique';

  // ==========================================
  // 2. Etat de la page
  // ==========================================

  protected readonly profil =
    signal<ConducteurDTO | null>(null);

  protected readonly courses =
    signal<CourseDTO[]>([]);

  protected readonly loading = signal(true);

  protected readonly saving = signal(false);

  protected readonly errorMessage = signal('');

  protected readonly actionError = signal('');

  protected readonly successMessage = signal('');

  protected readonly page = signal(1);

  protected readonly pageSize = 10;

  protected readonly total = signal(0);

  protected readonly totalPages = signal(0);

  protected readonly confirmation =
    signal<{
      courseId: number;
      action: ActionCourse;
    } | null>(null);

  private readonly pageRequests =
    new BehaviorSubject<number>(1);

  // ==========================================
  // 3. Chargement et actualisation automatique
  // ==========================================

  ngOnInit(): void {

    this.pageRequests.pipe(

      switchMap(page =>

        timer(0, 5000).pipe(

          exhaustMap(() => {

            if (this.saving()) {
              return EMPTY;
            }

            return this.chargerDonnees(page).pipe(

              catchError(error => {

                this.errorMessage.set(
                  this.messageErreur(error)
                );

                this.loading.set(false);

                return EMPTY;

              })

            );

          })

        )

      ),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe(result => {

      this.profil.set(result.profil);

      if (result.historique) {

        this.courses.set(result.historique.data);

        this.total.set(result.historique.total);

        this.totalPages.set(
          result.historique.totalPages
        );

      }

      this.errorMessage.set('');

      this.loading.set(false);

    });

  }

  private chargerDonnees(
    page: number
  ): Observable<ResultatChargement> {

    return this.conducteurService
      .getMonProfil().pipe(

        switchMap(profil => {

          if (this.isDisponibilite) {

            return of({
              profil,
              historique: null
            });

          }

          return this.courseService
            .getCoursesConducteur(
              profil.conducteurId,
              page,
              this.pageSize
            ).pipe(

              map(historique => ({
                profil,
                historique
              }))

            );

        })

      );

  }

  protected actualiser(): void {

    if (this.saving()) {
      return;
    }

    this.loading.set(true);

    this.errorMessage.set('');

    this.pageRequests.next(this.page());

  }

  // ==========================================
  // 4. Pagination
  // ==========================================

  protected changerPage(page: number): void {

    if (
      this.loading()
      || this.saving()
      || this.confirmation()
      || page < 1
      || page > this.totalPages()
    ) {
      return;
    }

    this.page.set(page);

    this.actualiser();

  }

  // ==========================================
  // 5. Gestion de la disponibilite
  // ==========================================

  protected changerDisponibilite(
    disponible: boolean
  ): void {

    const profil = this.profil();

    if (
      !profil
      || this.saving()
      || this.loading()
      || this.errorMessage()
      || profil.disponible === disponible
    ) {
      return;
    }

    this.executer(

      this.conducteurService.updateDisponibilite(
        profil.conducteurId,
        disponible
      ),

      disponible
        ? 'Vous êtes maintenant disponible.'
        : 'Vous êtes maintenant indisponible.'

    );

  }

  // ==========================================
  // 6. Demande de confirmation
  // ==========================================

  protected demanderAction(
    course: CourseDTO,
    action: ActionCourse
  ): void {

    if (
      this.saving()
      || this.loading()
      || this.errorMessage()
      || course.conducteurId !==
        this.profil()?.conducteurId
    ) {
      return;
    }

    if (
      action === 'demarrer'
      && course.statut !== 'Acceptee'
    ) {
      return;
    }

    if (
      action === 'terminer'
      && course.statut !== 'EnCours'
    ) {
      return;
    }

    this.actionError.set('');

    this.confirmation.set({
      courseId: course.courseId,
      action
    });

  }

  protected annulerAction(): void {

    if (this.saving()) {
      return;
    }

    this.confirmation.set(null);

    this.actionError.set('');

  }

  // ==========================================
  // 7. Demarrer ou terminer
  // ==========================================

  protected confirmerAction(): void {

    const confirmation = this.confirmation();

    if (
      !confirmation
      || this.saving()
      || this.loading()
      || this.errorMessage()
    ) {
      return;
    }

    const course = this.courses().find(
      c => c.courseId === confirmation.courseId
    );

    const statutAttendu =
      confirmation.action === 'demarrer'
        ? 'Acceptee'
        : 'EnCours';

    if (
      !course
      || course.conducteurId !==
        this.profil()?.conducteurId
      || course.statut !== statutAttendu
    ) {

      this.actionError.set(
        'Le statut de la course a changé. Actualisez la liste.'
      );

      return;

    }

    const request = confirmation.action === 'demarrer'

      ? this.courseService.demarrerCourse(
          confirmation.courseId
        )

      : this.courseService.terminerCourse(
          confirmation.courseId
        );

    this.executer(

      request,

      confirmation.action === 'demarrer'

        ? 'Course démarrée avec succès.'

        : 'Course terminée. Le paiement sera généré automatiquement.'

    );

  }

  // ==========================================
  // 8. Execution des operations
  // ==========================================

  private executer(
    request: Observable<void>,
    message: string
  ): void {

    this.saving.set(true);

    this.actionError.set('');

    this.successMessage.set('');

    request.pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.saving.set(false))

    ).subscribe({

      next: () => {

        this.saving.set(false);

        this.confirmation.set(null);

        this.successMessage.set(message);

        this.actualiser();

      },

      error: error => {

        this.actionError.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 9. Formatage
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
  // 10. Gestion des erreurs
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
      return 'Vous ne pouvez pas accéder à cette ressource.';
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

    if (error.status === 503) {
      return 'Un microservice est actuellement indisponible.';
    }

    return `Opération impossible (HTTP ${error.status}).`;

  }

}
