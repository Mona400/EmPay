import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { describeHttpError } from '../../core/errors/http-error';
import { Dashboard } from '../../core/models/payroll.models';
import { AuthService } from '../../core/services/auth.service';
import { PayrollApiService } from '../../core/services/payroll-api.service';
import { currentMonthIso } from '../../core/utils/dates';
import { initials } from '../../core/utils/initials';
import { AlertComponent } from '../../shared/alert/alert.component';
import { IconComponent, IconName } from '../../shared/icon/icon.component';

interface Card {
  label: string;
  icon: IconName;
  color: string;
  value: number;
}

@Component({
  selector: 'app-dashboard',
  imports: [AlertComponent, DatePipe, DecimalPipe, IconComponent, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly payroll = inject(PayrollApiService);
  protected readonly session = inject(AuthService).session;

  protected readonly initials = initials;
  protected readonly maxMonth = currentMonthIso();
  protected readonly month = signal(currentMonthIso());
  protected readonly data = signal<Dashboard | null>(null);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly cards = computed<Card[]>(() => {
    const data = this.data();
    if (!data) {
      return [];
    }
    return [
      { label: 'Total employees', icon: 'people', color: 'var(--info)', value: data.totalEmployees },
      { label: 'Active', icon: 'personOn', color: 'var(--brand)', value: data.activeEmployees },
      { label: 'Inactive', icon: 'personOff', color: 'var(--ink-soft)', value: data.inactiveEmployees },
      { label: 'Payslips to review', icon: 'alert', color: 'var(--bad)', value: data.payslipsToReview },
      { label: 'Gross pay', icon: 'money', color: 'var(--warn)', value: data.grossPay },
      { label: 'Net pay', icon: 'slip', color: 'var(--brand)', value: data.netPay }
    ];
  });

  ngOnInit(): void {
    this.load();
  }

  protected changeMonth(month: string): void {
    if (month) {
      this.month.set(month);
      this.load();
    }
  }

  private load(): void {
    this.errorMessage.set(null);
    this.payroll.getDashboard(this.month()).subscribe({
      next: (data) => this.data.set(data),
      error: (error) => this.errorMessage.set(describeHttpError(error).message)
    });
  }
}
