import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { forkJoin, finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AuthService } from '../../core/services/auth.service';
import { DashboardService } from '../../core/services/dashboard.service';
import { RoleUtilisateur } from '../../core/models/auth.model';
import { CourseDTO } from '../../core/models/course.model';

interface Carte { label: string; icon: string; value: number | null; }

@Component({ selector:'app-dashboard', standalone:true, imports:[DatePipe, DecimalPipe],
  templateUrl:'./dashboard.component.html', styleUrl:'./dashboard.component.scss' })
export class DashboardComponent implements OnInit {
  private readonly service = inject(DashboardService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly auth = inject(AuthService);
  protected readonly role = inject(ActivatedRoute).snapshot.data['espace'] as RoleUtilisateur;
  protected readonly cards = signal<Carte[]>([]);
  protected readonly courses = signal<CourseDTO[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal('');
  protected readonly totalCourses = signal<number | null>(null);
  protected readonly statuses: Record<string,string> = { EnAttente:'En attente', Acceptee:'Acceptée', EnCours:'En cours', Terminee:'Terminée', Annulee:'Annulée' };

  ngOnInit(): void { this.refresh(); }

  protected refresh(): void {
    if (this.loading() || this.role === 'Conducteur') return;
    this.error.set('');
    this.loading.set(true);
    if (this.role === 'Admin') {
      const cards = this.service.adminCards();
      forkJoin(cards.map(item => item.value$)).pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loading.set(false)))
        .subscribe(values => {
          this.cards.set(cards.map((item, i) => ({label:item.label, icon:item.icon, value:values[i]})));
          if (values.some(v => v === null)) this.error.set('Certains services sont indisponibles. Les valeurs non reçues sont indiquées par un tiret.');
        });
    } else {
      const id = this.auth.getUserId();
      if (!id) { this.loading.set(false); return; }
      this.service.coursesPassager(id).pipe(takeUntilDestroyed(this.destroyRef), finalize(() => this.loading.set(false)))
        .subscribe({next: result => { this.totalCourses.set(result.total); this.courses.set(result.data); },
          error: () => { this.totalCourses.set(null); this.courses.set([]); this.error.set('Impossible de récupérer vos courses. Veuillez réessayer.'); }});
    }
  }
}
