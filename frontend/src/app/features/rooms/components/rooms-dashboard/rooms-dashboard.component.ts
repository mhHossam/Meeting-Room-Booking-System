import { Component, DestroyRef, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { BOOKING_RULES } from '../../../../core/constants/booking-rules.constants';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { NormalizedApiError } from '../../../../shared/models/api-error.model';
import { Room } from '../../models/room.model';
import { RoomService } from '../../services/room.service';

@Component({
  selector: 'app-rooms-dashboard',
  standalone: true,
  imports: [RouterLink, LoadingSpinnerComponent, EmptyStateComponent],
  templateUrl: './rooms-dashboard.component.html'
})
export class RoomsDashboardComponent implements OnInit {
  private readonly _roomService: RoomService;
  private readonly _destroyRef: DestroyRef;

  private readonly _rooms = signal<readonly Room[]>([]);
  private readonly _isLoading = signal<boolean>(true);
  private readonly _errorMessage = signal<string | null>(null);

  readonly rooms = this._rooms.asReadonly();
  readonly isLoading = this._isLoading.asReadonly();
  readonly errorMessage = this._errorMessage.asReadonly();
  readonly bookingRules = BOOKING_RULES;

  constructor(roomService: RoomService, destroyRef: DestroyRef) {
    this._roomService = roomService;
    this._destroyRef = destroyRef;
  }

  ngOnInit(): void {
    this.loadRooms();
  }

  loadRooms(): void {
    this._isLoading.set(true);
    this._errorMessage.set(null);

    this._roomService
      .getAllRooms()
      .pipe(takeUntilDestroyed(this._destroyRef))
      .subscribe({
        next: (rooms) => {
          this._rooms.set(rooms);
          this._isLoading.set(false);
        },
        error: (error: NormalizedApiError) => {
          this._errorMessage.set(
            error.message || 'Unable to load meeting rooms. Please try again.'
          );
          this._isLoading.set(false);
        }
      });
  }
}
