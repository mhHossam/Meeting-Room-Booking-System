import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_ENDPOINTS } from '../../../core/constants/api-endpoints.constants';
import { Booking } from '../../bookings/models/booking.model';
import { Room } from '../models/room.model';

@Injectable({ providedIn: 'root' })
export class RoomService {
  private readonly _httpClient: HttpClient;

  constructor(httpClient: HttpClient) {
    this._httpClient = httpClient;
  }

  getAllRooms(): Observable<readonly Room[]> {
    return this._httpClient.get<readonly Room[]>(API_ENDPOINTS.rooms.base);
  }

  getRoomBookings(roomId: number, date: string): Observable<readonly Booking[]> {
    const params = new HttpParams().set('date', date);
    return this._httpClient.get<readonly Booking[]>(API_ENDPOINTS.rooms.bookings(roomId), {
      params
    });
  }
}
