import { environment } from '../../../environments/environment';

const API_BASE_URL = `${environment.apiBaseUrl}/api`;

export const API_ENDPOINTS = {
  rooms: {
    base: `${API_BASE_URL}/rooms`,
    available: `${API_BASE_URL}/rooms/available`,
    bookings: (roomId: number): string => `${API_BASE_URL}/rooms/${roomId}/bookings`
  },
  bookings: {
    base: `${API_BASE_URL}/bookings`,
    byId: (bookingId: number): string => `${API_BASE_URL}/bookings/${bookingId}`
  }
} as const;
