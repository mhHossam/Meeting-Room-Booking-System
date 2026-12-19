export interface Room {
  readonly id: number;
  readonly name: string;
  readonly capacity: number;
  readonly floor: number;
}

export interface AvailableRoomsQuery {
  readonly startTime: string;
  readonly endTime: string;
  readonly minCapacity: number;
}
