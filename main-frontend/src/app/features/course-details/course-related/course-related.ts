import { Component, inject, effect, DestroyRef, signal, input } from '@angular/core';
import { Subscription } from 'rxjs';
import { CourseCard } from '../../../shared/ui/course-card/course-card';
import { CourseService } from '../../../core/services/Course/course-service';
import { CategoryService } from '../../../core/services/Category/category-service';
import { Category } from '../../../core/models/category';

@Component({
  selector: 'app-course-related',
  imports: [CourseCard],
  templateUrl: './course-related.html',
  styleUrl: './course-related.css',
})
export class CourseRelated {
  private courseService = inject(CourseService);
  private categoryService = inject(CategoryService);
  private destroyRef = inject(DestroyRef);
  private relatedSub?: Subscription;

  readonly categoryId = input.required<number>();
  readonly currentCourseId = input.required<number>();
  readonly categoryName = input<string>('');

  private readonly categoriesSignal = signal<Category[]>([]);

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

  constructor() {
    this.categoryService.GetAllCategories().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.categoriesSignal.set(res.data);
        }
      },
    });

    effect(() => {
      const cats = this.categoriesSignal();
      const catName = this.categoryName();
      const curId = this.currentCourseId();
      const match = cats.find((c) => c.name === catName);
      const catId = match?.id ?? this.categoryId();
      if (catId) {
        this.loadRelatedCourses(catId);
      }
    });
  }

  private loadRelatedCourses(catId: number): void {
    this.relatedSub?.unsubscribe();
    if (!catId) return;

    this.relatedSub = this.courseService.GetRelatedCourses(catId).subscribe({
      next: (res) => {
        if (res.success && res.data?.items) {
          const filtered = res.data.items.filter((c) => c.id !== this.currentCourseId());
          this.courses.set(
            filtered.map((course) => ({
              id: course.id,
              imageSrc: course.imageUrl ?? '',
              title: course.title,
              instructor: course.instructorName,
              rating: course.averageRating,
              originalPrice: 0,
              discountedPrice: course.price,
            })),
          );
        }
      },
    });
    this.destroyRef.onDestroy(() => this.relatedSub?.unsubscribe());
  }
}
