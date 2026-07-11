import { Component, inject, DestroyRef, signal, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { NavbarService } from '../../core/services/navbar.service';
import { CourseService } from '../../core/services/Course/course-service';
import { CategoryService } from '../../core/services/Category/category-service';
import { CourseSearchCard } from '../../shared/ui/course-search-card/course-search-card';
import { SearchFiltersComponent } from '../../shared/ui/search-filters/search-filters';
import { SearchFilters } from '../../core/models/course';

@Component({
  selector: 'app-search',
  imports: [CourseSearchCard, SearchFiltersComponent],
  templateUrl: './search.html',
  styleUrl: './search.css',
})
export class SearchComponent implements OnInit {
  private navbarService = inject(NavbarService);
  private destroyRef = inject(DestroyRef);
  private route = inject(ActivatedRoute);
  private courseService = inject(CourseService);
  private categoryService = inject(CategoryService);

  query = signal<string | null>(null);
  category = signal<string | null>(null);
  courses = signal<
    {
      id: number;
      imageSrc: string;
      title: string;
      instructor: string;
      rating: number;
      ratingCount: number;
      duration: number;
      level: string;
      price: number;
    }[]
  >([]);
  totalResults = signal(0);
  categories = signal<{ id: number; name: string }[]>([]);
  activeFilters = signal<SearchFilters>({});

  constructor() {
    this.navbarService.setMode('default');
    this.destroyRef.onDestroy(() => this.navbarService.reset());
  }

  ngOnInit() {
    const sub1 = this.route.queryParamMap.subscribe((params) => {
      this.query.set(params.get('q'));
      this.category.set(params.get('category'));
      this.loadCourses();
    });
    this.destroyRef.onDestroy(() => sub1.unsubscribe());

    const sub2 = this.categoryService.GetAllCategories().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.categories.set(res.data.map((c) => ({ id: c.id, name: c.name })));
        }
      },
    });
    this.destroyRef.onDestroy(() => sub2.unsubscribe());
  }

  onFiltersChange(filters: SearchFilters): void {
    this.activeFilters.set(filters);
    this.loadCourses();
  }

  private loadCourses(): void {
    const filters = this.activeFilters();
    const dur = filters.videoDuration ? filters.videoDuration.split('-').map(Number) : null;

    if (Number(this.category())) {
      filters.categoryId = Number(this.category());
      this.category.set('0');
    }
    if (this.query()) {
      filters.categoryId = 0;
    }
    // categoryId: Number(this.category()),
    const sub = this.courseService
      .GetCourseBySearch({
        searchTerm: this.query() ?? undefined,
        pageSize: 10,
        ...(filters.rating ? { minRating: Number(filters.rating) } : {}),
        ...(filters.language ? { language: filters.language } : {}),
        ...(filters.level ? { level: filters.level } : {}),
        ...(dur && dur[0] > 0 ? { minDuration: dur[0] } : {}),
        ...(dur && dur[1] && dur[1] < 9999 ? { maxDuration: dur[1] } : {}),
        ...(filters.categoryId ? { categoryId: filters.categoryId } : {}),
        ...(filters.subtitles ? { hasSubtitles: filters.subtitleMode !== 'off' } : {}),
      })
      .subscribe({
        next: (res) => {
          if (res.success && res.data?.items) {
            this.totalResults.set(res.data.metadata?.totalCount ?? res.data.items.length);
            this.courses.set(
              res.data.items.map((course) => ({
                id: course.id,
                imageSrc: course.imageUrl ?? '',
                title: course.title,
                instructor: course.instructorName,
                rating: course.averageRating,
                ratingCount: course.ratingCount,
                duration: course.totalDurationInMinutes,
                level: course.level,
                price: course.price,
              })),
            );
          }
        },
      });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }
}
