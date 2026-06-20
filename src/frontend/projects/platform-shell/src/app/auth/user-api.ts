import { Service, inject, signal, computed } from '@angular/core';
import { OidcSecurityService } from 'angular-auth-oidc-client';
import { toSignal } from '@angular/core/rxjs-interop';

@Service()
export class UserApi {
  private oidc = inject(OidcSecurityService);

  private userData = toSignal(this.oidc.userData$);
  private authState = toSignal(this.oidc.isAuthenticated$);

  isAuthenticated = computed(() => this.authState()?.isAuthenticated ?? false);
  username = computed(() => this.userData()?.userData?.preferred_username ?? 'Unknown');
  email = computed(() => this.userData()?.userData?.email ?? '');
  roles = computed(() => this.userData()?.userData?.realm_access?.roles ?? []);

  hasRole(role: string): boolean {
    return this.roles().includes(role);
  }

  login(): void {
    this.oidc.authorize();
  }

  logout(): void {
    this.oidc.logoff().subscribe();
  }
}
