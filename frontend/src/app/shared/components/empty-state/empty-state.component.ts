import { Component, input } from '@angular/core';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  template: `
    <div class="text-center py-5 px-3 bg-white border rounded-3">
      <div class="display-6 text-secondary mb-2" aria-hidden="true">
        <i [class]="'bi ' + icon()"></i>
      </div>
      <h3 class="h6 fw-semibold text-dark mb-1">{{ title() }}</h3>
      <p class="text-secondary small mb-0">{{ description() }}</p>
    </div>
  `
})
export class EmptyStateComponent {
  readonly icon = input<string>('bi-calendar-x');
  readonly title = input.required<string>();
  readonly description = input<string>('');
}
