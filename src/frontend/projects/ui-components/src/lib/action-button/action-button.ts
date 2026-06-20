import { Component, input, output, computed } from '@angular/core';

@Component({
  selector: 'ui-action-button',
  standalone: true,
  template: `
    <button
      [class]="buttonClass()"
      [disabled]="disabled() || loading()"
      (click)="clicked.emit()">
      @if (loading()) {
        <span class="spinner"></span>
      }
      {{ label() }}
    </button>
  `,
  styles: [`
    .action-btn {
      padding: 0.5rem 1.2rem;
      border: none;
      border-radius: 4px;
      font-weight: 500;
      cursor: pointer;
      font-size: 0.9rem;
      transition: opacity 0.2s;
    }
    .action-btn:disabled { opacity: 0.5; cursor: not-allowed; }
    .action-btn--primary { background: #1565c0; color: white; }
    .action-btn--success { background: #2e7d32; color: white; }
    .action-btn--danger { background: #c62828; color: white; }
    .action-btn--secondary { background: #f5f5f5; color: #333; border: 1px solid #ddd; }
    .spinner {
      display: inline-block;
      width: 12px;
      height: 12px;
      border: 2px solid rgba(255,255,255,0.3);
      border-top-color: white;
      border-radius: 50%;
      animation: spin 0.6s linear infinite;
      margin-right: 0.5rem;
    }
    @keyframes spin { to { transform: rotate(360deg); } }
  `],
})
export class ActionButton {
  label = input('Action');
  variant = input<'primary' | 'success' | 'danger' | 'secondary'>('primary');
  disabled = input(false);
  loading = input(false);
  clicked = output();

  buttonClass = computed(() => `action-btn action-btn--${this.variant()}`);
}
