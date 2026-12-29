import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { describeHttpError } from '../../../core/errors/http-error';
import { Payslip } from '../../../core/models/employee.models';
import { PayrollApiService } from '../../../core/services/payroll-api.service';
import { AlertComponent } from '../../../shared/alert/alert.component';

function currentMonthIso(): string {
  const now = new Date();
  return `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}`;
}

@Component({
  selector: 'app-employee-payslip',
  imports: [DecimalPipe, FormsModule, RouterLink, AlertComponent],
  templateUrl: './employee-payslip.component.html',
  styleUrl: './employee-payslip.component.scss'
})
export class EmployeePayslipComponent implements OnInit {
  readonly id = input.required<string>();

  private readonly payroll = inject(PayrollApiService);

  readonly month = signal(currentMonthIso());
  readonly payslip = signal<Payslip | null>(null);
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.show();
  }

  show(): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.payroll.getPayslip(this.id(), this.month()).subscribe({
      next: (slip) => {
        this.payslip.set(slip);
        this.loading.set(false);
      },
      error: (error) => {
        this.payslip.set(null);
        this.errorMessage.set(describeHttpError(error).message);
        this.loading.set(false);
      }
    });
  }
}
