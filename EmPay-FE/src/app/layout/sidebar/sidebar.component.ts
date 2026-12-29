import { Component, computed, inject, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { initials } from '../../core/utils/initials';
import { IconComponent, IconName } from '../../shared/icon/icon.component';
import { LogoComponent } from '../../shared/logo/logo.component';

interface MenuItem {
  url: string;
  label: string;
  icon: IconName;
}

const HR_MENU: MenuItem[] = [
  { url: '/dashboard', label: 'Dashboard', icon: 'dashboard' },
  { url: '/employees', label: 'Employees', icon: 'people' }
];
const EMPLOYEE_MENU: MenuItem[] = [{ url: '/my-payslip', label: 'My payslip', icon: 'slip' }];

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, IconComponent, LogoComponent],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss',
  host: { '[class.narrow]': 'narrow()' }
})
export class SidebarComponent {
  readonly narrow = input(false);
  readonly navigated = output<void>();

  protected readonly auth = inject(AuthService);
  protected readonly menu = computed(() => (this.auth.isHr() ? HR_MENU : EMPLOYEE_MENU));
  protected readonly initials = computed(() => initials(this.auth.session()?.displayName ?? ''));
}
