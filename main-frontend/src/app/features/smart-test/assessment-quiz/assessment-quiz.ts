import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CategoryService } from '../../../core/services/Category.service';
import { RoadmapService } from '../../../core/services/roadmap.service';
import { CertificateService } from '../../../core/services/certificate.service';
import {
  ApiQuestion,
  Question,
  QuestionsResponse,
  QuestionStatus,
} from '../../../core/models/question';
import { NgClass } from '@angular/common';
import { switchMap, of } from 'rxjs';

@Component({
  selector: 'app-assessment-quiz',
  imports: [NgClass],
  templateUrl: './assessment-quiz.html',
  styleUrl: './assessment-quiz.css',
})
export class AssessmentQuiz {
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly categoryService = inject(CategoryService);
  private readonly roadmapService = inject(RoadmapService);
  private readonly certificateService = inject(CertificateService);
  private readonly phaseExamRoadmapId = signal<number | null>(null);
  private readonly phaseExamPhaseNumber = signal<number | null>(null);
  private readonly isFinalExam = signal(false);

  readonly imgTeal = 'AI.png';

  // State
  readonly questions = signal<Question[]>([]);
  readonly generating = signal(true);
  readonly error = signal(false);
  readonly currentQuestionIndex = signal(0);
  readonly selectedAnswer = signal<string | null>(null);
  readonly answers = signal<Record<number, string>>({});
  private pollTimeout: any;

  private readonly labels = ['A', 'B', 'C', 'D', 'E', 'F', 'G', 'H'];

  readonly currentQuestion = computed(() => this.questions()[this.currentQuestionIndex()]);
  readonly progressPercent = computed(() => {
    const total = this.questions().length;
    return total ? Math.round((this.currentQuestionIndex() / total) * 100) : 0;
  });

  readonly isLastQuestion = computed(
    () => this.currentQuestionIndex() >= this.questions().length - 1,
  );

  readonly pollPercent = computed(() => 0);

  private mapQuestions(apiQuestions: ApiQuestion[]): Question[] {
    return apiQuestions.map((q) => ({
      id: q.id,
      batchId: q.batchId,
      text: q.questionText,
      options: q.options.map((opt, i) => ({
        label: this.labels[i] || String.fromCharCode(65 + i),
        value: opt,
      })),
    }));
  }

  ngOnInit() {
    const roadmapId = Number(this.route.snapshot.paramMap.get('id'));
    const phaseNumber = Number(this.route.snapshot.paramMap.get('phaseNumber'));
    const url = this.router.url;
    const isFinal = url.includes('/final-exam');

    if (isFinal && roadmapId) {
      this.isFinalExam.set(true);
      this.phaseExamRoadmapId.set(roadmapId);
      this.fetchFinalExam(roadmapId);
    } else if (roadmapId && phaseNumber) {
      this.phaseExamRoadmapId.set(roadmapId);
      this.phaseExamPhaseNumber.set(phaseNumber);
      this.fetchPhaseExam(roadmapId, phaseNumber);
    } else {
      this.fetchQuestions();
    }
  }

  private fetchQuestions() {
    this.error.set(false);
    this.categoryService.getQuestions().subscribe({
      next: (res: QuestionsResponse) => {
        if (res.data && res.data.length > 0) {
          const mapped = this.mapQuestions(res.data);
          this.questions.set(mapped);
          this.generating.set(false);
        } else if (this.generating()) {
          this.pollTimeout = setTimeout(() => this.fetchQuestions(), 3000);
        }
      },
      error: () => {
        if (this.generating()) {
          this.pollTimeout = setTimeout(() => this.fetchQuestions(), 3000);
        } else {
          this.error.set(true);
        }
      },
    });
  }

  private fetchPhaseExam(roadmapId: number, phaseNumber: number) {
    this.error.set(false);
    this.roadmapService.getPhaseExam(roadmapId, phaseNumber).subscribe({
      next: (res: QuestionsResponse) => {
        if (res.data && res.data.length > 0) {
          const mapped = this.mapQuestions(res.data);
          this.questions.set(mapped);
          this.generating.set(false);
        } else {
          this.error.set(true);
          this.generating.set(false);
        }
      },
      error: () => {
        this.error.set(true);
        this.generating.set(false);
      },
    });
  }

  private fetchFinalExam(roadmapId: number) {
    this.error.set(false);
    this.roadmapService.getFinalExam(roadmapId).subscribe({
      next: (res: QuestionsResponse) => {
        if (res.data && res.data.length > 0) {
          const mapped = this.mapQuestions(res.data);
          this.questions.set(mapped);
          this.generating.set(false);
        } else {
          this.error.set(true);
          this.generating.set(false);
        }
      },
      error: () => {
        this.error.set(true);
        this.generating.set(false);
      },
    });
  }

  // private startTimer() {
  //   this.timerInterval = setInterval(() => {
  //     const current = this.timeRemaining();
  //     if (current > 0) {
  //       this.timeRemaining.set(current - 1);
  //     } else {
  //       clearInterval(this.timerInterval);
  //     }
  //   }, 1000);
  // }

  ngOnDestroy() {
    if (this.pollTimeout) clearTimeout(this.pollTimeout);
  }

  getQuestionStatus(index: number): QuestionStatus {
    const currentIdx = this.currentQuestionIndex();
    const qs = this.questions();
    if (index < currentIdx) {
      const q = qs[index];
      return this.answers()[q.id] ? 'completed' : 'skipped';
    }
    if (index === currentIdx) return 'current';
    return 'upcoming';
  }

