import { Component, input, computed } from '@angular/core';

@Component({
  selector: 'ui-status-badge',
  standalone: true,
  template: `<span class="badge" [class]="badgeClass()">{{ status() }}</span>`,
  styles: [`
    .badge {
      display: inline-block;
      padding: 0.25rem 0.75rem;
      border-radius: 12px;
      font-size: 0.75rem;
      font-weight: 600;
      text-transform: uppercase;
    }
    .badge--draft { background: #e0e0e0; color: #616161; }
    .badge--submitted { background: #e3f2fd; color: #1565c0; }
    .badge--underreview { background: #fff3e0; color: #e65100; }
    .badge--approved { background: #e8f5e9; color: #2e7d32; }
    .badge--rejected { background: #ffebee; color: #c62828; }
  `],
})
export class StatusBadge {
  status = input('Draft');
  badgeClass = computed(() => `badge badge--${this.status().toLowerCase()}`);
}
