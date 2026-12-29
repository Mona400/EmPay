import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { describeHttpError } from '../../../core/errors/http-error';
import { EmployeeInput, EmployeeStatus } from '../../../core/models/employee.models';
import { EmployeeApiService } from '../../../core/services/employee-api.service';
import { AlertComponent } from '../../../shared/alert/alert.component';

function todayIso(): string {
  const now = new Date();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${now.getFullYear()}-${month}-${day}`;
}

function notInFuture(control: AbstractControl): ValidationErrors | null {
  const value = control.value as string;
  return value && value > todayIso() ? { future: true } : null;
}

@Component({
  selector: 'app-employee-form',
  imports: [ReactiveFormsModule, RouterLink, AlertComponent],
  templateUrl: './employee-form.component.html',
  styleUrl: './employee-form.component.scss'
})
export class EmployeeFormComponent implements OnInit {
  readonly id = input<string>();

  private readonly api = inject(EmployeeApiService);
  private readonly router = inject(Router);

  readonly form = new FormGroup({
    fullName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email, Validators.maxLength(254)]
    }),
    jobTitle: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    department: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    hireDate: new FormControl('', { nonNullable: true, validators: [Validators.required, notInFuture] }),
    baseSalary: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)]),
    monthlyAllowances: new FormControl<number | null>(0, [Validators.required, Validators.min(0)]),
    status: new FormControl<EmployeeStatus>('Active', { nonNullable: true, validators: [Validators.required] })
  });

  readonly isEdit = computed(() => this.id() !== undefined);
  readonly today = todayIso();
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly formError = signal<string | null>(null);
  readonly serverErrors = signal<Record<string, string>>({});

  ngOnInit(): void {
    const id = this.id();
    if (!id) {
      return;
    }

    this.loading.set(true);
    this.api.get(id).subscribe({
      next: (employee) => {
        this.form.patchValue(employee);
        this.loading.set(false);
      },
      error: (error) => {
        this.formError.set(describeHttpError(error).message);
        this.loading.set(false);
      }
    });
  }

  submit(): void {
    this.formError.set(null);
    this.serverErrors.set({});

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    const body: EmployeeInput = {
      fullName: raw.fullName,
      email: raw.email,
      jobTitle: raw.jobTitle,
      department: raw.department,
      hireDate: raw.hireDate,
      baseSalary: Number(raw.baseSalary),
      monthlyAllowances: Number(raw.monthlyAllowances ?? 0),
      status: raw.status
    };

    const id = this.id();
    const request = id ? this.api.update(id, body) : this.api.create(body);

    this.saving.set(true);
    request.subscribe({
      next: () => this.router.navigate(['/employees']),
      error: (error) => {
        const info = describeHttpError(error);
        this.serverErrors.set(info.fields);
        this.formError.set(info.message);
        this.saving.set(false);
      }
    });
  }

  fieldError(name: string): string | null {
    const serverMessage = this.serverErrors()[name];
    if (serverMessage) {
      return serverMessage;
    }

    const control = this.form.get(name);
    if (!control?.touched || !control.errors) {
      return null;
    }

    const errors = control.errors;
    if (errors['required']) return 'This field is required.';
    if (errors['email']) return 'Enter a valid email address.';
    if (errors['maxlength']) return `Must be ${errors['maxlength'].requiredLength} characters or fewer.`;
    if (errors['min']) return `Must be at least ${errors['min'].min}.`;
    if (errors['future']) return 'Hire date cannot be in the future.';
    return 'Invalid value.';
  }
}
