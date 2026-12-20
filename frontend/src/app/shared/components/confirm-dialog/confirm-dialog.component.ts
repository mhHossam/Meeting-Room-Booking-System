import { Component, ElementRef, input, output, viewChild } from '@angular/core';

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  template: `
    <dialog
      #dialogEl
      class="confirm-dialog border-0 rounded-3 shadow p-0"
      aria-labelledby="confirm-dialog-title"
      (close)="onDialogClose()">
      <div class="p-4">
        <div class="d-flex align-items-start gap-3 mb-3">
          <div class="text-danger fs-4 lh-1" aria-hidden="true">
            <i class="bi bi-exclamation-octagon-fill"></i>
          </div>
          <div>
            <h1 id="confirm-dialog-title" class="h5 fw-semibold mb-1">{{ title() }}</h1>
            <p class="text-secondary mb-0">{{ message() }}</p>
            @if (detail()) {
              <div class="mt-2 p-2 bg-light border rounded small text-dark fw-medium">
                {{ detail() }}
              </div>
            }
          </div>
        </div>

        <form method="dialog" class="d-flex justify-content-end gap-2 mt-4">
          <button type="submit" value="cancel" class="btn btn-outline-secondary" autofocus>
            {{ cancelLabel() }}
          </button>
          <button type="submit" value="confirm" class="btn btn-danger">
            <i class="bi bi-trash3 me-1" aria-hidden="true"></i>{{ confirmLabel() }}
          </button>
        </form>
      </div>
    </dialog>
  `
})
export class ConfirmDialogComponent {
  private readonly _dialogRef = viewChild.required<ElementRef<HTMLDialogElement>>('dialogEl');

  readonly title = input<string>('Confirm Action');
  readonly message = input<string>('Are you sure you want to proceed?');
  readonly detail = input<string>('');
  readonly confirmLabel = input<string>('Confirm');
  readonly cancelLabel = input<string>('Keep Booking');

  readonly confirmed = output<void>();
  readonly cancelled = output<void>();

  open(): void {
    const dialog = this._dialogRef().nativeElement;
    if (!dialog.open) {
      dialog.returnValue = '';
      dialog.showModal();
    }
  }

  onDialogClose(): void {
    const dialog = this._dialogRef().nativeElement;
    const action = dialog.returnValue;
    dialog.returnValue = '';

    if (action === 'confirm') {
      this.confirmed.emit();
    } else {
      this.cancelled.emit();
    }
  }
}
