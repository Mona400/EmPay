import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { describeHttpError } from '../../core/errors/http-error';
import { AuthService } from '../../core/services/auth.service';
import { AlertComponent } from '../../shared/alert/alert.component';
import { IconComponent } from '../../shared/icon/icon.component';
import { LogoComponent } from '../../shared/logo/logo.component';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, AlertComponent, IconComponent, LogoComponent],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly points = [
    'Manage every employee in one place',
    'Payslips with clear tax and insurance',
    'Monthly totals at a glance'
  ];
  protected readonly busy = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly fieldErrors = signal<Record<string, string>>({});

  protected readonly form = new FormGroup({
    email: new FormControl('', { nonNullable: true }),
    password: new FormControl('', { nonNullable: true })
  });

  protected submit(): void {
    this.busy.set(true);
    this.errorMessage.set(null);
    this.fieldErrors.set({});

    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => void this.router.navigateByUrl(this.auth.homeUrl()),
      error: (error) => {
        const info = describeHttpError(error);
        this.errorMessage.set(info.message);
        this.fieldErrors.set(info.fields);
        this.busy.set(false);
      }
    });
  }
}
