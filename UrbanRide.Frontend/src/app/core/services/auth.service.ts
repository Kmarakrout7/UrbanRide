
import {
  Injectable,
  inject,
  signal
} from '@angular/core';

import {
  HttpClient
} from '@angular/common/http';

import {
  Observable,
  tap,
  throwError
} from 'rxjs';

import { API_ENDPOINTS } from '../config/api-endpoints';

import {
  LoginDTO,
  RegisterDTO,
  AuthResponseDTO,
  RegisterResponseDTO,
  UtilisateurDTO,
  RoleUtilisateur
} from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private readonly http = inject(HttpClient);

  private readonly STORAGE_KEY = 'urbanride_session';

  private readonly sessionSignal =
    signal<AuthResponseDTO | null>(
      this.restaurerSession()
    );

  readonly session = this.sessionSignal.asReadonly();

  // ==========================================
  // 1. Connexion
  // ==========================================

  login(dto: LoginDTO): Observable<AuthResponseDTO> {

    return this.http.post<AuthResponseDTO>(
      API_ENDPOINTS.AUTH.LOGIN,
      dto
    ).pipe(

      tap(response => {
        this.enregistrerSession(response);
      })

    );

  }

  // ==========================================
  // 2. Inscription
  // ==========================================

  register(dto: RegisterDTO):
    Observable<RegisterResponseDTO> {

    return this.http.post<RegisterResponseDTO>(
      API_ENDPOINTS.AUTH.REGISTER,
      dto
    );

  }

  
// ==========================================
// 3. Recuperer le profil connecte
// ==========================================

getProfil(): Observable<UtilisateurDTO> {

  if (!this.isAuthenticated()) {

    return throwError(
      () => new Error(
        'Session non authentifiee.'
      )
    );

  }

  return this.http.get<UtilisateurDTO>(
    API_ENDPOINTS.AUTH.ME
  );

}


  // ==========================================
  // 4. Enregistrer la session
  // ==========================================

  private enregistrerSession(
    response: AuthResponseDTO
  ): void {

    sessionStorage.setItem(
      this.STORAGE_KEY,
      JSON.stringify(response)
    );

    this.sessionSignal.set(response);

  }

  // ==========================================
  // 5. Restaurer la session
  // ==========================================

  private restaurerSession():
    AuthResponseDTO | null {

    try {

      const value = sessionStorage.getItem(
        this.STORAGE_KEY
      );

      if (!value) {
        return null;
      }

      const session =
        JSON.parse(value) as AuthResponseDTO;

      if (
        !session ||
        typeof session.token !== 'string' ||
        !session.token ||
        !Array.isArray(session.roles) ||
        !this.expirationValide(session.expiration)
      ) {

        sessionStorage.removeItem(this.STORAGE_KEY);

        return null;

      }

      return session;

    } catch {

      sessionStorage.removeItem(this.STORAGE_KEY);

      return null;

    }

  }

  // ==========================================
  // 6. Verifier la date d'expiration
  // ==========================================

  private expirationValide(
    expiration: string
  ): boolean {

    const date = Date.parse(expiration);

    return Number.isFinite(date)
      && date > Date.now();

  }

  // ==========================================
  // 7. Recuperer la session actuelle
  // ==========================================

  getSession(): AuthResponseDTO | null {

    const session = this.sessionSignal();

    if (!session) {
      return null;
    }

    if (!this.expirationValide(session.expiration)) {

      this.logout();

      return null;

    }

    return session;

  }

  // ==========================================
  // 8. Recuperer le token JWT
  // ==========================================

  getToken(): string | null {

    return this.getSession()?.token ?? null;

  }

  // ==========================================
  // 9. Verifier l'authentification
  // ==========================================

  isAuthenticated(): boolean {

    return this.getToken() !== null;

  }

  // ==========================================
  // 10. Recuperer l'identifiant utilisateur
  // ==========================================

  getUserId(): string | null {

    return this.getSession()?.userId ?? null;

  }

  // ==========================================
  // 11. Recuperer les roles
  // ==========================================

  getRoles(): RoleUtilisateur[] {

    return this.getSession()?.roles ?? [];

  }

  // ==========================================
  // 12. Verifier un role
  // ==========================================

  hasRole(role: RoleUtilisateur): boolean {

    return this.getRoles().includes(role);

  }

  // ==========================================
  // 13. Deconnexion
  // ==========================================

  logout(): void {

    sessionStorage.removeItem(this.STORAGE_KEY);

    this.sessionSignal.set(null);

  }

}
