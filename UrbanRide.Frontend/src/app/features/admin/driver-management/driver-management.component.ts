import {
  Component,
  DestroyRef,
  OnInit,
  inject,
  signal
} from '@angular/core';

import {
  FormControl,
  FormRecord,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { ActivatedRoute } from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import {
  Observable,
  finalize,
  map
} from 'rxjs';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  DriverAdminService
} from '../../../core/services/driver-admin.service';

import {
  ConducteurAccountService,
  CreateConducteurRequest
} from '../../../core/services/conducteur-account.service';

import {
  ConducteurDTO,
  ConducteurInputDTO
} from '../../../core/models/conducteur.model';

import {
  VehiculeDTO,
  VehiculeInputDTO
} from '../../../core/models/vehicule.model';

import {
  PagedResultDTO
} from '../../../core/models/pagination.model';

// ==========================================
// Types utilises par l'interface
// ==========================================

type ModuleGestion = 'conducteurs' | 'vehicules';

interface Champ {
  key: string;
  label: string;
  maxLength?: number;
  min?: number;
  max?: number;
  select?: boolean;
  type?: 'text' | 'email' | 'password';
  minLength?: number;
}

interface Ligne {
  id: number;
  values: Record<string, string>;
  disponible?: boolean;
}

@Component({
  selector: 'app-driver-management',

  standalone: true,

  imports: [
    ReactiveFormsModule
  ],

  templateUrl: './driver-management.component.html',

  styleUrl: './driver-management.component.scss'
})
export class DriverManagementComponent implements OnInit {

  private readonly service =
    inject(DriverAdminService);

  private readonly accountService =
    inject(ConducteurAccountService);

  private utilisateurIdEdition = '';

  private readonly route =
    inject(ActivatedRoute);

  private readonly destroyRef =
    inject(DestroyRef);

  // ==========================================
  // 1. Configuration du module
  // ==========================================

  protected readonly module =
    this.route.snapshot.data['module'] as ModuleGestion;

  protected readonly isConducteur =
    this.module === 'conducteurs';

  protected readonly titre =
    this.isConducteur
      ? 'Gestion des conducteurs'
      : 'Gestion des véhicules';

  protected readonly champs: Champ[] =
    this.isConducteur
      ? [
          {
            key: 'nom',
            label: 'Nom',
            maxLength: 50
          },
          {
            key: 'prenom',
            label: 'Prénom',
            maxLength: 50
          },
          {
            key: 'telephone',
            label: 'Téléphone',
            maxLength: 20
          },
          {
            key: 'numeroPermis',
            label: 'Numéro de permis',
            maxLength: 30
          }
        ]
      : [
          {
            key: 'marque',
            label: 'Marque',
            maxLength: 50
          },
          {
            key: 'modele',
            label: 'Modèle',
            maxLength: 50
          },
          {
            key: 'matricule',
            label: 'Matricule',
            maxLength: 30
          },
          {
            key: 'couleur',
            label: 'Couleur',
            maxLength: 30
          },
          {
            key: 'nombrePlaces',
            label: 'Nombre de places',
            min: 1,
            max: 8
          },
          {
            key: 'conducteurId',
            label: 'Conducteur',
            min: 1,
            max: 2147483647,
            select: true
          }
        ];

  // ==========================================
  // 2. Etat de l'interface
  // ==========================================

  protected readonly lignes = signal<Ligne[]>([]);

  protected readonly conducteurs =
    signal<ConducteurDTO[]>([]);

  protected readonly page = signal(1);

  protected readonly pageSize = 10;

  protected readonly total = signal(0);

  protected readonly totalPages = signal(0);

  protected readonly loading = signal(false);

  protected readonly saving = signal(false);

  protected readonly driversLoading = signal(false);

  protected readonly driversError = signal('');

  protected readonly formVisible = signal(false);

  protected readonly editId = signal<number | null>(null);

  protected readonly deleteId = signal<number | null>(null);

  protected readonly errorMessage = signal('');

  protected readonly successMessage = signal('');

  private readonly champsConnexion: Champ[] = [
    { key: 'email', label: 'Email', type: 'email', maxLength: 256 },
    { key: 'password', label: 'Mot de passe', type: 'password', minLength: 8 }
  ];

  protected get champsFormulaire(): Champ[] {
    return this.isConducteur && this.editId() === null
      ? [...this.champsConnexion, ...this.champs]
      : this.champs;
  }

  // ==========================================
  // 3. Formulaire dynamique
  // ==========================================

  protected readonly form =
    new FormRecord<FormControl<string>>({});

