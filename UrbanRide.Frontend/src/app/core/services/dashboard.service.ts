import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, map, of } from 'rxjs';
import { API_ENDPOINTS } from '../config/api-endpoints';
import { PagedResultDTO } from '../models/pagination.model';
import { CourseDTO } from '../models/course.model';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);

  adminCards(): { label: string; icon: string; value$: Observable<number | null> }[] {
    return [
      { label: 'Conducteurs', icon: '01', url: API_ENDPOINTS.CONDUCTEURS.BASE },
      { label: 'Disponibles', icon: '02', url: API_ENDPOINTS.CONDUCTEURS.DISPONIBLES },
      { label: 'Véhicules', icon: '03', url: API_ENDPOINTS.VEHICULES.BASE },
      { label: 'Zones', icon: '04', url: API_ENDPOINTS.ZONES.BASE },
      { label: 'Tarifs', icon: '05', url: API_ENDPOINTS.TARIFS.BASE },
      { label: 'Paiements', icon: '06', url: API_ENDPOINTS.PAIEMENTS.BASE }
    ].map(item => ({ label: item.label, icon: item.icon,
      value$: this.http.get<PagedResultDTO<unknown>>(item.url, { params: {page:1, pageSize:1} })
        .pipe(map(result => result.total), catchError(() => of(null))) }));
  }

  coursesPassager(id: string): Observable<PagedResultDTO<CourseDTO>> {
    return this.http.get<PagedResultDTO<CourseDTO>>(API_ENDPOINTS.COURSES.PAR_PASSAGER(id),
      { params: {page:1, pageSize:5} });
  }
}
