import { Component } from '@angular/core';
import { IconComponent } from '../icon/icon.component';

@Component({
  selector: 'app-logo',
  imports: [IconComponent],
  template: '<app-icon name="money" [size]="21" />',
  styles: `
    :host {
      display: grid; place-items: center; flex: none; width: 40px; height: 40px; border-radius: 50%;
      background: var(--brand); color: #fff; box-shadow: 0 0 0 3px rgb(129 140 248 / 22%);
    }
  `
})
export class LogoComponent {}
