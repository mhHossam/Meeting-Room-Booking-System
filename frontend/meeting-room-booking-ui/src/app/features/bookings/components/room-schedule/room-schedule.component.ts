import { Component, computed, DestroyRef, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { NormalizedApiError } from '../../../../shared/models/api-error.model';
import {
  addDaysToDateInput,
  formatDurationBadge,
  formatReadableDate,
  formatTimeDisplay,
  toLocalDateInputValue
} from '../../../../shared/utilities/date-time.utils';
import { Room } from '../../../rooms/models/room.model';
import { RoomService } from '../../../rooms/services/room.service';
import { Booking } from '../../models/booking.model';
import { BookingService } from '../../services/booking.service';

@Component({
  selector: 'app-room-schedule',
  standalone: true,
  imports: [
    RouterLink,
    FormsModule,
    LoadingSpinnerComponent,
    ConfirmDialogComponent
  ],
  templateUrl: './room-schedule.component.html'
})
export class RoomScheduleComponent implements OnInit {
  private readonly _route: ActivatedRoute;
  private readonly _roomService: RoomService;
  private readonly _bookingService: BookingService;
  private readonly _destroyRef: DestroyRef;

  private readonly _confirmDialog = viewChild.required(ConfirmDialogComponent);

  private readonly _rooms = signal<readonly Room[]>([]);
  private readonly _selectedRoomId = signal<number>(0);
  private readonly _selectedDate = signal<string>(toLocalDateInputValue());
  private readonly _bookings = signal<readonly Booking[]>([]);
  private readonly _isLoadingBookings = signal<boolean>(true);
  private readonly _scheduleError = signal<string | null>(null);
  private readonly _feedbackSuccess = signal<string | null>(null);
  private readonly _feedbackError = signal<string | null>(null);
  private readonly _pendingCancelBooking = signal<Booking | null>(null);
  private readonly _cancellingBookingId = signal<number | null>(null);

  readonly selectedRoomId = this._selectedRoomId.asReadonly();
  readonly selectedDate = this._selectedDate.asReadonly();
  readonly bookings = this._bookings.asReadonly();
  readonly isLoadingBookings = this._isLoadingBookings.asReadonly();
  readonly scheduleError = this._scheduleError.asReadonly();
  readonly feedbackSuccess = this._feedbackSuccess.asReadonly();
  readonly feedbackError = this._feedbackError.asReadonly();
  readonly cancellingBookingId = this._cancellingBookingId.asReadonly();

  readonly selectedRoom = computed<Room | undefined>(() =>
    this._rooms().find((room) => room.id === this._selectedRoomId())
  );

  readonly readableDate = computed<string>(() => formatReadableDate(this._selectedDate()));

  readonly cancelDialogDetail = computed<string>(() => {
    const booking = this._pendingCancelBooking();
    if (!booking) {
      return '';
    }
    return `${booking.title} · ${this.formatTime(booking.startTime)} – ${this.formatTime(booking.endTime)} (Booked by ${booking.bookedBy})`;
  });

  constructor(
    route: ActivatedRoute,
    roomService: RoomService,
    bookingService: BookingService,
    destroyRef: DestroyRef
  ) {
    this._route = route;
    this._roomService = roomService;
    this._bookingService = bookingService;
    this._destroyRef = destroyRef;
  }

  ngOnInit(): void {
    const navState = history.state as Record<string, unknown> | null;
    if (navState && typeof navState['bookingSuccess'] === 'string') {
      this._feedbackSuccess.set(navState['bookingSuccess']);
    }

    const queryDate = this._route.snapshot.queryParamMap.get('date');
    if (queryDate && /^\d{4}-\d{2}-\d{2}$/.test(queryDate)) {
      this._selectedDate.set(queryDate);
    }

    this.loadRooms();

    this._route.paramMap
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe((params) => {
        const parsedId = Number(params.get('id'));
        if (!Number.isNaN(parsedId) && parsedId > 0) {
          this._selectedRoomId.set(parsedId);
          this.loadBookings();
        } else {
          this._scheduleError.set('Invalid room identifier.');
          this._isLoadingBookings.set(false);
        }
      });
  }

  loadRooms(): void {
    this._roomService
      .getAllRooms()
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (rooms) => {
          this._rooms.set(rooms);
        }
      });
  }

  loadBookings(): void {
    const roomId = this._selectedRoomId();
    const date = this._selectedDate();

    if (roomId <= 0 || !date) {
      return;
    }

    this._isLoadingBookings.set(true);
    this._scheduleError.set(null);

    this._roomService
      .getRoomBookings(roomId, date)
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (bookings) => {
          this._bookings.set(bookings);
          this._isLoadingBookings.set(false);
        },
        error: (error: NormalizedApiError) => {
          this._bookings.set([]);
          this._scheduleError.set(
            error.message || 'Unable to load bookings for the selected date.'
          );
          this._isLoadingBookings.set(false);
        }
      });
  }

  onDateChange(newDate: string): void {
    if (newDate && newDate !== this._selectedDate()) {
      this._selectedDate.set(newDate);
      this.clearFeedback();
      this.loadBookings();
    }
  }

  shiftDate(days: number): void {
    const nextDate = addDaysToDateInput(this._selectedDate(), days);
    this.onDateChange(nextDate);
  }

  goToToday(): void {
    this.onDateChange(toLocalDateInputValue());
  }

  promptCancelBooking(booking: Booking): void {
    this._pendingCancelBooking.set(booking);
    this._confirmDialog().open();
  }

  onCancelDialogConfirmed(): void {
    const booking = this._pendingCancelBooking();
    if (!booking) {
      return;
    }

    this._cancellingBookingId.set(booking.id);
    this.clearFeedback();

    this._bookingService
      .cancelBooking(booking.id)
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: () => {
          this._cancellingBookingId.set(null);
          this._pendingCancelBooking.set(null);
          this._feedbackSuccess.set(`Booking "${booking.title}" has been cancelled.`);
          this.loadBookings();
        },
        error: (error: NormalizedApiError) => {
          this._cancellingBookingId.set(null);
          this._pendingCancelBooking.set(null);
          this._feedbackError.set(error.message || 'Unable to cancel the booking.');
          this.loadBookings();
        }
      });
  }

  onCancelDialogDismissed(): void {
    this._pendingCancelBooking.set(null);
  }

  clearFeedback(): void {
    this._feedbackSuccess.set(null);
    this._feedbackError.set(null);
  }

  formatTime(isoDateTime: string): string {
    return formatTimeDisplay(isoDateTime);
  }

  formatDuration(startIso: string, endIso: string): string {
    return formatDurationBadge(startIso, endIso);
  }
}
