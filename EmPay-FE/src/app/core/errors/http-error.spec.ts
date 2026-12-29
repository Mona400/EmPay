import { HttpErrorResponse } from '@angular/common/http';
import { describeHttpError } from './http-error';

describe('describeHttpError', () => {
  it('shows the API message and the first message of each field', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { detail: 'One or more fields are invalid.', errors: { email: ['Email is required.', 'Second'] } }
    });

    expect(describeHttpError(error)).toEqual({
      message: 'One or more fields are invalid.',
      fields: { email: 'Email is required.' }
    });
  });

  it('explains when the API is not running', () => {
    expect(describeHttpError(new HttpErrorResponse({ status: 0 })).message).toContain('Cannot reach the server');
  });
});
