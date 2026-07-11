import { Component, inject, input, computed } from '@angular/core';
import { Router } from '@angular/router';
import { LearningPathItem } from '../../../../core/models/roadmap';

@Component({
  selector: 'app-learning-path-card',
  imports: [],
  templateUrl: './learning-path-card.html',
  styleUrl: './learning-path-card.css',
})
export class LearningPathCard {
  private readonly router = inject(Router);
  readonly learningPath = input.required<LearningPathItem>();

  protected progressPercent = computed(() =>
    Math.round(this.learningPath().progressPercentage),
  );

  goToDetails(): void {
    this.router.navigate(['/road-maps', this.learningPath().id]);
  }
}
