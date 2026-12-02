
import {
  Component,
  OnInit,
  DestroyRef,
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
  PricingService
} from '../../../core/services/pricing.service';

import {
  PaiementService
} from '../../../core/services/paiement.service';

import {
  ZoneDTO,
  ZoneInputDTO
} from '../../../core/models/zone.model';

import {
  TarifInputDTO
} from '../../../core/models/tarif.model';

import {
  PagedResultDTO
} from '../../../core/models/pagination.model';

type ModuleGestion = 'zones' | 'tarifs' | 'paiements';

type Valeur = string | number;

interface Champ {
  key: string;
  label: string;
  optional?: boolean;
  maxLength?: number;
  numeric?: boolean;
  select?: boolean;
  money?: boolean;
  date?: boolean;
}

interface Ligne {
  id: number;
  values: Record<string, Valeur>;
}

@Component({
  selector: 'app-pricing-management',
  standalone: true,
  imports: [
    ReactiveFormsModule
  ],
  templateUrl: './pricing-management.component.html',
  styleUrl: './pricing-management.component.scss'
})
export class PricingManagementComponent implements OnInit {

  private readonly pricing = inject(PricingService);

  private readonly paiement = inject(PaiementService);

  private readonly route = inject(ActivatedRoute);

  private readonly destroyRef = inject(DestroyRef);

  // ==========================================
  // 1. Configuration
  // ==========================================

  protected readonly module =
    this.route.snapshot.data['module'] as ModuleGestion;

  protected readonly isZone = this.module === 'zones';

  protected readonly isTarif = this.module === 'tarifs';

  protected readonly isPaiement = this.module === 'paiements';

  protected readonly titre =
    this.isZone
      ? 'Gestion des zones'
      : this.isTarif
        ? 'Gestion des tarifs'
        : 'Consultation des paiements';

  protected readonly champs: Champ[] =
    this.isZone
      ? [
          {
            key: 'nom',
            label: 'Nom de la zone',
            maxLength: 100
          },
          {
            key: 'ville',
            label: 'Ville',
            maxLength: 100
          },
          {
            key: 'description',
            label: 'Description',
            optional: true,
            maxLength: 250
          }
        ]

      : this.isTarif
        ? [
            {
              key: 'zoneId',
              label: 'Zone',
              select: true
            },
            {
              key: 'prixBase',
              label: 'Prix de base',
              numeric: true,
              money: true
            },
            {
              key: 'prixParKm',
              label: 'Prix par km',
              numeric: true,
              money: true
            },
            {
              key: 'prixParMinute',
              label: 'Prix par minute',
              numeric: true,
              money: true
            }
          ]

        : [
            {
              key: 'courseId',
              label: 'Course'
            },
            {
              key: 'montant',
              label: 'Montant',
              money: true
            },
            {
              key: 'datePaiement',
              label: 'Date de paiement',
              date: true
            },
            {
              key: 'modePaiement',
              label: 'Mode'
            },
            {
              key: 'statut',
              label: 'Statut'
            }
          ];

  // ==========================================
  // 2. Etat de l'interface
  // ==========================================

  protected readonly lignes = signal<Ligne[]>([]);

  protected readonly zones = signal<ZoneDTO[]>([]);

  protected readonly page = signal(1);

  protected readonly pageSize = 10;

  protected readonly total = signal(0);

  protected readonly totalPages = signal(0);

  protected readonly loading = signal(false);

  protected readonly saving = signal(false);

  protected readonly zonesLoading = signal(false);

  protected readonly zonesError = signal('');

  protected readonly formVisible = signal(false);

  protected readonly editId = signal<number | null>(null);

  protected readonly deleteId = signal<number | null>(null);

  protected readonly errorMessage = signal('');

  protected readonly successMessage = signal('');

  // ==========================================
  // 3. Formulaire dynamique
  // ==========================================

  protected readonly form =
    new FormRecord<FormControl<Valeur>>({});

