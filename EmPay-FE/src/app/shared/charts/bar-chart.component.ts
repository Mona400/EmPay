import { DecimalPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';

export interface Bar {
  label: string;
  value: number;
}

/** Bars drawn with plain HTML and CSS. */
@Component({
  selector: 'app-bar-chart',
  imports: [DecimalPipe],
  template: `
    <ul [class.columns]="columns()" [attr.aria-label]="label()">
      @for (bar of bars(); track bar.label) {
        <li>
          <span class="name">{{ bar.label }}</span>
          <span class="track"><span class="fill" [style.--size.%]="(bar.value / largest()) * 100"></span></span>
          <span class="value code">{{ bar.value | number: '1.0-0' }}</span>
        </li>
      }
    </ul>
  `,
  styleUrl: './bar-chart.component.scss'
})
export class BarChartComponent {
  readonly bars = input.required<Bar[]>();
  readonly label = input.required<string>();
  readonly columns = input(false);

  protected readonly largest = computed(() => Math.max(1, ...this.bars().map((bar) => bar.value)));
}
