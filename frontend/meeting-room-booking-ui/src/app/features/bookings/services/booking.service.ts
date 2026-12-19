import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_ENDPOINTS } from '../../../core/constants/api-endpoints.constants';
import { Booking, CreateBookingRequest } from '../models/booking.model';

@Injectable({ providedIn: 'root' })
export class BookingService {
  private readonly _httpClient: HttpClient;

  constructor(httpClient: HttpClient) {
    this._httpClient = httpClient;
  }

  createBooking(request: CreateBookingRequest): Observable<Booking> {
    return this._httpClient.post<Booking>(API_ENDPOINTS.bookings.base, request);
  }

  cancelBooking(bookingId: number): Observable<void> {
    return this._httpClient.delete<void>(API_ENDPOINTS.bookings.byId(bookingId));
  }
}
