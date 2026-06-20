import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ActionButton, StatusBadge } from 'ui-components';
import {
  ApplicationApi,
  ApplicationDto,
  ApplicationEventsDto,
  AvailableTransitionsDto,
} from '../../../core/services/application-api';

@Component({
  selector: 'app-application-detail',
  imports: [RouterModule, FormsModule, DatePipe, StatusBadge, ActionButton],
  template: `
    @if (application()) {
      <div class="detail">
        <div class="detail__header">
          <a routerLink="../">← Back</a>
          <h1>{{ application()!.applicantName }}</h1>
          <ui-status-badge [status]="application()!.status" />
        </div>

        <div class="detail__info">
          <div class="info-row"><strong>ID:</strong> {{ application()!.id }}</div>
          <div class="info-row"><strong>Type:</strong> {{ application()!.applicationType }}</div>
          <div class="info-row"><strong>Created:</strong> {{ application()!.createdAt | date:'medium' }}</div>
          <div class="info-row"><strong>Version:</strong> {{ application()!.version }}</div>
          @if (application()!.submittedBy) {
            <div class="info-row"><strong>Submitted by:</strong> {{ application()!.submittedBy }}</div>
          }
          @if (application()!.approvedBy) {
            <div class="info-row"><strong>Approved by:</strong> {{ application()!.approvedBy }}</div>
          }
          @if (application()!.rejectedBy) {
            <div class="info-row"><strong>Rejected by:</strong> {{ application()!.rejectedBy }}</div>
            <div class="info-row"><strong>Reason:</strong> {{ application()!.rejectionReason }}</div>
          }
        </div>

        <div class="detail__actions">
          <h2>Available Actions</h2>
          @if (transitions()?.isTerminal) {
            <p class="terminal">This application is in a terminal state.</p>
          } @else {
            @for (action of transitions()?.availableActions; track action.action) {
              @if (action.action === 'Reject') {
                <div class="reject-form">
                  <input [(ngModel)]="rejectReason" placeholder="Rejection reason" />
                  <ui-action-button
                    [label]="action.action"
                    variant="danger"
                    (clicked)="executeAction(action.action)" />
                </div>
              } @else {
                <ui-action-button
                  [label]="action.action"
                  [variant]="getVariant(action.action)"
                  (clicked)="executeAction(action.action)" />
              }
            }
          }
        </div>

        <div class="detail__events">
          <h2>Event History</h2>
          @for (event of events()?.events; track event.version) {
            <div class="event">
              <span class="event__version">v{{ event.version }}</span>
              <span class="event__type">{{ event.eventType }}</span>
              <span class="event__time">{{ event.occurredOn | date:'medium' }}</span>
            </div>
          }
        </div>
      </div>
    }
  `,
  styles: [`
    .detail__header { display: flex; align-items: center; gap: 1rem; margin-bottom: 1.5rem; }
    .detail__header a { color: #1565c0; text-decoration: none; }
    .detail__info {
      background: white; padding: 1.5rem; border-radius: 8px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.1); margin-bottom: 1.5rem;
    }
    .info-row { margin-bottom: 0.5rem; }
    .detail__actions {
      background: white; padding: 1.5rem; border-radius: 8px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.1); margin-bottom: 1.5rem;
      display: flex; flex-direction: column; gap: 0.5rem;
    }
    .terminal { color: #666; font-style: italic; }
    .reject-form { display: flex; gap: 0.5rem; }
    .reject-form input { padding: 0.5rem; border: 1px solid #ddd; border-radius: 4px; flex: 1; }
    .detail__events {
      background: white; padding: 1.5rem; border-radius: 8px;
      box-shadow: 0 1px 3px rgba(0,0,0,0.1);
    }
    .event {
      display: flex; gap: 1rem; padding: 0.5rem 0;
      border-bottom: 1px solid #f0f0f0; align-items: center;
    }
    .event__version { font-weight: 700; color: #1565c0; min-width: 30px; }
    .event__type { font-weight: 500; }
    .event__time { margin-left: auto; color: #999; font-size: 0.85rem; }
  `],
})
export class ApplicationDetail implements OnInit {
  private api = inject(ApplicationApi);
  private route = inject(ActivatedRoute);

  application = signal<ApplicationDto | null>(null);
  transitions = signal<AvailableTransitionsDto | null>(null);
  events = signal<ApplicationEventsDto | null>(null);
  rejectReason = '';

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) return;
    this.loadAll(id);
  }

  loadAll(id: string): void {
    this.api.getApplication(id).subscribe((app) => this.application.set(app));
    this.api.getTransitions(id).subscribe((t) => this.transitions.set(t));
    this.api.getEvents(id).subscribe((e) => this.events.set(e));
  }

  executeAction(action: string): void {
    const id = this.application()?.id;
    if (!id) return;

    switch (action) {
      case 'Submit':
        this.api.submitApplication(id).subscribe(() => this.loadAll(id));
        break;
      case 'StartReview':
        this.api.startReview(id).subscribe(() => this.loadAll(id));
        break;
      case 'Approve':
        this.api.approveApplication(id).subscribe(() => this.loadAll(id));
        break;
      case 'Reject':
        if (!this.rejectReason.trim()) return;
        this.api.rejectApplication(id, this.rejectReason).subscribe(() => this.loadAll(id));
        break;
    }
  }

  getVariant(action: string): 'primary' | 'success' | 'danger' | 'secondary' {
    switch (action) {
      case 'Approve':
        return 'success';
      case 'Reject':
        return 'danger';
      case 'Submit':
        return 'primary';
      default:
        return 'secondary';
    }
  }
}
