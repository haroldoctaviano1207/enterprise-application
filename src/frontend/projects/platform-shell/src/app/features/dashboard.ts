import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ApplicationApi, ApplicationSummaryDto } from '../core/services/application-api';
import { StatusBadge } from 'ui-components';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterModule, StatusBadge],
  template: `
    <h1>Workflow Dashboard</h1>
    <div class="stats">
      @for (stat of stats(); track stat.label) {
        <div class="stat-card">
          <div class="stat-card__value">{{ stat.count }}</div>
          <div class="stat-card__label">{{ stat.label }}</div>
        </div>
      }
    </div>
    <div class="recent">
      <h2>Recent Applications</h2>
      @for (app of recentApplications(); track app.id) {
        <div class="recent__item">
          <span>{{ app.applicantName }}</span>
          <span>{{ app.applicationType }}</span>
          <ui-status-badge [status]="app.status" />
          <a [routerLink]="['/applications', app.id]">View</a>
        </div>
      } @empty {
        <p class="empty">No applications yet.</p>
      }
    </div>
  `,
  styles: [`
    .stats { display: flex; gap: 1rem; margin: 1.5rem 0; flex-wrap: wrap; }
    .stat-card {
      background: white;
      padding: 1.5rem;
      border-radius: 8px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.1);
      min-width: 150px;
      text-align: center;
    }
    .stat-card__value { font-size: 2rem; font-weight: 700; color: #1a1a2e; }
    .stat-card__label { font-size: 0.85rem; color: #666; margin-top: 0.25rem; }
    .recent { margin-top: 2rem; }
    .recent__item {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 0.75rem 1rem;
      background: white;
      margin-bottom: 0.5rem;
      border-radius: 4px;
    }
    .recent__item a { margin-left: auto; color: #1565c0; text-decoration: none; }
    .empty { color: #999; }
  `],
})
export class Dashboard implements OnInit {
  private api = inject(ApplicationApi);

  recentApplications = signal<ApplicationSummaryDto[]>([]);
  stats = signal<{ label: string; count: number }[]>([]);

  ngOnInit(): void {
    this.api.getApplications(undefined, 1, 5).subscribe((res) => {
      this.recentApplications.set(res.items);
    });

    this.loadStats();
  }

  private loadStats(): void {
    const statuses = ['Draft', 'Submitted', 'UnderReview', 'Approved', 'Rejected'];
    const results: { label: string; count: number }[] = [];

    statuses.forEach((status) => {
      this.api.getApplications(status, 1, 1).subscribe((res) => {
        results.push({ label: status, count: res.totalCount });
        this.stats.set([...results]);
      });
    });
  }
}
