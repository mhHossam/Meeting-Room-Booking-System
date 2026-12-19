import { Component, DestroyRef, ElementRef, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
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
import { Room } from '../../models/room.model';
import { RoomService } from '../../services/room.service';

interface AvailableSearchFormControls {
  startTime: FormControl<string>;
  endTime: FormControl<string>;
  minCapacity: FormControl<number>;
}

function parseTimeToMinutes(timeValue: string): number | null {
  const parts = timeValue.split(':').map(Number);
  if (parts.length < 2 || Number.isNaN(parts[0]) || Number.isNaN(parts[1])) {
    return null;
  }
  return parts[0] * 60 + parts[1];
}

function getDefaultTimeSlot(): { startTime: string; endTime: string } {
  const now = new Date();
  const nextHour = now.getHours() + 1;

  if (nextHour >= 8 && nextHour <= 19) {
    return {
      startTime: `${String(nextHour).padStart(2, '0')}:00`,
      endTime: `${String(nextHour + 1).padStart(2, '0')}:00`
    };
  }

  return {
    startTime: '09:00',
    endTime: '10:00'
  };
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
      { validators: [this.createTimeSlotValidator()] }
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

  private createTimeSlotValidator(): ValidatorFn {
    const workStartMinutes = parseTimeToMinutes(BOOKING_RULES.workingDayStart) ?? 480;
    const workEndMinutes = parseTimeToMinutes(BOOKING_RULES.workingDayEnd) ?? 1200;
    const maxDurationMinutes = BOOKING_RULES.maxDurationHours * 60;

    return (group: AbstractControl): ValidationErrors | null => {
      const dateValue = this._todayDate();
      const startTime = group.get('startTime')?.value as string | undefined;
      const endTime = group.get('endTime')?.value as string | undefined;

      if (!dateValue || !startTime || !endTime) {
        return null;
      }

      const startMinutes = parseTimeToMinutes(startTime);
      const endMinutes = parseTimeToMinutes(endTime);

      if (startMinutes === null || endMinutes === null) {
        return { timeSlotError: 'Please enter valid start and end times.' };
      }

      if (endMinutes <= startMinutes) {
        return { timeSlotError: 'End time must be greater than start time.' };
      }

      if (
        startMinutes < workStartMinutes ||
        startMinutes >= workEndMinutes ||
        endMinutes <= workStartMinutes ||
        endMinutes > workEndMinutes
      ) {
        return {
          timeSlotError: `Bookings must fall within working hours (${BOOKING_RULES.workingDayStart} to ${BOOKING_RULES.workingDayEnd}).`
        };
      }

      if (endMinutes - startMinutes > maxDurationMinutes) {
        return {
          timeSlotError: `Booking duration cannot exceed ${BOOKING_RULES.maxDurationHours} hours.`
        };
      }

      const startDateTime = new Date(combineDateAndTimeToIso(dateValue, startTime));
      if (!Number.isNaN(startDateTime.getTime()) && startDateTime < new Date()) {
        return { timeSlotError: 'Booking cannot start in the past.' };
      }

      return null;
    };
  }
}
