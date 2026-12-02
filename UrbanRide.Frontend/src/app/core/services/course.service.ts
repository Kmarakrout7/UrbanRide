
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_ENDPOINTS } from '../config/api-endpoints';

import {
  CourseDTO,
  CourseInputDTO
} from '../models/course.model';

import {
  PagedResultDTO
} from '../models/pagination.model';

@Injectable({
  providedIn: 'root'
})
export class CourseService {

  private readonly http = inject(HttpClient);

  // ==========================================
  // Demander une course
  // ==========================================

  createCourse(
    dto: CourseInputDTO
  ): Observable<CourseDTO> {

    return this.http.post<CourseDTO>(
      API_ENDPOINTS.COURSES.BASE,
      dto
    );

  }

  // ==========================================
  // Consulter une course
  // ==========================================

  getCourse(id: number): Observable<CourseDTO> {

    return this.http.get<CourseDTO>(
      API_ENDPOINTS.COURSES.BY_ID(id)
    );

  }

  // ==========================================
  // Historique passager
  // ==========================================

  getCoursesPassager(
    passagerId: string,
    page = 1,
    pageSize = 10
  ): Observable<PagedResultDTO<CourseDTO>> {

    return this.http.get<PagedResultDTO<CourseDTO>>(
      API_ENDPOINTS.COURSES.PAR_PASSAGER(passagerId),
      {
        params: { page, pageSize }
      }
    );

  }

  // ==========================================
  // Historique conducteur
  // ==========================================

  getCoursesConducteur(
    conducteurId: number,
    page = 1,
    pageSize = 10
  ): Observable<PagedResultDTO<CourseDTO>> {

    return this.http.get<PagedResultDTO<CourseDTO>>(
      API_ENDPOINTS.COURSES.PAR_CONDUCTEUR(conducteurId),
      {
        params: { page, pageSize }
      }
    );

  }

  // ==========================================
  // Demarrer une course
  // ==========================================

  demarrerCourse(id: number): Observable<void> {

    return this.http.patch<void>(
      API_ENDPOINTS.COURSES.DEMARRER(id),
      null
    );

  }

  // ==========================================
  // Terminer une course
  // ==========================================

  terminerCourse(id: number): Observable<void> {

    return this.http.patch<void>(
      API_ENDPOINTS.COURSES.TERMINER(id),
      null
    );

  }

  // ==========================================
  // Annuler une course (Passager)
  // ==========================================

  annulerCourse(id: number): Observable<void> {

    return this.http.patch<void>(
      API_ENDPOINTS.COURSES.ANNULER(id),
      null
    );

  }

}
