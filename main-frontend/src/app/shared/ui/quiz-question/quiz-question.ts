import { Component, input, signal } from '@angular/core';
import { QuizQuestion } from '../../../core/models/lecture';
import { QuizAnswerCard } from '../quiz-answer-card/quiz-answer-card';

const LETTERS = ['A', 'B', 'C', 'D'];

@Component({
  selector: 'app-quiz-question',
  imports: [QuizAnswerCard],
  templateUrl: './quiz-question.html',
  styleUrl: './quiz-question.css',
})
export class QuizQuestionCard {
  readonly question = input.required<QuizQuestion>();

  selectedLetter = signal<string | null>(null);

  getState(letter: string): 'default' | 'correct' | 'wrong' {
    const sel = this.selectedLetter();
    if (!sel) return 'default';

    const q = this.question();
    const idx = LETTERS.indexOf(letter);
    const optionValue = q.options[idx];

    if (optionValue === q.correctAnswer) return 'correct';
    if (letter === sel) return 'wrong';
    return 'default';
  }

  onSelect(letter: string): void {
    if (this.selectedLetter()) return;
    this.selectedLetter.set(letter);
  }

  readonly letters = LETTERS;
}
