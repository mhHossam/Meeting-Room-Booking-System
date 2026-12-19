export interface Booking {
  readonly id: number;
  readonly roomId: number;
  readonly roomName: string;
  readonly title: string;
  readonly bookedBy: string;
  readonly startTime: string;
  readonly endTime: string;
  readonly createdAt: string;
}

export interface CreateBookingRequest {
  readonly roomId: number;
  readonly title: string;
  readonly bookedBy: string;
  readonly startTime: string;
  readonly endTime: string;
}