  selectAnswer(label: string) {
    this.selectedAnswer.set(label);
    const q = this.currentQuestion();
    if (q) {
      this.answers.update((a) => ({ ...a, [q.id]: label }));
    }
  }

  goToQuestion(index: number) {
    this.currentQuestionIndex.set(index);
    const q = this.questions()[index];
    const saved = this.answers()[q.id];
    this.selectedAnswer.set(saved || null);
  }

  confirmNext() {
    const answer = this.selectedAnswer();
    if (answer) {
      const q = this.currentQuestion();
      this.answers.update((a) => ({ ...a, [q.id]: answer }));
    }
    const nextIdx = this.currentQuestionIndex() + 1;
    if (nextIdx < this.questions().length) {
      this.currentQuestionIndex.set(nextIdx);
      const nextQ = this.questions()[nextIdx];
      const saved = this.answers()[nextQ.id];
      this.selectedAnswer.set(saved || null);
    } else {
      this.submitAndNavigate();
    }
  }

  private submitAndNavigate() {
    const roadmapId = this.phaseExamRoadmapId();
    const phaseNumber = this.phaseExamPhaseNumber();
    const isFinal = this.isFinalExam();

    // ── Phase exam (regular phase OR final) ──
    if (roadmapId) {
      const qs = this.questions();
      const answers = qs.map((q) => ({
        questionId: q.id,
        selectedAnswerText: this.getAnswerText(q.id),
      }));

      if (isFinal) {
        // Final exam: submit to dedicated endpoint
        this.roadmapService.submitFinalExam({ roadmapId, phaseNumber: phaseNumber ?? 1, answers })
          .pipe(
            switchMap((res) => {
              const score = res?.data?.scorePercentage ?? null;
              // Generate certificate after passing final exam
              return this.certificateService.generateRoadmapCertificate(roadmapId).pipe(
                switchMap((certRes) => of({ score, cert: certRes.data ?? null })),
              );
            }),
          )
          .subscribe({
            next: ({ score, cert }) => {
              this.router.navigate(['/road-maps', roadmapId, 'completion'], {
                state: { score, cert },
              });
            },
            error: () => {
              this.router.navigate(['/road-maps', roadmapId ?? '']);
            },
          });
      } else {
        // Regular phase exam: submit answers, show result
        this.roadmapService
          .submitPhaseExam({ roadmapId, phaseNumber: phaseNumber!, batchId: qs[0]?.batchId, answers })
          .pipe(
            switchMap((submitRes) => {
              // Refresh roadmap to check completion status
              return this.roadmapService.getRoadmapById(roadmapId).pipe(
                switchMap((roadmapRes) => of({ submitRes, roadmapRes })),
              );
            }),
          )
          .subscribe({
            next: ({ submitRes, roadmapRes }) => {
              const data = submitRes?.data as any;
              const score = data?.scorePercentage ?? null;
              const allDone = roadmapRes?.data?.allPhasesCompleted ?? false;
              const isCompleted = roadmapRes?.data?.isCompleted ?? false;

              this.router.navigate(['/road-maps', roadmapId, 'completion'], {
                state: { score, phaseResult: true, phaseNumber, allDone: allDone || isCompleted },
              });
            },
            error: () => {
              this.router.navigate(['/road-maps', roadmapId ?? '']);
            },
          });
      }
      return;
    }

    // ── Initial diagnostic exam (smart-test flow) ──
    const qs = this.questions();
    const batchId = qs[0]?.batchId ?? '';
    const state = this.router.lastSuccessfulNavigation()?.extras.state as Record<
      string,
      any
    > | null;
    const categoryId = state?.['categoryId'] ?? 0;

    const answers = qs.map((q) => ({
      questionId: q.id,
      selectedAnswerText: this.getAnswerText(q.id),
    }));

    this.categoryService.submitExam({ batchId, categoryId, answers }).subscribe({
      next: (res: any) => {
        const score = res?.data?.score ?? res?.score ?? null;
        this.router.navigate(['/loading'], { state: { categoryId, score } });
      },
      error: () => this.router.navigate(['/loading'], { state: { categoryId } }),
    });
  }

  private getAnswerText(questionId: number): string {
    const label = this.answers()[questionId];
    const q = this.questions().find((x) => x.id === questionId);
    return q?.options.find((o) => o.label === label)?.value ?? '';
  }

  skipQuestion() {
    const nextIdx = this.currentQuestionIndex() + 1;
    if (nextIdx < this.questions().length) {
      this.currentQuestionIndex.set(nextIdx);
      const nextQ = this.questions()[nextIdx];
      const saved = this.answers()[nextQ.id];
      this.selectedAnswer.set(saved || null);
    } else {
      this.router.navigate(['/loading']);
    }
  }

/* onGenerateCertificate(RoadmapId: number | null) {
  if (!RoadmapId) {
    console.error('Roadmap ID is not loaded yet!');
    return;
  }

  this.certService.generateCertificateRoadmap(RoadmapId).subscribe({
    next: (response) => {
      if (response.success) {
        const certCode = response.data.certificateCode;
        console.log('Certificate generated successfully:', certCode);
        this.router.navigate(['/certificate', certCode]);
      } else {
        alert(response.message);
      }
    },
    error: (err) => console.error(err , 'failed '),
  });
}*/
}
