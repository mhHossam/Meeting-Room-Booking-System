import { Component, DestroyRef, ElementRef, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  FormControl,
  FormGroup,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BOOKING_RULES } from '../../../../core/constants/booking-rules.constants';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { NormalizedApiError } from '../../../../shared/models/api-error.model';
import {
  combineDateAndTimeToIso,
  toLocalDateInputValue
} from '../../../../shared/utilities/date-time.utils';
import {
  createTimeSlotValidator,
  getDefaultTimeSlot
} from '../../../../shared/utilities/time-slot.validator';
import { Room } from '../../models/room.model';
import { RoomService } from '../../services/room.service';

interface AvailableSearchFormControls {
  startTime: FormControl<string>;
  endTime: FormControl<string>;
  minCapacity: FormControl<number>;
}

@Component({
  selector: 'app-available-rooms',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LoadingSpinnerComponent, EmptyStateComponent],
  templateUrl: './available-rooms.component.html'
})
export class AvailableRoomsComponent {
  private readonly _roomService: RoomService;
  private readonly _destroyRef: DestroyRef;
  private readonly _hostElement: ElementRef<HTMLElement>;

  private readonly _todayDate = signal<string>(toLocalDateInputValue());
  private readonly _availableRooms = signal<readonly Room[]>([]);
  private readonly _isSearching = signal<boolean>(false);
  private readonly _hasSearched = signal<boolean>(false);
  private readonly _submitted = signal<boolean>(false);
  private readonly _serverErrors = signal<readonly string[]>([]);

  readonly todayDate = this._todayDate.asReadonly();
  readonly availableRooms = this._availableRooms.asReadonly();
  readonly isSearching = this._isSearching.asReadonly();
  readonly hasSearched = this._hasSearched.asReadonly();
  readonly serverErrors = this._serverErrors.asReadonly();
  readonly bookingRules = BOOKING_RULES;

  readonly searchForm: FormGroup<AvailableSearchFormControls>;

  constructor(
    formBuilder: NonNullableFormBuilder,
    roomService: RoomService,
    destroyRef: DestroyRef,
    hostElement: ElementRef<HTMLElement>
  ) {
    this._roomService = roomService;
    this._destroyRef = destroyRef;
    this._hostElement = hostElement;

    const defaults = getDefaultTimeSlot();

    this.searchForm = formBuilder.group(
      {
        startTime: [defaults.startTime, [Validators.required]],
        endTime: [defaults.endTime, [Validators.required]],
        minCapacity: [1, [Validators.required, Validators.min(1)]]
      },
      { validators: [createTimeSlotValidator(() => this._todayDate())] }
    );
  }

  hasFieldError(controlName: keyof AvailableSearchFormControls): boolean {
    const control = this.searchForm.controls[controlName];
    return control.invalid && (control.touched || this._submitted());
  }

  timeSlotErrorMessage(): string | null {
    const { startTime, endTime } = this.searchForm.controls;
    const interacted = startTime.touched || endTime.touched || this._submitted();

    if (!interacted) {
      return null;
    }

    const errors = this.searchForm.errors;
    if (errors && typeof errors['timeSlotError'] === 'string') {
      return errors['timeSlotError'];
    }

    return null;
  }

  clearServerErrors(): void {
    if (this._serverErrors().length > 0) {
      this._serverErrors.set([]);
    }
  }

  onSearch(): void {
    this._todayDate.set(toLocalDateInputValue());
    this._submitted.set(true);
    this.clearServerErrors();
    this.searchForm.updateValueAndValidity();

    if (this.searchForm.invalid) {
      this.searchForm.markAllAsTouched();
      const firstInvalid = this._hostElement.nativeElement.querySelector<HTMLElement>(
        'input.ng-invalid, input.is-invalid'
      );
      firstInvalid?.focus();
      return;
    }

    const raw = this.searchForm.getRawValue();
    const dateValue = this._todayDate();
    this._isSearching.set(true);

    this._roomService
      .getAvailableRooms({
        startTime: combineDateAndTimeToIso(dateValue, raw.startTime),
        endTime: combineDateAndTimeToIso(dateValue, raw.endTime),
        minCapacity: Number(raw.minCapacity)
      })
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (rooms) => {
          this._availableRooms.set(rooms);
          this._hasSearched.set(true);
          this._isSearching.set(false);
        },
        error: (error: NormalizedApiError) => {
          this._availableRooms.set([]);
          this._serverErrors.set(
            error.errors.length > 0 ? error.errors : [error.message]
          );
          this._isSearching.set(false);
        }
      });
  }
}
