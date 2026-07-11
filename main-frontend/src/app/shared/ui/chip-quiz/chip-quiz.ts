import { Component, output } from '@angular/core';

@Component({
  selector: 'app-chip-quiz',
  imports: [],
  templateUrl: './chip-quiz.html',
  styleUrl: './chip-quiz.css',
})
export class ChipQuiz {
  readonly clicked = output<void>();
}
