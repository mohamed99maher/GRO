import { Component, inject, input, computed } from '@angular/core';
import { Router } from '@angular/router';
import { EnrolledCourse } from '../../../../core/models/enrolled-course';

@Component({
  selector: 'app-enrolled-course-card',
  imports: [],
  templateUrl: './enrolled-course-card.html',
  styleUrl: './enrolled-course-card.css',
})
export class EnrolledCourseCard {
  private readonly router = inject(Router);
  readonly course = input.required<EnrolledCourse>();

  protected formattedDuration = computed(() => {
    const minutes = this.course().totalDurationInMinutes;
    const h = Math.floor(minutes / 60);
    const m = Math.floor(minutes % 60);
    if (h > 0) return `${h}h ${m}m`;
    return `${m}m`;
  });

  protected progressPercent = computed(() =>
    Math.round(this.course().progressPercentage),
  );

  protected starPercentages = computed(() => {
    const rating = this.course().averageRating;
    return [1, 2, 3, 4, 5].map((star) => {
      if (rating >= star) return 100;
      if (rating >= star - 1) return Math.round((rating - (star - 1)) * 100);
      return 0;
    });
  });

  goToCourseDetails(): void {
    this.router.navigate(['/course-details', this.course().courseId]);
  }
}
