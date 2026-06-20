import { Component, input, output } from '@angular/core';

export interface GridColumn {
  field: string;
  header: string;
  width?: string;
}

@Component({
  selector: 'ui-data-grid',
  standalone: true,
  template: `
    <div class="grid-container">
      <table class="grid">
        <thead>
          <tr>
            @for (col of columns(); track col.field) {
              <th [style.width]="col.width">{{ col.header }}</th>
            }
            @if (showActions()) {
              <th>Actions</th>
            }
          </tr>
        </thead>
        <tbody>
          @for (row of data(); track row['id']) {
            <tr (click)="rowClick.emit(row)" class="grid__row">
              @for (col of columns(); track col.field) {
                <td>{{ row[col.field] }}</td>
              }
              @if (showActions()) {
                <td>
                  <button class="btn btn--sm" (click)="actionClick.emit(row); $event.stopPropagation()">
                    View
                  </button>
                </td>
              }
            </tr>
          } @empty {
            <tr>
              <td [attr.colspan]="columns().length + (showActions() ? 1 : 0)" class="grid__empty">
                No data available
              </td>
            </tr>
          }
        </tbody>
      </table>
    </div>
  `,
  styles: [`
    .grid-container { overflow-x: auto; }
    .grid {
      width: 100%;
      border-collapse: collapse;
      background: white;
      border-radius: 8px;
      overflow: hidden;
      box-shadow: 0 1px 3px rgba(0,0,0,0.1);
    }
    .grid th {
      background: #f8f9fa;
      padding: 0.75rem 1rem;
      text-align: left;
      font-weight: 600;
      font-size: 0.85rem;
      color: #495057;
      border-bottom: 2px solid #dee2e6;
    }
    .grid td {
      padding: 0.75rem 1rem;
      border-bottom: 1px solid #f0f0f0;
      font-size: 0.9rem;
    }
    .grid__row { cursor: pointer; }
    .grid__row:hover { background: #f8f9fa; }
    .grid__empty { text-align: center; color: #999; padding: 2rem !important; }
    .btn { padding: 0.3rem 0.6rem; border: 1px solid #ddd; border-radius: 4px; cursor: pointer; background: white; }
    .btn--sm { font-size: 0.8rem; }
  `],
})
export class DataGrid {
  columns = input<GridColumn[]>([]);
  data = input<any[]>([]);
  showActions = input(true);
  rowClick = output<any>();
  actionClick = output<any>();
}
