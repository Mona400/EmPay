import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Employee, EmployeeInput, EmployeeListParams, PagedResult } from '../models/employee.models';

@Injectable({ providedIn: 'root' })
export class EmployeeApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/v1/employees`;

  list(params: EmployeeListParams): Observable<PagedResult<Employee>> {
    let httpParams = new HttpParams()
      .set('page', params.page)
      .set('pageSize', params.pageSize);
    if (params.search.trim()) {
      httpParams = httpParams.set('search', params.search.trim());
    }
    if (params.department.trim()) {
      httpParams = httpParams.set('department', params.department.trim());
    }
    return this.http.get<PagedResult<Employee>>(this.baseUrl, { params: httpParams });
  }

  departments(): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/departments`);
  }

  get(id: string): Observable<Employee> {
    return this.http.get<Employee>(`${this.baseUrl}/${id}`);
  }

  create(input: EmployeeInput): Observable<Employee> {
    return this.http.post<Employee>(this.baseUrl, input);
  }

  update(id: string, input: EmployeeInput): Observable<Employee> {
    return this.http.put<Employee>(`${this.baseUrl}/${id}`, input);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
