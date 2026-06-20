import { Routes } from '@angular/router';
import { authGuard } from './auth/auth.guard';

export const REMOTE_ROUTES: Routes = [
  {
    path: 'callback',
    loadComponent: () => import('./auth/callback/callback').then((m) => m.Callback),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/application.routes').then((m) => m.APPLICATIONS_ROUTES),
  },
];
