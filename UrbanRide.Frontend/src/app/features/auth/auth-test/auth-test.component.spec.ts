
import { TestBed } from '@angular/core/testing';

import { provideRouter } from '@angular/router';

import { provideHttpClient } from '@angular/common/http';

import {
  provideHttpClientTesting
} from '@angular/common/http/testing';

import {
  AuthTestComponent
} from './auth-test.component';

describe('AuthTestComponent', () => {

  beforeEach(async () => {

    sessionStorage.removeItem('urbanride_session');

    await TestBed.configureTestingModule({

      imports: [AuthTestComponent],

      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting()
      ]

    }).compileComponents();

  });

  it('should create the component', () => {

    const fixture =
      TestBed.createComponent(AuthTestComponent);

    expect(fixture.componentInstance)
      .toBeTruthy();

  });

  it('should render the welcome title', () => {

    const fixture =
      TestBed.createComponent(AuthTestComponent);

    fixture.detectChanges();

    const compiled =
      fixture.nativeElement as HTMLElement;

    expect(
      compiled.querySelector('h2')?.textContent
    ).toContain('Bienvenue sur UrbanRide');

  });

});
