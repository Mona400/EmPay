import { DecimalPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';

export interface DonutSlice {
  label: string;
  value: number;
  color: string;
}

const RADIUS = 70;
const CIRCUMFERENCE = 2 * Math.PI * RADIUS;

@Component({
  selector: 'app-donut-chart',
  imports: [DecimalPipe],
  template: `
    <svg viewBox="0 0 200 200" role="img" [attr.aria-label]="label()">
      @for (arc of arcs(); track arc.label) {
        <circle cx="100" cy="100" [attr.r]="radius" fill="none" stroke-width="30" [attr.stroke]="arc.color"
                [attr.stroke-dasharray]="arc.length + ' ' + circumference" [attr.stroke-dashoffset]="-arc.start"
                transform="rotate(-90 100 100)">
          <title>{{ arc.label }}: {{ arc.value | number: '1.2-2' }}</title>
        </circle>
      }
    </svg>
    <ul>
      @for (arc of arcs(); track arc.label) {
        <li>
          <i [style.background]="arc.color"></i>
          <span>{{ arc.label }}</span>
          <b class="code">{{ arc.share * 100 | number: '1.0-1' }}%</b>
        </li>
      }
    </ul>
  `,
  styles: `
    :host { display: grid; gap: 18px; justify-items: center; }
    svg { width: 100%; max-width: 180px; }
    ul { display: grid; gap: 8px; width: 100%; margin: 0; padding: 0; list-style: none; font-size: 13px; }
    li { display: flex; align-items: center; gap: 9px; }
    i { width: 10px; height: 10px; border-radius: 50%; }
    b { margin-inline-start: auto; font-weight: 500; }
  `
})
export class DonutChartComponent {
  readonly slices = input.required<DonutSlice[]>();
  readonly label = input.required<string>();

  protected readonly radius = RADIUS;
  protected readonly circumference = CIRCUMFERENCE;

  protected readonly arcs = computed(() => {
    const total = this.slices().reduce((sum, slice) => sum + slice.value, 0);
    let start = 0;
    return this.slices().map((slice) => {
      const share = total > 0 ? slice.value / total : 0;
      const arc = { ...slice, share, start, length: share * CIRCUMFERENCE };
      start += arc.length;
      return arc;
    });
  });
}
