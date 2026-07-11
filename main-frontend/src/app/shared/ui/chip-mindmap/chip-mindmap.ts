import { Component, output } from '@angular/core';

@Component({
  selector: 'app-chip-mindmap',
  imports: [],
  templateUrl: './chip-mindmap.html',
  styleUrl: './chip-mindmap.css',
})
export class ChipMindmap {
  readonly clicked = output<void>();
}
