
import { Routes } from '@angular/router';

import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { guestGuard } from './core/guards/guest.guard';

import { RoleUtilisateur } from './core/models/auth.model';

// ==========================================
// 1. ESPACE ADMIN
// ==========================================

const adminChildren: Routes = [

  {
    path: 'conducteurs',
    title: 'Conducteurs | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin'],
      module: 'conducteurs'
    },
    loadComponent: () =>
      import(
        './features/admin/driver-management/driver-management.component'
      ).then(m => m.DriverManagementComponent)
  },

  {
    path: 'vehicules',
    title: 'Véhicules | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin'],
      module: 'vehicules'
    },
    loadComponent: () =>
      import(
        './features/admin/driver-management/driver-management.component'
      ).then(m => m.DriverManagementComponent)
  },

  {
    path: 'zones',
    title: 'Zones | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin'],
      module: 'zones'
    },
    loadComponent: () =>
      import(
        './features/admin/pricing-management/pricing-management.component'
      ).then(m => m.PricingManagementComponent)
  },

  {
    path: 'tarifs',
    title: 'Tarifs | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin'],
      module: 'tarifs'
    },
    loadComponent: () =>
      import(
        './features/admin/pricing-management/pricing-management.component'
      ).then(m => m.PricingManagementComponent)
  },

  {
    path: 'paiements',
    title: 'Paiements | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Admin'],
      module: 'paiements'
    },
    loadComponent: () =>
      import(
        './features/admin/pricing-management/pricing-management.component'
      ).then(m => m.PricingManagementComponent)
  }

];

// ==========================================
// 2. ESPACE PASSAGER
// ==========================================

const passagerChildren: Routes = [

  {
    path: 'nouvelle-course',
    title: 'Nouvelle course | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Passager'],
      mode: 'nouvelle-course'
    },
    loadComponent: () =>
      import(
        './features/passager/passenger-courses/passenger-courses.component'
      ).then(m => m.PassengerCoursesComponent)
  },

  {
    path: 'historique',
    title: 'Mes courses | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Passager'],
      mode: 'historique'
    },
    loadComponent: () =>
      import(
        './features/passager/passenger-courses/passenger-courses.component'
      ).then(m => m.PassengerCoursesComponent)
  },

  {
    path: 'paiements',
    title: 'Mes paiements | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Passager'],
      mode: 'paiements'
    },
    loadComponent: () =>
      import(
        './features/passager/passenger-courses/passenger-courses.component'
      ).then(m => m.PassengerCoursesComponent)
  }

];

// ==========================================
// 3. ESPACE CONDUCTEUR
// ==========================================

const conducteurChildren: Routes = [

  {
    path: 'disponibilite',
    title: 'Disponibilité | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Conducteur'],
      mode: 'disponibilite'
    },
    loadComponent: () =>
      import(
        './features/conducteur/driver-missions/driver-missions.component'
      ).then(m => m.DriverMissionsComponent)
  },

  {
    path: 'missions',
    title: 'Mes missions | UrbanRide',
    canActivate: [authGuard, roleGuard],
    data: {
      roles: ['Conducteur'],
      mode: 'missions'
    },
    loadComponent: () =>
      import(
        './features/conducteur/driver-missions/driver-missions.component'
      ).then(m => m.DriverMissionsComponent)
  },

  {
    path: 'historique',
    redirectTo: 'missions',
    pathMatch: 'full'
  }

];

// ==========================================
// 4. CONFIGURATION COMMUNE
// ==========================================

function espace(
  path: string,
  role: RoleUtilisateur,
  title: string
): Routes[number] {

  return {

    path,

    title: `${title} | UrbanRide`,

    canActivate: [authGuard, roleGuard],

    data: {
      roles: [role],
      espace: role,
      title
    },

    loadComponent: () =>
      import(
        './layouts/dashboard-layout/dashboard-layout.component'
      ).then(m => m.DashboardLayoutComponent),

    children: [

      {
        path: '',
        pathMatch: 'full',

        loadComponent: () =>
          import(
            './features/dashboard/dashboard.component'
          ).then(m => m.DashboardComponent),

        data: {
          espace: role
        }
      },

      ...(
        role === 'Admin'
          ? adminChildren
          : role === 'Passager'
            ? passagerChildren
            : conducteurChildren
      )

    ]

  };

}

// ==========================================
// 5. ROUTES PRINCIPALES
// ==========================================

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  {
    path: 'login',
    title: 'Connexion | UrbanRide',
    canActivate: [guestGuard],

    loadComponent: () =>
      import(
        './features/auth/login/login.component'
      ).then(m => m.LoginComponent)
  },

  {
    path: 'register',
    title: 'Inscription | UrbanRide',
    canActivate: [guestGuard],

    loadComponent: () =>
      import(
        './features/auth/register/register.component'
      ).then(m => m.RegisterComponent)
  },

  espace('admin', 'Admin', 'Administration'),

  espace('passager', 'Passager', 'Espace passager'),

  espace('conducteur', 'Conducteur', 'Espace conducteur'),

  {
    path: 'access-denied',
    title: 'Accès interdit | UrbanRide',
    canActivate: [authGuard],

    loadComponent: () =>
      import(
        './shared/components/access-denied/access-denied.component'
      ).then(m => m.AccessDeniedComponent)
  },

  {
    path: '**',
    redirectTo: 'login'
  }

];
