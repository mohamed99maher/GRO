import { Component, inject, input } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-current-lesson-card',
  imports: [],
  templateUrl: './current-lesson-card.html',
  styleUrl: './current-lesson-card.css',
})
export class CurrentLessonCard {
  private readonly router = inject(Router);

  readonly roadmapTitle = input.required<string>();
  readonly phaseName = input.required<string>();
  readonly courseTitle = input.required<string>();
  readonly imageUrl = input<string>('');
  readonly courseId = input<number | null>(null);
  readonly stepNumber = input.required<number>();
  readonly totalSteps = input.required<number>();

  goToCourse(): void {
    const id = this.courseId();
    if (id != null) {
      this.router.navigate(['/course-details', id]);
    }
  }
}
