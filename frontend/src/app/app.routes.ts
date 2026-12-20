import { Routes } from '@angular/router';
import { BookingFormComponent } from './features/bookings/components/booking-form/booking-form.component';
import { RoomScheduleComponent } from './features/bookings/components/room-schedule/room-schedule.component';
import { AvailableRoomsComponent } from './features/rooms/components/available-rooms/available-rooms.component';
import { RoomsDashboardComponent } from './features/rooms/components/rooms-dashboard/rooms-dashboard.component';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'rooms'
  },
  {
    path: 'rooms',
    component: RoomsDashboardComponent,
    title: 'Meeting Rooms | Digital Hub'
  },
  {
    path: 'rooms/available',
    component: AvailableRoomsComponent,
    title: 'Find Available Rooms | Digital Hub'
  },
  {
    path: 'rooms/:id',
    component: RoomScheduleComponent,
    title: 'Room Schedule | Digital Hub'
  },
  {
    path: 'rooms/:id/book',
    component: BookingFormComponent,
    title: 'Create Booking | Digital Hub'
  },
  {
    path: '**',
    redirectTo: 'rooms'
  }
];
