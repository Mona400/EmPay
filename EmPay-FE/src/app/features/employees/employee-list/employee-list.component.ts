import { DecimalPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { describeHttpError } from '../../../core/errors/http-error';
import { Employee } from '../../../core/models/employee.models';
import { EmployeeApiService } from '../../../core/services/employee-api.service';
import { AlertComponent } from '../../../shared/alert/alert.component';

const PAGE_SIZE = 10;

@Component({
  selector: 'app-employee-list',
  imports: [DecimalPipe, FormsModule, RouterLink, AlertComponent],
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.scss'
})
export class EmployeeListComponent implements OnInit {
  private readonly api = inject(EmployeeApiService);

  readonly items = signal<Employee[]>([]);
  readonly page = signal(1);
  readonly totalPages = signal(0);
  readonly search = signal('');
  readonly department = signal('');
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly pendingDelete = signal<Employee | null>(null);

  ngOnInit(): void {
    this.load();
  }

  applyFilters(): void {
    this.page.set(1);
    this.load();
  }

  goToPage(page: number): void {
    this.page.set(page);
    this.load();
  }

  askDelete(employee: Employee): void {
    this.pendingDelete.set(employee);
  }

  cancelDelete(): void {
    this.pendingDelete.set(null);
  }

  confirmDelete(): void {
    const target = this.pendingDelete();
    if (!target) {
      return;
    }
    this.pendingDelete.set(null);
    this.api.delete(target.id).subscribe({
      next: () => this.load(),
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
