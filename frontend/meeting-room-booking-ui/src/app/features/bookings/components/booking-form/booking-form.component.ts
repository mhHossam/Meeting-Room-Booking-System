import {
  Component,
  computed,
  DestroyRef,
  ElementRef,
  OnInit,
  signal
} from '@angular/core';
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
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { BOOKING_RULES } from '../../../../core/constants/booking-rules.constants';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { NormalizedApiError } from '../../../../shared/models/api-error.model';
import {
  combineDateAndTimeToIso,
  formatTimeDisplay,
  toLocalDateInputValue
} from '../../../../shared/utilities/date-time.utils';
import { Room } from '../../../rooms/models/room.model';
import { RoomService } from '../../../rooms/services/room.service';
import { CreateBookingRequest } from '../../models/booking.model';
import { BookingService } from '../../services/booking.service';

interface BookingFormControls {
  title: FormControl<string>;
  bookedBy: FormControl<string>;
  startTime: FormControl<string>;
  endTime: FormControl<string>;
}

const nonBlankValidator: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const value = typeof control.value === 'string' ? control.value.trim() : '';
  return value.length === 0 ? { required: true } : null;
};

function parseTimeToMinutes(timeValue: string): number | null {
  const parts = timeValue.split(':').map(Number);
  if (parts.length < 2 || Number.isNaN(parts[0]) || Number.isNaN(parts[1])) {
    return null;
  }
  return parts[0] * 60 + parts[1];
}

function getDefaultTimeSlot(): { start: string; end: string } {
  const now = new Date();
  const nextHour = now.getHours() + 1;

  if (nextHour >= 8 && nextHour <= 19) {
    const start = `${String(nextHour).padStart(2, '0')}:00`;
    const end = `${String(nextHour + 1).padStart(2, '0')}:00`;
    return { start, end };
  }

  return { start: '09:00', end: '10:00' };
}

@Component({
  selector: 'app-booking-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LoadingSpinnerComponent, EmptyStateComponent],
  templateUrl: './booking-form.component.html'
})
export class BookingFormComponent implements OnInit {
  private readonly _route: ActivatedRoute;
  private readonly _router: Router;
  private readonly _roomService: RoomService;
  private readonly _bookingService: BookingService;
  private readonly _destroyRef: DestroyRef;
  private readonly _hostElement: ElementRef<HTMLElement>;

  private readonly _roomId = signal<number>(0);
  private readonly _selectedDate = signal<string>(toLocalDateInputValue());
  private readonly _room = signal<Room | null>(null);
  private readonly _isLoadingRoom = signal<boolean>(true);
  private readonly _roomLoadError = signal<string | null>(null);
  private readonly _isSubmitting = signal<boolean>(false);
  private readonly _submitted = signal<boolean>(false);
  private readonly _conflictError = signal<string | null>(null);
  private readonly _validationErrors = signal<readonly string[]>([]);

  readonly roomId = this._roomId.asReadonly();
  readonly selectedDate = this._selectedDate.asReadonly();
  readonly room = this._room.asReadonly();
  readonly isLoadingRoom = this._isLoadingRoom.asReadonly();
  readonly roomLoadError = this._roomLoadError.asReadonly();
  readonly isSubmitting = this._isSubmitting.asReadonly();
  readonly conflictError = this._conflictError.asReadonly();
  readonly validationErrors = this._validationErrors.asReadonly();
  readonly bookingRules = BOOKING_RULES;

  readonly roomDisplayLabel = computed<string>(() => {
    const activeRoom = this._room();
    if (!activeRoom) {
      return '';
    }
    return `${activeRoom.name} (Floor ${activeRoom.floor} · ${activeRoom.capacity} seats)`;
  });

  readonly bookingForm: FormGroup<BookingFormControls>;

  constructor(
    formBuilder: NonNullableFormBuilder,
    route: ActivatedRoute,
    router: Router,
    roomService: RoomService,
    bookingService: BookingService,
    destroyRef: DestroyRef,
    hostElement: ElementRef<HTMLElement>
  ) {
    this._route = route;
    this._router = router;
    this._roomService = roomService;
    this._bookingService = bookingService;
    this._destroyRef = destroyRef;
    this._hostElement = hostElement;

    const defaultSlot = getDefaultTimeSlot();

    this.bookingForm = formBuilder.group(
      {
        title: [
          '',
          [nonBlankValidator, Validators.maxLength(BOOKING_RULES.maxTitleLength)]
        ],
        bookedBy: [
          '',
          [nonBlankValidator, Validators.maxLength(BOOKING_RULES.maxBookedByLength)]
        ],
        startTime: [defaultSlot.start, [Validators.required]],
        endTime: [defaultSlot.end, [Validators.required]]
      },
      { validators: [this.createTimeSlotValidator()] }
    );
  }

