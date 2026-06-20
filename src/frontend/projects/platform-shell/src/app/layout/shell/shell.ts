import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { UserApi } from '../../auth/user-api';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterModule],
  template: `
    <div class="shell">
      <header class="shell__header">
        <div class="shell__logo">Enterprise Platform</div>
        <nav class="shell__nav">
          <a routerLink="/dashboard" routerLinkActive="active">Dashboard</a>
          <a routerLink="/applications" routerLinkActive="active">Applications</a>
          <a routerLink="/admin" routerLinkActive="active">Admin</a>
        </nav>
        <div class="shell__user">
          <span>{{ user.username() }}</span>
          <button (click)="user.logout()">Logout</button>
        </div>
      </header>
      <main class="shell__content">
        <router-outlet />
      </main>
    </div>
  `,
  styles: [`
    .shell {
      display: flex;
      flex-direction: column;
      height: 100vh;
    }
    .shell__header {
      display: flex;
      align-items: center;
      padding: 0 1.5rem;
      height: 60px;
      background: #1a1a2e;
      color: white;
      gap: 2rem;
    }
    .shell__logo {
      font-weight: 700;
      font-size: 1.2rem;
    }
    .shell__nav {
      display: flex;
      gap: 1rem;
    }
    .shell__nav a {
      color: #ccc;
      text-decoration: none;
      padding: 0.5rem 1rem;
      border-radius: 4px;
    }
    .shell__nav a.active {
      color: white;
      background: rgba(255,255,255,0.1);
    }
    .shell__user {
      margin-left: auto;
      display: flex;
      align-items: center;
      gap: 1rem;
    }
    .shell__user button {
      background: transparent;
      border: 1px solid #ccc;
      color: #ccc;
      padding: 0.4rem 0.8rem;
      border-radius: 4px;
      cursor: pointer;
    }
    .shell__content {
      flex: 1;
      padding: 1.5rem;
      background: #f5f5f5;
      overflow-y: auto;
    }
  `],
})
export class ShellComponent {
  user = inject(UserApi);
}
