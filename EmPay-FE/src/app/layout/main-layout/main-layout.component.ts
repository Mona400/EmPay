import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { TopbarComponent } from '../topbar/topbar.component';

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, SidebarComponent, TopbarComponent],
  template: `
    <app-sidebar class="no-print" [class.open]="drawerOpen()" [narrow]="narrow()" (navigated)="drawerOpen.set(false)" />
    @if (drawerOpen()) {
      <div class="shade no-print" (click)="drawerOpen.set(false)"></div>
    }
    <div class="body">
      <app-topbar class="no-print" (menuToggled)="toggleMenu()" />
      <main><router-outlet /></main>
    </div>
  `,
  styleUrl: './main-layout.component.scss'
})
export class MainLayoutComponent {
  protected readonly narrow = signal(false);
  protected readonly drawerOpen = signal(false);

  /** Wide screens shrink the sidebar to icons. Small screens open it as a drawer. */
  protected toggleMenu(): void {
    const target = window.matchMedia('(max-width: 960px)').matches ? this.drawerOpen : this.narrow;
    target.update((value) => !value);
  }
}
