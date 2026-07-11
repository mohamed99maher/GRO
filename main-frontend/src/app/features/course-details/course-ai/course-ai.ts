import { Component, inject, signal, input, DestroyRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { marked } from 'marked';
import { ChatService } from '../../../core/services/Chat/chat-service';
import { LectureService } from '../../../core/services/Lecture/lecture-service';
import { UiMessage } from '../../../core/models/chat';
import { MindMapNode, QuizQuestion } from '../../../core/models/lecture';
import { AiMindMapTree } from '../../../shared/ui/ai-mindmap-tree/ai-mindmap-tree';
import { QuizQuestionCard } from '../../../shared/ui/quiz-question/quiz-question';
import { ChipSummary } from '../../../shared/ui/chip-summary/chip-summary';
import { ChipQuiz } from '../../../shared/ui/chip-quiz/chip-quiz';
import { ChipMindmap } from '../../../shared/ui/chip-mindmap/chip-mindmap';

@Component({
  selector: 'app-course-ai',
  imports: [FormsModule, AiMindMapTree, QuizQuestionCard, ChipSummary, ChipQuiz, ChipMindmap],
  templateUrl: './course-ai.html',
  styleUrl: './course-ai.css',
})
export class CourseAI {
  private chatService = inject(ChatService);
  private lectureService = inject(LectureService);
  private destroyRef = inject(DestroyRef);

  readonly courseId = input.required<number>();
  readonly lectureId = input.required<number>();

  messages = signal<UiMessage[]>([
    {
      id: 0,
      role: 'ai',
      text: "Hi! I'm your AI tutor for this lesson. I can summarize content, test your knowledge with a quiz, draw a mind map, or answer any question you have. What would you like to explore first?",
    },
  ]);

  inputText = signal('');
  isLoading = signal(false);

  quizQuestions = signal<QuizQuestion[]>([]);
  quizIndex = signal(0);

  private nextId = 1;

  sendMessage(): void {
    const text = this.inputText().trim();
    if (!text || this.isLoading() || !this.lectureId()) return;

    this.inputText.set('');
    this.addUserMessage(text);
    this.callApi(text);
  }

  handleChip(action: 'summary' | 'quiz' | 'mindmap'): void {
    if (!this.lectureId()) return;

    if (action === 'quiz') {
      this.addUserMessage('Quiz me on this lesson.');

      if (this.quizQuestions().length === 0) {
        this.isLoading.set(true);
        const sub = this.lectureService.getLectureQuestions(this.lectureId()).subscribe({
          next: (res) => {
            if (res.success && res.data?.length) {
              this.quizQuestions.set(res.data);
              this.quizIndex.set(0);
              this.pushQuizMessage(0);
            }
            this.isLoading.set(false);
          },
          error: () => {
            this.isLoading.set(false);
          },
        });
        this.destroyRef.onDestroy(() => sub.unsubscribe());
      } else {
        const idx = this.quizIndex();
        const nextIdx = (idx + 1) % this.quizQuestions().length;
        this.quizIndex.set(nextIdx);
        this.pushQuizMessage(nextIdx);
      }
      return;
    }

    this.isLoading.set(true);
    const sub = this.lectureService.getLectureDetails(this.lectureId()).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          if (action === 'summary') {
            this.addUserMessage('Give me a summary of this lesson.');
            this.messages.update((msgs) => [
              ...msgs,
              {
                id: this.nextId++,
                role: 'ai',
                text: '',
                type: 'summary',
                summaryPoints: res.data.summaryPoints,
              },
            ]);
          } else if (action === 'mindmap') {
            this.addUserMessage('Draw a mind map for this lesson.');
            this.messages.update((msgs) => [
              ...msgs,
              {
                id: this.nextId++,
                role: 'ai',
                text: '',
                type: 'mindmap',
                mindMap: res.data.mindMap,
              },
            ]);
          }
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      },
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }

  private addUserMessage(text: string): void {
    this.messages.update((msgs) => [...msgs, { id: this.nextId++, role: 'user', text }]);
  }

  private pushQuizMessage(index: number): void {
    const q = this.quizQuestions()[index];
    if (!q) return;
    this.messages.update((msgs) => [
      ...msgs,
      {
        id: this.nextId++,
        role: 'ai',
        text: '',
        type: 'quiz',
        quizQuestion: q,
      },
    ]);
  }

  private callApi(question: string): void {
    this.isLoading.set(true);
    const sub = this.chatService
      .askQuestion(this.courseId(), this.lectureId(), question)
      .subscribe({
        next: (res) => {
          if (res.success && res.data) {
            this.messages.update((msgs) => [
              ...msgs,
              {
                id: this.nextId++,
                role: 'ai',
                text: marked.parse(res.data.answer) as string,
              },
            ]);
          }
          this.isLoading.set(false);
        },
        error: () => {
          this.isLoading.set(false);
        },
      });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
}
