import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Dashboard, Payslip } from '../models/payroll.models';

@Injectable({ providedIn: 'root' })
export class PayrollApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/v1`;

  getPayslip(employeeId: string, month: string): Observable<Payslip> {
    return this.http.get<Payslip>(`${this.baseUrl}/employees/${employeeId}/payslip`, { params: { month } });
  }

  getDashboard(month: string): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${this.baseUrl}/dashboard`, { params: { month } });
  }
}