  constructor() {

    for (const champ of this.champs) {

      const validators = [

        Validators.required,

        Validators.pattern(/\S/)

      ];

      if (champ.maxLength !== undefined) {

        validators.push(
          Validators.maxLength(champ.maxLength)
        );

      }

      if (champ.min !== undefined) {

        validators.push(
          Validators.min(champ.min),
          Validators.pattern(/^\d+$/)
        );

      }

      if (champ.max !== undefined) {

        validators.push(
          Validators.max(champ.max)
        );

      }

      this.form.addControl(

        champ.key,

        new FormControl('', {

          nonNullable: true,

          validators

        })

      );

    }

    if (this.isConducteur) {
      this.form.addControl('email', new FormControl(
        { value: '', disabled: true },
        { nonNullable: true, validators: [Validators.required, Validators.email, Validators.maxLength(256)] }
      ));

      this.form.addControl('password', new FormControl(
        { value: '', disabled: true },
        { nonNullable: true, validators: [Validators.required, Validators.minLength(8), Validators.pattern(/\S/)] }
      ));
    }

  }

  private configurerChampsConnexion(creation: boolean): void {
    if (!this.isConducteur) return;

    for (const key of ['email', 'password']) {
      const control = this.form.controls[key];
      control.reset('');
      if (creation) {
        control.enable();
      } else {
        control.disable();
      }
    }
  }

  // ==========================================
  // 4. Initialisation
  // ==========================================

  ngOnInit(): void {

    this.charger();

    if (!this.isConducteur) {

      this.chargerConducteurs();

    }

  }

  // ==========================================
  // 5. Chargement de la liste
  // ==========================================

