import { Component, input } from '@angular/core';

@Component({
  selector: 'app-loading-spinner',
  standalone: true,
  template: `
    <div class="d-flex flex-column align-items-center justify-content-center py-5 text-secondary" role="status">
      <div class="spinner-border text-primary mb-3" aria-hidden="true"></div>
      <span class="fw-medium">{{ message() }}</span>
    </div>
  `
})
export class LoadingSpinnerComponent {
  readonly message = input<string>('Loading...');
}
