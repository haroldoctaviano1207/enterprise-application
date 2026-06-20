import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideAuth } from 'angular-auth-oidc-client';
import { provideRouter } from '@angular/router';

import { REMOTE_ROUTES } from './remote-routes';
import { authConfig } from './auth/auth.config';
import { authInterceptor } from './auth/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(),
    provideRouter(REMOTE_ROUTES),
    provideHttpClient(withInterceptors([authInterceptor])),
    provideAuth(authConfig),
  ],
};
