
import { TestBed } from '@angular/core/testing';

import {
  HttpClient,
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';

import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { jwtInterceptor } from './jwt.interceptor';

import { AuthService } from '../services/auth.service';

import { API_ENDPOINTS } from '../config/api-endpoints';

describe('JwtInterceptor', () => {

  let http: HttpClient;

  let httpTesting: HttpTestingController;

  let token: string | null;

  let logoutCalled: boolean;

  beforeEach(() => {

    token = 'test-jwt-token';

    logoutCalled = false;

    TestBed.configureTestingModule({

      providers: [

        provideHttpClient(
          withInterceptors([jwtInterceptor])
        ),

        provideHttpClientTesting(),

        {
          provide: AuthService,

          useValue: {

            getToken: () => token,

            logout: () => {
              logoutCalled = true;
              token = null;
            }

          }
        }

      ]

    });

    http = TestBed.inject(HttpClient);

    httpTesting =
      TestBed.inject(HttpTestingController);

  });

  afterEach(() => {

    httpTesting.verify();

  });

  // ==========================================
  // Test 1 : Ajouter le JWT
  // ==========================================

  it('should add JWT to Gateway requests', () => {

    http.get(API_ENDPOINTS.AUTH.ME)
      .subscribe();

    const req = httpTesting.expectOne(
      API_ENDPOINTS.AUTH.ME
    );

    expect(
      req.request.headers.get('Authorization')
    ).toBe('Bearer test-jwt-token');

    req.flush({});

  });

  // ==========================================
  // Test 2 : Exclure la connexion
  // ==========================================

  it('should not add JWT to login', () => {

    http.post(
      API_ENDPOINTS.AUTH.LOGIN,
      {}
    ).subscribe();

    const req = httpTesting.expectOne(
      API_ENDPOINTS.AUTH.LOGIN
    );

    expect(
      req.request.headers.has('Authorization')
    ).toBe(false);

    req.flush({});

  });

  // ==========================================
  // Test 3 : Exclure les API externes
  // ==========================================

  it('should not send JWT to external APIs', () => {

    const url =
      'https://example.com/api/test';

    http.get(url).subscribe();

    const req = httpTesting.expectOne(url);

    expect(
      req.request.headers.has('Authorization')
    ).toBe(false);

    req.flush({});

  });

  // ==========================================
  // Test 4 : Deconnexion apres HTTP 401
  // ==========================================

  it('should logout after HTTP 401', () => {

    http.get(API_ENDPOINTS.AUTH.ME)
      .subscribe({

        error: error => {
          expect(error.status).toBe(401);
        }

      });

    const req = httpTesting.expectOne(
      API_ENDPOINTS.AUTH.ME
    );

    req.flush(null, {

      status: 401,
      statusText: 'Unauthorized'

    });

    expect(logoutCalled).toBe(true);

  });

  // ==========================================
  // Test 5 : Ne pas deconnecter apres HTTP 403
  // ==========================================

  it('should keep session after HTTP 403', () => {

    http.get(API_ENDPOINTS.AUTH.ME)
      .subscribe({

        error: error => {
          expect(error.status).toBe(403);
        }

      });

    const req = httpTesting.expectOne(
      API_ENDPOINTS.AUTH.ME
    );

    req.flush(null, {

      status: 403,
      statusText: 'Forbidden'

    });

    expect(logoutCalled).toBe(false);

  });

});
