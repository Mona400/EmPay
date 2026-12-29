import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { describeHttpError } from '../../core/errors/http-error';
import { Payslip } from '../../core/models/payroll.models';
import { AuthService } from '../../core/services/auth.service';
import { PayrollApiService } from '../../core/services/payroll-api.service';
import { currentMonthIso } from '../../core/utils/dates';
import { AlertComponent } from '../../shared/alert/alert.component';
import { IconComponent } from '../../shared/icon/icon.component';
import { LogoComponent } from '../../shared/logo/logo.component';

/** HR opens it for any employee (/employees/:id/payslip). Employees see their own (/my-payslip). */
@Component({
  selector: 'app-payslip',
  imports: [AlertComponent, DecimalPipe, IconComponent, LogoComponent, RouterLink],
  templateUrl: './payslip.component.html',
  styleUrl: './payslip.component.scss'
})
export class PayslipComponent implements OnInit {
  readonly id = input<string>();

  private readonly payroll = inject(PayrollApiService);
  protected readonly auth = inject(AuthService);

  protected readonly maxMonth = currentMonthIso();
  protected readonly month = signal(currentMonthIso());
  protected readonly payslip = signal<Payslip | null>(null);
  protected readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  protected changeMonth(month: string): void {
    if (month) {
      this.month.set(month);
      this.load();
    }
  }

  protected print(): void {
    window.print();
  }

  private load(): void {
    const employeeId = this.id() ?? this.auth.session()?.employeeId;
    if (!employeeId) {
      return;
    }

    this.errorMessage.set(null);
    this.payroll.getPayslip(employeeId, this.month()).subscribe({
      next: (payslip) => this.payslip.set(payslip),
      error: (error) => {
        this.payslip.set(null);
        this.errorMessage.set(describeHttpError(error).message);
      }
    });
  }
}
