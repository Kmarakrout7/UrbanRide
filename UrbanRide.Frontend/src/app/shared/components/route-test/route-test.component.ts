
import {
  Component,
  inject
} from '@angular/core';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import {
  AuthService
} from '../../../core/services/auth.service';

@Component({
  selector: 'app-route-test',

  standalone: true,

  imports: [RouterLink],

  template: `
    <main class="page">

      <div class="card">

        <div class="brand">
          <img
            src="images/urbanride-logo.svg"
            alt="UrbanRide">

          <h1>Urban<span>Ride</span></h1>
        </div>

        <div
          class="status"
          [class.denied]="accessDenied">

          @if (accessDenied) {
            Accès interdit
          } @else {
            Accès autorisé
          }

        </div>

        <h2>{{ title }}</h2>

        <p class="description">
          {{ description }}
        </p>

        @if (authService.session(); as user) {

          <div class="profile">

            <h3>
              {{ user.prenom }} {{ user.nom }}
            </h3>

            <p>{{ user.email }}</p>

            <div class="roles">

              @for (role of user.roles; track role) {

                <span class="role">
                  {{ role }}
                </span>

              }

            </div>

          </div>

        }

        <div class="navigation">

          <h3>Tester les espaces</h3>

          <a routerLink="/admin">
            Espace Admin
          </a>

          <a routerLink="/passager">
            Espace Passager
          </a>

          <a routerLink="/conducteur">
            Espace Conducteur
          </a>

        </div>

        <button
          type="button"
          class="logout"
          (click)="logout()">

          Se déconnecter

        </button>

        <p class="footer">
          UrbanRide © 2026
        </p>

      </div>

    </main>
  `,

  styles: [`
    .page {
      min-height: 100vh;
      display: flex;
      justify-content: center;
      align-items: center;
      padding: 24px;
      background: radial-gradient(
        circle at top left,
        #d1fae5,
        transparent 45%
      ), var(--background);
    }

    .card {
      width: 100%;
      max-width: 580px;
      background: var(--surface);
      padding: 36px;
      border: 1px solid var(--border-color);
      border-radius: 24px;
      box-shadow: var(--shadow-lg);
      text-align: center;
    }

    .brand {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 12px;
      margin-bottom: 28px;
    }

    .brand img {
      width: 52px;
      height: 52px;
    }

    .brand h1 {
      font-size: 32px;
      font-weight: 800;
    }

    .brand h1 span {
      color: var(--primary);
    }

    .status {
      display: inline-block;
      padding: 7px 18px;
      border-radius: 30px;
      background: var(--primary-light);
      color: var(--primary-dark);
      font-size: 13px;
      font-weight: 600;
    }

    .status.denied {
      color: #b91c1c;
      background: #fee2e2;
    }

    h2 {
      margin-top: 20px;
      font-size: 26px;
    }

    .description {
      margin-top: 10px;
      color: var(--text-secondary);
    }

    .profile {
      margin-top: 24px;
      padding: 20px;
      border: 1px solid var(--border-color);
      background: var(--background);
      border-radius: var(--radius-md);
    }

    .profile p {
      color: var(--text-secondary);
      overflow-wrap: anywhere;
    }

    .roles {
      display: flex;
      justify-content: center;
      flex-wrap: wrap;
      gap: 8px;
      margin-top: 12px;
    }

    .role {
      padding: 5px 16px;
      border-radius: 20px;
      background: #dbeafe;
      color: #1d4ed8;
      font-weight: 600;
      font-size: 12px;
    }

    .navigation {
      display: flex;
      flex-direction: column;
      gap: 10px;
      margin-top: 24px;
    }

    .navigation a {
      padding: 12px;
      border: 1px solid var(--border-color);
      border-radius: var(--radius-sm);
      color: var(--primary-dark);
      font-weight: 600;
    }

    .navigation a:hover {
      background: var(--primary-light);
      border-color: var(--primary);
    }

    .logout {
      width: 100%;
      margin-top: 24px;
      padding: 13px;
      border: 1px solid #fecaca;
      border-radius: var(--radius-sm);
      background: white;
      color: var(--danger);
      font-weight: 600;
    }

    .logout:hover {
      background: #fee2e2;
    }

    .footer {
      margin-top: 24px;
      color: var(--text-muted);
      font-size: 12px;
    }

    @media (max-width: 576px) {
      .card {
        padding: 24px 16px;
      }

      h2 {
        font-size: 22px;
      }
    }
  `]
})
export class RouteTestComponent {

  protected readonly authService =
    inject(AuthService);

  private readonly route =
    inject(ActivatedRoute);

  private readonly router =
    inject(Router);

  protected readonly title =
    this.route.snapshot.data['title']
      ?? 'UrbanRide';

  protected readonly description =
    this.route.snapshot.data['description']
      ?? '';

  protected readonly accessDenied =
    this.route.snapshot.data['accessDenied']
      === true;

  protected logout(): void {

    this.authService.logout();

    void this.router.navigate(
      ['/login']
    );

  }

}
