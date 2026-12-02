
import {
  Component,
  inject
} from '@angular/core';

import {
  NavigationService
} from '../../../core/services/navigation.service';

@Component({

  selector: 'app-access-denied',

  standalone: true,

  template: `

    <main>

      <section>

        <img
          src="images/urbanride-logo.svg"
          alt="UrbanRide"
          width="52"
          height="52">

        <p class="code">

          403 · ACCÈS INTERDIT

        </p>

        <h1>Accès non autorisé</h1>

        <p>
          Votre rôle ne vous permet pas
          de consulter cette page.
        </p>

        <button
          type="button"
          (click)="home()">

          Retour à mon espace

        </button>

        <button
          class="secondary"
          type="button"
          (click)="logout()">

          Se déconnecter

        </button>

      </section>

    </main>

  `,

  styles: [`

    main {
      min-height: 100vh;
      display: grid;
      place-items: center;
      padding: 20px;
      background: #f8fafc;
    }

    section {
      max-width: 460px;
      width: 100%;
      padding: 36px;
      background: white;
      border: 1px solid #e2e8f0;
      border-radius: 20px;
      text-align: center;
      display: grid;
      gap: 18px;
      justify-items: center;
    }

    h1 {
      font-size: 28px;
      color: #0f172a;
    }

    p {
      color: #64748b;
    }

    .code {
      color: #b91c1c;
      font-weight: 700;
      font-size: 12px;
    }

    button {
      width: 100%;
      padding: 13px;
      border: 0;
      border-radius: 9px;
      background: #047857;
      color: white;
      font-weight: 600;
      cursor: pointer;
    }

    .secondary {
      background: white;
      border: 1px solid #e2e8f0;
      color: #475569;
    }

  `]

})
export class AccessDeniedComponent {

  private readonly navigation =
    inject(NavigationService);

  protected home(): void {

    void this.navigation.allerVersMonEspace();

  }

  protected logout(): void {

    void this.navigation.deconnecter();

  }

}
