import { Component, inject, DestroyRef, signal, OnInit, input, computed } from '@angular/core';
import { CourseService } from '../../../core/services/Course/course-service';
import { RateComment } from '../../../shared/ui/rate-comment/rate-comment';
import { RateBars } from '../../../shared/ui/rate-bars/rate-bars';
import { RatingDistribution, RatingItem } from '../../../core/models/rating-distribution';
import { PaginationMetadata } from '../../../core/models/course';

@Component({
  selector: 'app-course-rating',
  imports: [RateComment, RateBars],
  templateUrl: './course-rating.html',
  styleUrl: './course-rating.css',
})
export class CourseRating implements OnInit {
  private courseService = inject(CourseService);
  private destroyRef = inject(DestroyRef);

  readonly courseId = input.required<number>();
  readonly averageRating = input(0);
  readonly ratingCount = input(0);

  distribution = signal<RatingDistribution | null>(null);
  ratings = signal<RatingItem[]>([]);
  metadata = signal<PaginationMetadata | null>(null);
  isLoading = signal(false);

  stars = computed(() => {
    const rating = this.averageRating();
    const full = Math.floor(rating);
    const fraction = rating - full;
    return [1, 2, 3, 4, 5].map((star) => {
      if (star <= full) return 'full';
      if (star === full + 1 && fraction >= 0.5) return 'half';
      return 'empty';
    });
  });

  ngOnInit() {
    this.loadRatings();
  }

  private currentPage = 1;

  private loadRatings(): void {
    const id = this.courseId();
    if (!id) return;

    this.isLoading.set(true);
    const sub = this.courseService.GetCourseRatings(id, this.currentPage).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.distribution.set(res.data.distribution);
          this.ratings.set(res.data.ratings.items);
          this.metadata.set(res.data.ratings.metadata);
        }
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }

  changePage(page: number): void {
    if (page < 1) return;
    this.currentPage = page;
    this.loadRatings();
  }
}
