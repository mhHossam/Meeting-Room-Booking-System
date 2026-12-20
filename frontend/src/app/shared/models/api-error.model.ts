export interface ApiErrorResponseDto {
  readonly statusCode?: number;
  readonly message: string;
  readonly errors?: readonly string[] | null;
}

export interface ValidationProblemDetailsDto {
  readonly type?: string;
  readonly title?: string;
  readonly status?: number;
  readonly detail?: string;
  readonly errors?: Readonly<Record<string, readonly string[]>>;
}

export interface NormalizedApiError {
  readonly statusCode: number;
  readonly message: string;
  readonly errors: readonly string[];
  readonly isConflict: boolean;
  readonly isNotFound: boolean;
  readonly isValidation: boolean;
}

export function isApiErrorResponseDto(value: unknown): value is ApiErrorResponseDto {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const record = value as Record<string, unknown>;
  return typeof record['message'] === 'string' && record['message'].trim().length > 0;
}

export function isValidationProblemDetailsDto(
  value: unknown
): value is ValidationProblemDetailsDto {
  if (typeof value !== 'object' || value === null) {
    return false;
  }

  const record = value as Record<string, unknown>;
  return (
    typeof record['title'] === 'string' ||
    typeof record['detail'] === 'string' ||
    (typeof record['errors'] === 'object' && record['errors'] !== null && !Array.isArray(record['errors']))
  );
}
