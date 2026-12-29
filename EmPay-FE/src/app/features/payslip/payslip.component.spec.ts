import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { PayslipComponent } from './payslip.component';

describe('PayslipComponent', () => {
  function create() {
    TestBed.configureTestingModule({
      imports: [PayslipComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    });
    const fixture = TestBed.createComponent(PayslipComponent);
    fixture.componentRef.setInput('id', 'employee-1');
    fixture.detectChanges();
    const request = TestBed.inject(HttpTestingController).expectOne((r) => r.url.endsWith('/employees/employee-1/payslip'));
    return { fixture, request, text: () => (fixture.nativeElement as HTMLElement).textContent ?? '' };
  }

  it('shows every deduction, including types it does not know', () => {
    const { fixture, request, text } = create();
    request.flush({
      employeeId: 'employee-1', employeeName: 'Omar Hassan', period: '2026-03',
      baseSalary: 1000, allowances: 0, grossPay: 1000,
      deductions: [{ code: 'income_tax', name: 'Income tax', amount: 100 }, { code: 'new_type', name: 'Union fee', amount: 5 }],
      totalDeductions: 105, netPay: 895
    });
    fixture.detectChanges();

    expect(text()).toContain('Income tax');
    expect(text()).toContain('Union fee');
    expect(text()).toContain('895.00');
  });

  it('shows the message from the API when there is no payslip', () => {
    const { fixture, request, text } = create();
    request.flush({ detail: 'Payslips are only generated for active employees.' }, { status: 409, statusText: 'Conflict' });
    fixture.detectChanges();

    expect(text()).toContain('Payslips are only generated for active employees.');
  });
});
