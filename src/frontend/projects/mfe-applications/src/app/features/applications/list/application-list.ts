import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ActionButton, DataGrid, GridColumn } from 'ui-components';
import {
  ApplicationApi,
  ApplicationSummaryDto,
} from '../../../core/services/application-api';

@Component({
  selector: 'app-application-list',
  imports: [FormsModule, DataGrid, ActionButton],
  template: `
    <div class="header">
      <h1>Applications</h1>
      <ui-action-button
        label="New Application"
        variant="primary"
        (clicked)="showCreateForm.set(!showCreateForm())" />
    </div>

    @if (showCreateForm()) {
      <div class="create-form">
        <input [(ngModel)]="newName" placeholder="Applicant Name" />
        <select [(ngModel)]="newType">
          <option value="Default">Default Workflow</option>
          <option value="Express">Express Workflow</option>
        </select>
        <ui-action-button
          label="Create"
          variant="success"
          [loading]="creating()"
          (clicked)="create()" />
      </div>
    }

    <div class="filters">
      <select [(ngModel)]="statusFilter" (ngModelChange)="loadApplications()">
        <option value="">All Statuses</option>
        <option value="Draft">Draft</option>
        <option value="Submitted">Submitted</option>
        <option value="UnderReview">Under Review</option>
        <option value="Approved">Approved</option>
        <option value="Rejected">Rejected</option>
      </select>
    </div>

    <ui-data-grid
      [columns]="columns"
      [data]="applications()"
      (actionClick)="viewApplication($event)" />
  `,
  styles: [`
    .header { display: flex; justify-content: space-between; align-items: center; }
    .create-form {
      display: flex; gap: 1rem; margin: 1rem 0; padding: 1rem;
      background: white; border-radius: 8px; box-shadow: 0 1px 3px rgba(0,0,0,0.1);
    }
    .create-form input, .create-form select {
      padding: 0.5rem; border: 1px solid #ddd; border-radius: 4px; font-size: 0.9rem;
    }
    .filters { margin: 1rem 0; }
    .filters select { padding: 0.5rem; border: 1px solid #ddd; border-radius: 4px; }
  `],
})
export class ApplicationList implements OnInit {
  private api = inject(ApplicationApi);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  applications = signal<ApplicationSummaryDto[]>([]);
  showCreateForm = signal(false);
  creating = signal(false);
  statusFilter = '';
  newName = '';
  newType = 'Default';

  columns: GridColumn[] = [
    { field: 'applicantName', header: 'Applicant', width: '25%' },
    { field: 'applicationType', header: 'Type', width: '20%' },
    { field: 'status', header: 'Status', width: '15%' },
    { field: 'createdAt', header: 'Created', width: '25%' },
  ];

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.api
      .getApplications(this.statusFilter || undefined)
      .subscribe((res) => this.applications.set(res.items));
  }

  create(): void {
    if (!this.newName.trim()) return;
    this.creating.set(true);

    this.api.createApplication(this.newName, this.newType).subscribe({
      next: () => {
        this.creating.set(false);
        this.showCreateForm.set(false);
        this.newName = '';
        this.loadApplications();
      },
      error: () => this.creating.set(false),
    });
  }

  viewApplication(row: { id: string }): void {
    this.router.navigate([row.id], { relativeTo: this.route });
  }
}