  ngOnInit(): void {
    this._selectedDate.set(toLocalDateInputValue());

    this._route.paramMap
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe((params) => {
        const parsedId = Number(params.get('id'));
        if (!Number.isNaN(parsedId) && parsedId > 0) {
          this._roomId.set(parsedId);
          this.loadRoom(parsedId);
        } else {
          this._roomLoadError.set('Invalid room identifier.');
          this._isLoadingRoom.set(false);
        }
      });
  }

  loadRoom(targetRoomId: number = this._roomId()): void {
    if (targetRoomId <= 0) {
      return;
    }

    this._isLoadingRoom.set(true);
    this._roomLoadError.set(null);

    this._roomService
      .getAllRooms()
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (rooms) => {
          const found = rooms.find((item) => item.id === targetRoomId) ?? null;
          this._room.set(found);
          this._isLoadingRoom.set(false);
        },
        error: (error: NormalizedApiError) => {
          this._roomLoadError.set(
            error.message || 'Unable to load room details. Please try again.'
          );
          this._isLoadingRoom.set(false);
        }
      });
  }

  hasFieldError(controlName: keyof BookingFormControls): boolean {
    const control = this.bookingForm.controls[controlName];
    return control.invalid && (control.touched || this._submitted());
  }

  timeSlotErrorMessage(): string | null {
    const { startTime, endTime } = this.bookingForm.controls;
    const interacted = startTime.touched || endTime.touched || this._submitted();

    if (!interacted) {
      return null;
    }

    const errors = this.bookingForm.errors;
    if (!errors) {
      return null;
    }

    if (typeof errors['timeSlotError'] === 'string') {
      return errors['timeSlotError'];
    }

    return null;
  }

  clearServerErrors(): void {
    if (this._conflictError() || this._validationErrors().length > 0) {
      this._conflictError.set(null);
      this._validationErrors.set([]);
    }
  }

  onSubmit(): void {
    const activeRoom = this._room();
    if (!activeRoom) {
      return;
    }

    this._submitted.set(true);
    this.clearServerErrors();
    this.bookingForm.updateValueAndValidity();

    if (this.bookingForm.invalid) {
      this.bookingForm.markAllAsTouched();
      this.focusFirstInvalidControl();
      return;
    }

    const raw = this.bookingForm.getRawValue();
    const dateValue = this._selectedDate();

    const request: CreateBookingRequest = {
      roomId: activeRoom.id,
      title: raw.title.trim(),
      bookedBy: raw.bookedBy.trim(),
      startTime: combineDateAndTimeToIso(dateValue, raw.startTime),
      endTime: combineDateAndTimeToIso(dateValue, raw.endTime)
    };

    this._isSubmitting.set(true);

    this._bookingService
      .createBooking(request)
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (createdBooking) => {
          this._isSubmitting.set(false);
          const successMessage = `Booking "${createdBooking.title}" (${formatTimeDisplay(createdBooking.startTime)} – ${formatTimeDisplay(createdBooking.endTime)}) confirmed for ${createdBooking.roomName}.`;

          void this._router.navigate(['/rooms', activeRoom.id], {
            queryParams: { date: dateValue },
            state: { bookingSuccess: successMessage }
          });
        },
        error: (error: NormalizedApiError) => {
          this._isSubmitting.set(false);

          if (error.isConflict) {
            this._conflictError.set(error.message);
          } else {
            this._validationErrors.set(
              error.errors.length > 0 ? error.errors : [error.message]
            );
          }
        }
      });
  }

  private createTimeSlotValidator(): ValidatorFn {
    const workStartMinutes = parseTimeToMinutes(BOOKING_RULES.workingDayStart) ?? 480;
    const workEndMinutes = parseTimeToMinutes(BOOKING_RULES.workingDayEnd) ?? 1200;
    const maxDurationMinutes = BOOKING_RULES.maxDurationHours * 60;

    return (group: AbstractControl): ValidationErrors | null => {
      const dateValue = this._selectedDate();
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

  private focusFirstInvalidControl(): void {
    const firstInvalid = this._hostElement.nativeElement.querySelector<HTMLElement>(
      'input.ng-invalid, input.is-invalid'
    );
    firstInvalid?.focus();
  }
}
