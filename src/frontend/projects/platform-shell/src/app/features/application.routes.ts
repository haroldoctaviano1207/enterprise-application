import { Routes } from '@angular/router';

export const APPLICATIONS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./applications/list/application-list').then(
        (m) => m.ApplicationList
      ),
  },
  {
    path: ':id',
    loadComponent: () =>
      import('./applications/detail/application-detail').then(
        (m) => m.ApplicationDetail
      ),
  },
];