  constructor() {

    if (this.isPaiement) {
      return;
    }

    for (const champ of this.champs) {

      const validators = [];

      if (!champ.optional) {

        validators.push(
          Validators.required,
          Validators.pattern(/\S/)
        );

      }

      if (champ.maxLength !== undefined) {

        validators.push(
          Validators.maxLength(champ.maxLength)
        );

      }

      if (champ.numeric) {

        validators.push(
          Validators.min(0),
          Validators.max(100000)
        );

      }

      if (champ.select) {

        validators.push(
          Validators.min(1),
          Validators.pattern(/^\d+$/)
        );

      }

      this.form.addControl(

        champ.key,

        new FormControl<Valeur>('', {

          nonNullable: true,

          validators

        })

      );

    }

  }

  // ==========================================
  // 4. Initialisation
  // ==========================================

  ngOnInit(): void {

    this.charger();

    if (this.isTarif) {

      this.chargerZones();

    }

  }

  // ==========================================
  // 5. Charger les donnees
  // ==========================================

  protected charger(): void {

    if (this.loading() || this.saving()) {
      return;
    }

    this.loading.set(true);

    this.errorMessage.set('');

    let request: Observable<PagedResultDTO<Ligne>>;

    if (this.isZone) {

      request = this.pricing.getZones(
        this.page(),
        this.pageSize
      ).pipe(

        map(result => ({

          ...result,

          data: result.data.map(zone => ({

            id: zone.zoneId,

            values: {

              nom: zone.nom,

              ville: zone.ville,

              description: zone.description ?? ''

            }

          }))

        }))

      );

    } else if (this.isTarif) {

      request = this.pricing.getTarifs(
        this.page(),
        this.pageSize
      ).pipe(

        map(result => ({

          ...result,

          data: result.data.map(tarif => ({

            id: tarif.tarifId,

            values: {

              zoneId: tarif.zoneId,

              prixBase: tarif.prixBase,

              prixParKm: tarif.prixParKm,

              prixParMinute: tarif.prixParMinute

            }

          }))

        }))

      );

    } else {

      request = this.paiement.getPaiements(
        this.page(),
        this.pageSize
      ).pipe(

        map(result => ({

          ...result,

          data: result.data.map(paiement => ({

            id: paiement.paiementId,

            values: {

              courseId: paiement.courseId,

              montant: paiement.montant,

              datePaiement: paiement.datePaiement,

              statut: paiement.statut,

              modePaiement: paiement.modePaiement

            }

          }))

        }))

      );

    }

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

        this.total.set(0);

        this.totalPages.set(0);

        this.errorMessage.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 6. Charger les zones
  // ==========================================

  protected chargerZones(): void {

    if (this.zonesLoading()) {
      return;
    }

    this.zonesLoading.set(true);

    this.zonesError.set('');

    this.pricing.getToutesZones().pipe(

      takeUntilDestroyed(this.destroyRef),

      finalize(() => this.zonesLoading.set(false))

    ).subscribe({

      next: result => {

        this.zones.set(result);

      },

      error: error => {

        this.zonesError.set(
          this.messageErreur(error)
        );

      }

    });

  }

  // ==========================================
  // 7. Formatage des valeurs
  // ==========================================

  protected afficher(
    ligne: Ligne,
    champ: Champ
  ): string {

    const value = ligne.values[champ.key];

    if (champ.key === 'zoneId') {

      const zone = this.zones().find(
        z => z.zoneId === Number(value)
      );

      return zone

        ? `${zone.nom} — ${zone.ville}`

        : `Zone #${value}`;

    }

    if (value === undefined || value === null || value === '') {

      return '—';

    }

    if (champ.money) {

      const montant = Number(value);

      return Number.isFinite(montant)

        ? montant.toLocaleString('fr-FR', {
            minimumFractionDigits: 3,
            maximumFractionDigits: 3
          }) + ' DT'

        : '—';

    }

    if (champ.date) {

      const date = new Date(String(value));

      return Number.isFinite(date.getTime())

        ? date.toLocaleString('fr-FR')

        : String(value);

    }

    if (champ.key === 'courseId') {

      return `#${value}`;

    }

    return String(value);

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
  // 9. Ajouter et modifier
  // ==========================================

  protected ajouter(): void {

    if (this.isPaiement) {
      return;
    }

    this.editId.set(null);

    this.form.reset();

    this.errorMessage.set('');

    this.successMessage.set('');

    this.formVisible.set(true);

  }

  protected modifier(ligne: Ligne): void {

    if (this.isPaiement) {
      return;
    }

    this.editId.set(ligne.id);

    this.form.reset();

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

    this.editId.set(null);

    this.form.reset();

    this.errorMessage.set('');

  }

  // ==========================================
  // 10. Enregistrement
  // ==========================================

  protected enregistrer(): void {

    if (this.saving() || this.isPaiement) {
      return;
    }

    this.errorMessage.set('');

    this.successMessage.set('');

    if (this.form.invalid) {

      this.form.markAllAsTouched();

      return;

    }

    const values = this.form.getRawValue();

    const texte = (key: string): string =>
      String(values[key] ?? '').trim();

    const id = this.editId();

    let request: Observable<unknown>;

    if (this.isZone) {

      const dto: ZoneInputDTO = {

        nom: texte('nom'),

        ville: texte('ville'),

        description: texte('description')

      };

      request = id === null

        ? this.pricing.createZone(dto)

        : this.pricing.updateZone(id, dto);

    } else {

      const dto: TarifInputDTO = {

        zoneId: Number(values['zoneId']),

        prixBase: Number(values['prixBase']),

        prixParKm: Number(values['prixParKm']),

        prixParMinute: Number(values['prixParMinute'])

      };

      if (
        this.zonesLoading()
        || this.zonesError()
        || !this.zones().some(
          z => z.zoneId === dto.zoneId
        )
      ) {

        this.errorMessage.set(
          'Veuillez sélectionner une zone existante.'
        );

        return;

      }

      const prix = [
        dto.prixBase,
        dto.prixParKm,
        dto.prixParMinute
      ];

      if (prix.some(
        p => !Number.isFinite(p) || p < 0 || p > 100000
      )) {

        this.errorMessage.set(
          'Les prix renseignés sont invalides.'
        );

        return;

      }

      request = id === null

        ? this.pricing.createTarif(dto)

        : this.pricing.updateTarif(id, dto);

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
  // 11. Suppression
  // ==========================================

  protected demanderSuppression(id: number): void {

    if (this.isPaiement) {
      return;
    }

    this.deleteId.set(id);

    this.errorMessage.set('');

    this.successMessage.set('');

  }

  protected annulerSuppression(): void {

    if (!this.saving()) {

      this.deleteId.set(null);

      this.errorMessage.set('');

    }

  }

  protected confirmerSuppression(): void {

    const id = this.deleteId();

    if (
      id === null
      || this.saving()
      || this.isPaiement
    ) {
      return;
    }

    this.saving.set(true);

    const request = this.isZone

      ? this.pricing.deleteZone(id)

      : this.pricing.deleteTarif(id);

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

          this.page.update(p => p - 1);

        }

        this.successMessage.set(
          'Suppression effectuée avec succès.'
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
  // 12. Gestion des erreurs
  // ==========================================

  private messageErreur(error: unknown): string {

    if (!(error instanceof HttpErrorResponse)) {

      return 'Une erreur inattendue est survenue.';

    }

    if (error.status === 0) {

      return 'Gateway inaccessible. Vérifiez le Backend.';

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

      if (error.status === 409) {

        return 'Cette opération est incompatible avec les données existantes.';

      }

      if (error.status === 404) {

        return 'Ressource introuvable.';

      }

      return 'Veuillez vérifier les informations saisies.';

    }

    return `Erreur serveur (HTTP ${error.status}).`;

  }

}
