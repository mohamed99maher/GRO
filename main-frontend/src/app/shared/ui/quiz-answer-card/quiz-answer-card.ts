import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-quiz-answer-card',
  imports: [],
  templateUrl: './quiz-answer-card.html',
  styleUrl: './quiz-answer-card.css',
})
export class QuizAnswerCard {
  readonly letter = input.required<string>();
  readonly text = input.required<string>();
  readonly state = input<'default' | 'correct' | 'wrong'>('default');
  readonly disabled = input(false);

  readonly selected = output<string>();
}
