import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from '../models/employee.models';

export interface ApiErrorInfo {
  message: string;
  fields: Record<string, string>;
}

export function describeHttpError(error: unknown): ApiErrorInfo {
  if (!(error instanceof HttpErrorResponse)) {
    return { message: 'Something went wrong. Please try again.', fields: {} };
  }

  if (error.status === 0) {
    return { message: 'Cannot reach the server. Check that the API is running.', fields: {} };
  }

  const problem = error.error as ProblemDetails | null;
  const fields: Record<string, string> = {};
  for (const [field, messages] of Object.entries(problem?.errors ?? {})) {
    if (messages.length > 0) {
      fields[field] = messages[0];
    }
  }

  return {
    message: problem?.detail ?? problem?.title ?? `Request failed (${error.status}).`,
    fields
  };
}
