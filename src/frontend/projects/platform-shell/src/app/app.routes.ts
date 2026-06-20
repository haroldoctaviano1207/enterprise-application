import { Routes } from '@angular/router';
import { loadRemoteModule } from '@angular-architects/native-federation';
import { authGuard } from './auth/auth.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full',
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/dashboard').then(
        (m) => m.Dashboard
      ),
  },
  {
    path: 'applications',
    canActivate: [authGuard],
    loadChildren: () =>
      loadRemoteModule('mfe-applications', './routes')
        .then((m) => m.REMOTE_ROUTES)
        .catch(() =>
          import('./features/application.routes').then(
            (m) => m.APPLICATIONS_ROUTES
          )
        ),
  },
  {
    path: 'admin',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/admin/admin.routes').then((m) => m.ADMIN_ROUTES),
  },
  {
    path: 'callback',
    loadComponent: () =>
      import('./auth/callback/callback').then((m) => m.Callback),
  },
];
