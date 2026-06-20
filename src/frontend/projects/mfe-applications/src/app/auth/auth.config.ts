import { PassedInitialConfig } from 'angular-auth-oidc-client';

export const authConfig: PassedInitialConfig = {
  config: {
    authority: 'http://localhost:8080/realms/enterprise-platform',
    redirectUrl: 'http://localhost:4201/callback',
    postLogoutRedirectUri: 'http://localhost:4201',
    clientId: 'platform-ui',
    scope: 'openid profile email',
    responseType: 'code',
    silentRenew: true,
    useRefreshToken: true,
    renewTimeBeforeTokenExpiresInSeconds: 30,
  },
};
