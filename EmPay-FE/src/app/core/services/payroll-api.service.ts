import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Payslip } from '../models/employee.models';

@Injectable({ providedIn: 'root' })
export class PayrollApiService {
  private readonly http = inject(HttpClient);

  getPayslip(employeeId: string, month: string): Observable<Payslip> {
    const params = new HttpParams().set('month', month);
    return this.http.get<Payslip>(`${environment.apiUrl}/api/v1/employees/${employeeId}/payslip`, { params });
  }
}
