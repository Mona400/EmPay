import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { describeHttpError } from '../../../core/errors/http-error';
import { EmployeeInput, EmployeeStatus } from '../../../core/models/employee.models';
import { EmployeeApiService } from '../../../core/services/employee-api.service';
import { todayIso } from '../../../core/utils/dates';
import { AlertComponent } from '../../../shared/alert/alert.component';
import { IconComponent } from '../../../shared/icon/icon.component';

function notInFuture(control: AbstractControl): ValidationErrors | null {
  const value = control.value as string;
  return value && value > todayIso() ? { future: true } : null;
}

function atMostTwoDecimals(control: AbstractControl): ValidationErrors | null {
  return /\.\d{3,}/.test(String(control.value ?? '')) ? { decimals: true } : null;
}

const ERROR_MESSAGES: [error: string, message: string][] = [
  ['required', 'This field is required.'],
  ['email', 'Enter a valid email address.'],
  ['maxlength', 'This text is too long.'],
  ['min', 'This amount is too small.'],
  ['decimals', 'Use at most 2 decimal places.'],
  ['future', 'Hire date cannot be in the future.']
];

@Component({
  selector: 'app-employee-form',
  imports: [AlertComponent, IconComponent, ReactiveFormsModule, RouterLink],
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
    baseSalary: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01), atMostTwoDecimals]),
    monthlyAllowances: new FormControl<number | null>(0, [Validators.required, Validators.min(0), atMostTwoDecimals]),
    otherDeductions: new FormControl<number | null>(0, [Validators.required, Validators.min(0), atMostTwoDecimals]),
    status: new FormControl<EmployeeStatus>('Active', { nonNullable: true, validators: [Validators.required] })
  });

  readonly isEdit = computed(() => this.id() !== undefined);
  readonly today = todayIso();
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly departments = signal<string[]>([]);
  readonly formError = signal<string | null>(null);
  readonly serverErrors = signal<Record<string, string>>({});

  ngOnInit(): void {
    this.api.departments().subscribe({
      next: (names) => this.departments.set(names),
      error: () => this.departments.set([])
    });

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
      ...raw,
      baseSalary: Number(raw.baseSalary),
      monthlyAllowances: Number(raw.monthlyAllowances),
      otherDeductions: Number(raw.otherDeductions)
    };

    const id = this.id();
    const request = id ? this.api.update(id, body) : this.api.create(body);

    this.saving.set(true);
    request.subscribe({
      next: () => void this.router.navigate(['/employees']),
      error: (error) => {
        const info = describeHttpError(error);
        this.serverErrors.set(info.fields);
        this.formError.set(info.message);
        this.saving.set(false);
      }
    });
  }

  /** Message from the server first, then the first failed rule of the form. */
  fieldError(name: string): string | null {
    const serverMessage = this.serverErrors()[name];
    if (serverMessage) {
      return serverMessage;
    }

    const control = this.form.get(name);
    if (!control?.touched || !control.errors) {
      return null;
    }

    const failed = ERROR_MESSAGES.find(([error]) => control.hasError(error));
    return failed ? failed[1] : 'This value is not valid.';
  }
}
