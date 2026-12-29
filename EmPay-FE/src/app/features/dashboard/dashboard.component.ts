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
import { BarChartComponent } from '../../shared/charts/bar-chart.component';
import { DonutChartComponent, DonutSlice } from '../../shared/charts/donut-chart.component';
import { IconComponent, IconName } from '../../shared/icon/icon.component';

interface Card {
  label: string;
  icon: IconName;
  color: string;
  value: number;
}

const NET_COLOR = 'var(--brand)';
const DEDUCTION_COLORS = ['var(--info)', 'var(--warn)', 'var(--bad)', '#0ea5e9', '#64748b'];

@Component({
  selector: 'app-dashboard',
  imports: [
    AlertComponent, BarChartComponent, DatePipe, DecimalPipe, DonutChartComponent, IconComponent, RouterLink
  ],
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

  protected readonly slices = computed<DonutSlice[]>(() => {
    const data = this.data();
    if (!data) {
      return [];
    }
    return [
      { label: 'Net pay', value: data.netPay, color: NET_COLOR },
      ...data.deductions.map((line, index) => ({
        label: line.name,
        value: line.amount,
        color: DEDUCTION_COLORS[index % DEDUCTION_COLORS.length]
      }))
    ];
  });

  protected readonly departments = computed(() =>
    (this.data()?.departments ?? []).map((item) => ({ label: item.department, value: item.netPay })));

  protected readonly hires = computed(() =>
    (this.data()?.hiresPerYear ?? []).map((item) => ({ label: String(item.year), value: item.count })));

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