  protected charger(): void {

    if (this.loading() || this.saving()) {
      return;
    }

    this.loading.set(true);

    this.errorMessage.set('');

    const request: Observable<PagedResultDTO<Ligne>> =
      this.isConducteur

        ? this.service.getConducteurs(
            this.page(),
            this.pageSize
          ).pipe(

            map(result => ({

              ...result,

              data: result.data.map(
                conducteur =>
                  this.convertirConducteur(conducteur)
              )

            }))

          )

        : this.service.getVehicules(
            this.page(),
            this.pageSize
          ).pipe(

            map(result => ({

              ...result,

              data: result.data.map(
                vehicule =>
                  this.convertirVehicule(vehicule)
              )

            }))

          );

    request.pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.loading.set(false))

    ).subscribe({

      next: result => {

        this.lignes.set(result.data);

        this.total.set(result.total);

        this.totalPages.set(result.totalPages);

      },

      error: error => {

        this.lignes.set([]);

        this.errorMessage.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 6. Conversion des DTO pour l'affichage
  // ==========================================

  private convertirConducteur(
    conducteur: ConducteurDTO
  ): Ligne {

    return {

      id: conducteur.conducteurId,

      disponible: conducteur.disponible,

      values: {

        utilisateurId: conducteur.utilisateurId,

        nom: conducteur.nom,

        prenom: conducteur.prenom,

        telephone: conducteur.telephone,

        numeroPermis: conducteur.numeroPermis

      }

    };

  }

  private convertirVehicule(
    vehicule: VehiculeDTO
  ): Ligne {

    return {

      id: vehicule.vehiculeId,

      values: {

        marque: vehicule.marque,

        modele: vehicule.modele,

        matricule: vehicule.matricule,

        couleur: vehicule.couleur,

        nombrePlaces: String(vehicule.nombrePlaces),

        conducteurId: String(vehicule.conducteurId)

      }

    };

  }

  // ==========================================
  // 7. Liste des conducteurs
  // ==========================================

  protected chargerConducteurs(): void {

    if (this.driversLoading()) {
      return;
    }

    this.driversLoading.set(true);

    this.driversError.set('');

    this.service.getTousConducteurs()
      .pipe(

        takeUntilDestroyed(this.destroyRef),

        finalize(() => {

          this.driversLoading.set(false);

        })

      )
      .subscribe({

        next: result => {

          this.conducteurs.set(result);

        },

        error: error => {

          this.driversError.set(
            this.messageErreur(error)
          );

        }

      });

  }

  protected nomConducteur(id: string): string {

    const conducteur = this.conducteurs().find(
      item => item.conducteurId === Number(id)
    );

    return conducteur

      ? `${conducteur.prenom} ${conducteur.nom} (#${id})`

      : `Conducteur #${id}`;

  }

  // ==========================================
  // 8. Pagination
  // ==========================================

  protected changerPage(page: number): void {

    if (
      this.loading()
      || this.saving()
      || page < 1
      || page > this.totalPages()
    ) {
      return;
    }

    this.page.set(page);

    this.charger();

  }

  // ==========================================
  // 9. Ouvrir le formulaire d'ajout
  // ==========================================

  protected ajouter(): void {

    this.editId.set(null);
    this.utilisateurIdEdition = '';

    this.form.reset();
    this.configurerChampsConnexion(true);

    this.errorMessage.set('');

    this.successMessage.set('');

    this.formVisible.set(true);

  }

  // ==========================================
  // 10. Modifier un element
  // ==========================================

  protected modifier(ligne: Ligne): void {

    this.editId.set(ligne.id);
    this.utilisateurIdEdition = this.isConducteur
      ? (ligne.values['utilisateurId'] ?? '')
      : '';

    this.form.reset();
    this.configurerChampsConnexion(false);

    this.form.patchValue(ligne.values);

    this.errorMessage.set('');

    this.successMessage.set('');

    this.formVisible.set(true);

  }

  protected fermerFormulaire(): void {

    if (this.saving()) {
      return;
    }

    this.formVisible.set(false);

    this.form.reset();
    this.configurerChampsConnexion(false);
    this.utilisateurIdEdition = '';

    this.editId.set(null);

    this.errorMessage.set('');

  }

  // ==========================================
  // 11. Creation ou modification
  // ==========================================

  protected enregistrer(): void {

    if (this.saving()) {
      return;
    }

    this.errorMessage.set('');

    this.successMessage.set('');

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;

    }

    if (
      !this.isConducteur
      && (
        this.driversLoading()
        || this.driversError()
        || !this.conducteurs().length
      )
    ) {

      this.errorMessage.set(
        'Sélectionnez un conducteur existant.'
      );

      return;

    }

    const values = this.form.getRawValue();

    const valeur = (key: string): string =>
      String(values[key] ?? '').trim();

    const id = this.editId();

    let request: Observable<unknown>;

    if (this.isConducteur) {

      const profil = {
        nom: valeur('nom'),
        prenom: valeur('prenom'),
        telephone: valeur('telephone'),
        numeroPermis: valeur('numeroPermis')
      };

      if (id === null) {
        const dto: CreateConducteurRequest = {
          ...profil,
          email: valeur('email'),
          // Ne pas modifier le mot de passe saisi.
          password: String(values['password'] ?? '')
        };

        request = this.accountService.creerConducteur(dto);
      } else {
        if (!this.utilisateurIdEdition) {
          this.errorMessage.set('Identifiant du compte conducteur manquant.');
          return;
        }

        const dto: ConducteurInputDTO = {
          ...profil,
          utilisateurId: this.utilisateurIdEdition
        };

        request = this.service.updateConducteur(id, dto);
      }

    } else {

      const dto: VehiculeInputDTO = {

        marque: valeur('marque'),

        modele: valeur('modele'),

        matricule: valeur('matricule'),

        couleur: valeur('couleur'),

        nombrePlaces: Number(valeur('nombrePlaces')),

        conducteurId: Number(valeur('conducteurId'))

      };

      if (!this.conducteurs().some(
        item => item.conducteurId === dto.conducteurId
      )) {

        this.errorMessage.set(
          'Le conducteur sélectionné est invalide.'
        );

        return;

      }

      request = id === null

        ? this.service.createVehicule(dto)

        : this.service.updateVehicule(id, dto);

    }

    this.saving.set(true);

    request.pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.saving.set(false))

    ).subscribe({

      next: () => {

        this.saving.set(false);

        this.fermerFormulaire();

        this.successMessage.set(

          id === null

            ? 'Ajout effectué avec succès.'

            : 'Modification effectuée avec succès.'

        );

        this.charger();

      },

      error: error => {

        this.errorMessage.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 12. Suppression
  // ==========================================

  protected demanderSuppression(id: number): void {

    this.deleteId.set(id);

    this.errorMessage.set('');

    this.successMessage.set('');

  }

  protected annulerSuppression(): void {

    if (!this.saving()) {

      this.deleteId.set(null);

    }

  }

  protected confirmerSuppression(): void {

    const id = this.deleteId();

    if (id === null || this.saving()) {
      return;
    }

    this.saving.set(true);

    const request = this.isConducteur

      ? this.service.deleteConducteur(id)

      : this.service.deleteVehicule(id);

    request.pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.saving.set(false))

    ).subscribe({

      next: () => {

        this.saving.set(false);

        this.deleteId.set(null);

        if (
          this.lignes().length === 1
          && this.page() > 1
        ) {

          this.page.update(page => page - 1);

        }

        this.successMessage.set(
          'Suppression effectuée avec succès.'
        );

        this.charger();

      },

      error: error => {

        this.deleteId.set(null);

        this.errorMessage.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 13. Gestion des erreurs Backend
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

      return 'Vous ne disposez pas des permissions nécessaires.';

    }

    if (
      [400, 404, 409].includes(error.status)
      && typeof error.error === 'string'
      && error.error.trim()
    ) {

      return error.error;

    }

    if (
      [400, 404, 409, 500, 502, 503, 504].includes(error.status)
      && typeof error.error?.message === 'string'
    ) {
      const errors = error.error.errors;
      const details = Array.isArray(errors)
        ? errors.filter((item: unknown) => typeof item === 'string').join(' ')
        : '';

      return details
        ? `${error.error.message} ${details}`
        : error.error.message;
    }

    if (error.status === 400) {

      return 'Veuillez vérifier les données saisies.';

    }

    if (error.status === 404) {

      return 'La ressource demandée est introuvable.';

    }

    if (error.status === 409) {

      return 'Cette opération est incompatible avec les données existantes.';

    }

    return `Une erreur serveur est survenue (HTTP ${error.status}).`;

  }

}
