import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { describeHttpError } from '../../../core/errors/http-error';
import { Employee } from '../../../core/models/employee.models';
import { EmployeeApiService } from '../../../core/services/employee-api.service';
import { initials } from '../../../core/utils/initials';
import { AlertComponent } from '../../../shared/alert/alert.component';
import { IconComponent } from '../../../shared/icon/icon.component';

const PAGE_SIZE = 8;

@Component({
  selector: 'app-employee-list',
  imports: [AlertComponent, DecimalPipe, FormsModule, IconComponent, RouterLink],
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.scss',
  host: { '(document:keydown.escape)': 'pendingDelete.set(null)' }
})
export class EmployeeListComponent implements OnInit {
  private readonly api = inject(EmployeeApiService);

  protected readonly initials = initials;
  protected readonly items = signal<Employee[]>([]);
  protected readonly departments = signal<string[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly page = signal(1);
  protected readonly totalPages = signal(0);
  protected readonly search = signal('');
  protected readonly department = signal('');
  protected readonly loading = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly pendingDelete = signal<Employee | null>(null);

  ngOnInit(): void {
    this.load();
    this.api.departments().subscribe({
      next: (names) => this.departments.set(names),
      error: () => this.departments.set([])
    });
  }

  protected applyFilters(): void {
    this.goToPage(1);
  }

  protected filterByDepartment(name: string): void {
    this.department.set(name);
    this.applyFilters();
  }

  protected goToPage(page: number): void {
    this.page.set(page);
    this.load();
  }

  protected confirmDelete(employee: Employee): void {
    this.pendingDelete.set(null);
    this.api.delete(employee.id).subscribe({
      next: () => {
        const wasLastOnPage = this.items().length === 1 && this.page() > 1;
        this.goToPage(wasLastOnPage ? this.page() - 1 : this.page());
      },
      error: (error) => this.errorMessage.set(describeHttpError(error).message)
    });
  }

  private load(): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.api.list({
      page: this.page(),
      pageSize: PAGE_SIZE,
      search: this.search(),
      department: this.department()
    }).subscribe({
      next: (result) => {
        this.items.set(result.items);
        this.totalCount.set(result.totalCount);
        this.totalPages.set(result.totalPages);
        this.loading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeHttpError(error).message);
        this.loading.set(false);
      }
    });
  }
}
