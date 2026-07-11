import { Component, inject, DestroyRef, signal, OnInit } from '@angular/core';
import { CourseCard } from '../../../shared/ui/course-card/course-card';
import { CourseService } from '../../../core/services/Course/course-service';

@Component({
  selector: 'app-trending-courses',
  imports: [CourseCard],
  templateUrl: './trending-courses.html',
  styleUrl: './trending-courses.css',
})
export class TrendingCourses implements OnInit {
  private courseService = inject(CourseService);
  private destroyRef = inject(DestroyRef);

  courses = signal<
    {
      id: number;
      imageSrc: string;
      title: string;
      instructor: string;
      rating: number;
      originalPrice: number;
      discountedPrice: number;
    }[]
  >([]);

  ngOnInit() {
    this.loadTrendingCourses();
  }

  private loadTrendingCourses(): void {
    const sub = this.courseService.GetTrendingCourses().subscribe({
      next: (res) => {
        if (res.success && res.data?.items) {
          this.courses.set(
            res.data.items.map((course) => ({
              id: course.id,
              imageSrc: course.imageUrl ?? '',
              title: course.title,
              instructor: course.instructorName,
              rating: course.averageRating,
              originalPrice: course.originalPrice ?? 0,
              discountedPrice: course.price,
            })),
          );
        }
      },
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
}
