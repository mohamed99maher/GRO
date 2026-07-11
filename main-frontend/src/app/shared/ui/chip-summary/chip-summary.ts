import { Component, output } from '@angular/core';

@Component({
  selector: 'app-chip-summary',
  imports: [],
  templateUrl: './chip-summary.html',
  styleUrl: './chip-summary.css',
})
export class ChipSummary {
  readonly clicked = output<void>();
}
