import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import {
  isApiErrorResponseDto,
  isValidationProblemDetailsDto,
  NormalizedApiError
} from '../../shared/models/api-error.model';

export const apiErrorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: unknown) => {
      const normalized = normalizeHttpError(error);
      return throwError(() => normalized);
    })
  );
};

function normalizeHttpError(error: unknown): NormalizedApiError {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0) {
      const networkMessage =
        'Unable to reach the booking server. Please verify that the backend API is running.';
      return {
        statusCode: 0,
        message: networkMessage,
        errors: [networkMessage],
        isConflict: false,
        isNotFound: false,
        isValidation: false
      };
    }

    const payload: unknown =
      typeof error.error === 'string' ? tryParseJson(error.error) : error.error;

    if (isApiErrorResponseDto(payload)) {
      const detailErrors =
        Array.isArray(payload.errors) && payload.errors.length > 0
          ? payload.errors.filter((item): item is string => typeof item === 'string' && item.trim().length > 0)
          : [payload.message];

      return {
        statusCode: error.status,
        message: detailErrors.length === 1 ? detailErrors[0] : payload.message,
        errors: detailErrors.length > 0 ? detailErrors : [payload.message],
        isConflict: error.status === 409,
        isNotFound: error.status === 404,
        isValidation: error.status === 400
      };
    }

    if (isValidationProblemDetailsDto(payload)) {
      const fieldErrors = extractValidationDictionaryErrors(payload.errors);
      const primaryMessage =
        fieldErrors.length === 1
          ? fieldErrors[0]
          : payload.detail || payload.title || 'One or more validation errors occurred.';

      const allErrors = fieldErrors.length > 0 ? fieldErrors : [primaryMessage];

      return {
        statusCode: error.status,
        message: primaryMessage,
        errors: allErrors,
        isConflict: error.status === 409,
        isNotFound: error.status === 404,
        isValidation: error.status === 400
      };
    }

    if (typeof payload === 'string' && payload.trim().length > 0) {
      const trimmed = payload.trim();
      return {
        statusCode: error.status,
        message: trimmed,
        errors: [trimmed],
        isConflict: error.status === 409,
        isNotFound: error.status === 404,
        isValidation: error.status === 400
      };
    }

    const fallbackMessage =
      error.status === 409
        ? 'The selected room already has a booking during the requested time slot.'
        : 'An unexpected error occurred while communicating with the server.';

    return {
      statusCode: error.status,
      message: fallbackMessage,
      errors: [fallbackMessage],
      isConflict: error.status === 409,
      isNotFound: error.status === 404,
      isValidation: error.status === 400
    };
  }

  const genericMessage = 'An unexpected client error occurred.';
  return {
    statusCode: -1,
    message: genericMessage,
    errors: [genericMessage],
    isConflict: false,
    isNotFound: false,
    isValidation: false
  };
}

function extractValidationDictionaryErrors(
  errorsMap: Readonly<Record<string, readonly string[]>> | undefined
): readonly string[] {
  if (!errorsMap) {
    return [];
  }

  const collected: string[] = [];

  for (const messages of Object.values(errorsMap)) {
    if (Array.isArray(messages)) {
      for (const msg of messages) {
        if (typeof msg === 'string' && msg.trim().length > 0 && !collected.includes(msg)) {
          collected.push(msg);
        }
      }
    }
  }

  return collected;
}

function tryParseJson(raw: string): unknown {
  try {
    return JSON.parse(raw) as unknown;
  } catch {
    return raw;
  }
}
