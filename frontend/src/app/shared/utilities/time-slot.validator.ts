import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { BOOKING_RULES } from '../../core/constants/booking-rules.constants';
import { combineDateAndTimeToIso } from './date-time.utils';

function parseTimeToMinutes(timeValue: string): number | null {
  const parts = timeValue.split(':').map(Number);
  if (parts.length < 2 || Number.isNaN(parts[0]) || Number.isNaN(parts[1])) {
    return null;
  }
  return parts[0] * 60 + parts[1];
}

export function getDefaultTimeSlot(): { startTime: string; endTime: string } {
  const nextHour = new Date().getHours() + 1;

  if (nextHour >= 8 && nextHour <= 19) {
    return {
      startTime: `${String(nextHour).padStart(2, '0')}:00`,
      endTime: `${String(nextHour + 1).padStart(2, '0')}:00`
    };
  }

  return { startTime: '09:00', endTime: '10:00' };
}

export function createTimeSlotValidator(getDate: () => string): ValidatorFn {
  const workStartMinutes = parseTimeToMinutes(BOOKING_RULES.workingDayStart) ?? 480;
  const workEndMinutes = parseTimeToMinutes(BOOKING_RULES.workingDayEnd) ?? 1200;
  const maxDurationMinutes = BOOKING_RULES.maxDurationHours * 60;

  return (group: AbstractControl): ValidationErrors | null => {
    const dateValue = getDate();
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
