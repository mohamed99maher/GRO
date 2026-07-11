import { Component, signal, computed, OnInit } from '@angular/core';
import { NgClass, DatePipe } from '@angular/common';
import { Router } from '@angular/router';
import { CategoryService } from '../../../core/services/Category.service';
import { ExamHistoryItem, QuestionReview } from '../../../core/models/exam-result';

@Component({
  selector: 'app-test-review',
  templateUrl: './test-review.html',
  styleUrl: './test-review.css',
  imports: [NgClass, DatePipe],
  standalone: true
})
export class TestReview implements OnInit {
  constructor(
    private router: Router,
    private categoryService: CategoryService
  ) {}

  readonly imgTeal = 'small-logo.png';
  readonly imgVuesaxLinearArrowRight = 'assets/arrow-right.svg';

  readonly examResult = signal<ExamHistoryItem | null>(null);
  readonly loading = signal(true);
  readonly error = signal(false);

  readonly questions = signal<QuestionReview[]>([]);

  readonly currentQuestionIndex = signal(0);

  readonly currentQuestion = computed(() => this.questions()[this.currentQuestionIndex()]);

  ngOnInit() {
    this.categoryService.getExamHistory().subscribe({
      next: (res) => {
        const item = res.data?.[0] ?? null;
        this.examResult.set(item);
        if (item) {
          const mapped = item.details.map((d, _i) => {
            const options: { label: string; value: string }[] = [];
            const seen = new Set<string>();
            if (d.selectedAnswer && !seen.has(d.selectedAnswer)) {
              options.push({ label: 'A', value: d.selectedAnswer });
              seen.add(d.selectedAnswer);
            }
            if (d.correctAnswer && !seen.has(d.correctAnswer)) {
              options.push({ label: 'B', value: d.correctAnswer });
              seen.add(d.correctAnswer);
            }
            const userLabel = 'A';
            const correctLabel = d.isCorrect ? 'A' : (d.correctAnswer !== d.selectedAnswer ? 'B' : 'A');
            return {
              id: d.questionId,
              text: d.questionText,
              options,
              userAnswer: userLabel,
              correctAnswer: correctLabel,
              isCorrect: d.isCorrect
            };
          });
          this.questions.set(mapped);
        }
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      }
    });
  }

  selectQuestion(index: number) {
    this.currentQuestionIndex.set(index);
  }

  onRoadmap() {
    this.router.navigate(['/road-maps']);
  }
}
