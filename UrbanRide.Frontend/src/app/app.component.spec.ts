
import { TestBed } from '@angular/core/testing';

import { provideRouter } from '@angular/router';

import { AppComponent } from './app.component';

describe('AppComponent', () => {

  beforeEach(async () => {

    await TestBed.configureTestingModule({

      imports: [AppComponent],

      providers: [
        provideRouter([])
      ]

    }).compileComponents();

  });

  it('should create the application', () => {

    const fixture =
      TestBed.createComponent(AppComponent);

    expect(fixture.componentInstance)
      .toBeTruthy();

  });

  it('should contain a router outlet', () => {

    const fixture =
      TestBed.createComponent(AppComponent);

    fixture.detectChanges();

    const element =
      fixture.nativeElement as HTMLElement;

    expect(
      element.querySelector('router-outlet')
    ).toBeTruthy();

  });

});
