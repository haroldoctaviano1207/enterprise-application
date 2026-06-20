import { Component } from '@angular/core';

@Component({
  selector: 'app-admin',
  standalone: true,
  template: `
    <h1>Administration</h1>
    <p>Platform administration features will be configured here.</p>
    <ul>
      <li>Workflow Configuration</li>
      <li>User Management (via Keycloak)</li>
      <li>System Health Monitoring</li>
    </ul>
  `,
})
export class Admin {}
