import { Component, computed, inject, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router } from '@angular/router';
import { filter, map, startWith } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { initials } from '../../core/utils/initials';
import { IconComponent } from '../../shared/icon/icon.component';

@Component({
  selector: 'app-topbar',
  imports: [IconComponent],
  templateUrl: './topbar.component.html',
  styleUrl: './topbar.component.scss'
})
export class TopbarComponent {
  readonly menuToggled = output<void>();

  private readonly router = inject(Router);
  protected readonly session = inject(AuthService).session;
  protected readonly initials = computed(() => initials(this.session()?.displayName ?? ''));

  /** Every page sets its title in the route data. */
  protected readonly title = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      startWith(null),
      map(() => this.currentTitle())
    ),
    { requireSync: true }
  );

  private currentTitle(): string {
    let route = this.router.routerState.snapshot.root;
    while (route.firstChild) {
      route = route.firstChild;
    }
    return (route.data['title'] as string | undefined) ?? '';
  }
}
