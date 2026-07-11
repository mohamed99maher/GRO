import { Component, inject, DestroyRef, OnInit, signal, computed } from '@angular/core';
import { NavbarService } from '../../core/services/navbar.service';
import { CourseService } from '../../core/services/Course/course-service';
import { ActivatedRoute, Router } from '@angular/router';
import { CourseDetails, Module, Lecture } from '../../core/models/course-details';
import { AuthService } from '../../core/services/auth.service';
import { CartService } from '../../core/services/Cart/cart-service';
import { WishlistService } from '../../core/services/Wishlist/wishlist-service';
import { StudentProgressService } from '../../core/services/StudentProgress/student-progress-service';
import { CourseVideoComponent } from './course-video/course-video';
import { CourseOverview } from './course-overview/course-overview';
import { CourseRating } from './course-rating/course-rating';
import { CourseRelated } from './course-related/course-related';
import { CourseAI } from './course-ai/course-ai';
import { ToastrService } from 'ngx-toastr';
@Component({
  selector: 'app-course-details',
  imports: [CourseVideoComponent, CourseOverview, CourseRating, CourseRelated, CourseAI],
  templateUrl: './course-details.html',
  styleUrl: './course-details.css',
})
export class CourseDetailsComponent implements OnInit {
  private readonly activatedRoute = inject(ActivatedRoute);
  private navbarService = inject(NavbarService);
  private destroyRef = inject(DestroyRef);
  private readonly courseService = inject(CourseService);
  private readonly cartService = inject(CartService);
  private readonly wishlistService = inject(WishlistService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly studentProgressService = inject(StudentProgressService);
  private toastr=inject(ToastrService);

  course = signal<CourseDetails>({} as CourseDetails);
  courseProgress = signal<any>(null);
  selectedLectureId = signal(0);
  expandedModules = signal<Set<number>>(new Set());
  selectedTab = signal<'overview' | 'rating' | 'ai'>('overview');
  isSaved = signal(false);

  watchedLectures = computed(() => {
    const lectures = this.courseProgress()?.lectures;
    if (!lectures) return new Map<number, boolean>();
    return new Map(lectures.map((l: any) => [l.lectureId, l.isWatched]));
  });

  starPercentages = computed(() => {
    const rating = this.course().averageRating;
    return [1, 2, 3, 4, 5].map((star) => {
      if (rating >= star) return 100;
      if (rating >= star - 1) return Math.round((rating - (star - 1)) * 100);
      return 0;
    });
  });

  constructor() {
    this.navbarService.setMode('course');
    this.destroyRef.onDestroy(() => this.navbarService.reset());
  }

  ngOnInit(): void {
    this.activatedRoute.paramMap.subscribe((params) => {
      this.getCourseDetails(Number(params.get('id'))!);
    });
  }

  getCourseDetails(Id: number) {
    this.selectedLectureId.set(0);
    this.isSaved.set(false);
    this.courseService.GetCoursesById(Id).subscribe((res) => {
      this.course.set(res.data);
      this.navbarService.setCourseName(this.course().title);
      if (res.data?.modules?.length) {
        const firstModule = res.data.modules[0];
        this.expandedModules.set(new Set([firstModule.id]));
        const firstUnlocked = firstModule.lectures?.find((l: Lecture) => !l.isLocked);
        if (firstUnlocked) {
          this.selectedLectureId.set(firstUnlocked.id);
        }
      }
      if (res.data?.hasAccess) {
        this.studentProgressService.getCourseProgress(Id).subscribe((progressRes) => {
          this.courseProgress.set(progressRes.data);
        });
      }
      this.wishlistService.getAll().subscribe((wishlistRes) => {
        if (wishlistRes.success) {
          this.isSaved.set(wishlistRes.data.some((item) => item.courseId === Id));
        }
      });
    });
  }

  selectTab(tab: 'overview' | 'rating' | 'ai'): void {
    if (tab === 'ai' && !this.course().hasAccess) return;
    this.selectedTab.set(tab);
  }

  toggleModule(moduleId: number): void {
    this.expandedModules.update((set) => {
      const newSet = new Set(set);
      newSet.has(moduleId) ? newSet.delete(moduleId) : newSet.add(moduleId);
      return newSet;
    });
  }

  onLectureSelect(lectureId: number): void {
    this.selectedLectureId.set(lectureId);
  }

  formatDuration(minutes: number): string {
    const h = Math.floor(minutes / 60);
    const m = Math.floor(minutes % 60);
    if (h > 0) return `${h}h ${m}m`;
    return `${m}m`;
  }

  onAddToCart(): void {
    this.cartService.addToCart(this.course().id).subscribe(() => {
     // this.router.navigate(['/my-learning']);
     this.toastr.success('Added to cart successfully')
    });
  }

  onBuyNow(): void {
    if (this.authService.isLoggedIn()) {
      this.router.navigate(['/checkout']);
    } else {
      this.router.navigate(['/auth', 'sign-in']);
    }
  }

  onLessonCompleted(): void {
    if (this.course().hasAccess) {
      this.studentProgressService.getCourseProgress(this.course().id).subscribe((res) => {
        this.courseProgress.set(res.data);
      });
    }
  }

  formatProgress(value: number): number {
    return Math.round(value);
  }

  onToggleSave(): void {
    const courseId = this.course().id;
    if (this.isSaved()) {
      this.wishlistService.remove(courseId).subscribe(() => this.isSaved.set(false));
    } else {
      this.wishlistService.add(courseId).subscribe(() => this.isSaved.set(true));
    }
  }

  formatViewCount(count: number): string {
    if (count >= 1000) {
      return `${(count / 1000).toFixed(1).replace(/\.0$/, '')}K Views`;
    }
    return `${count} Views`;
  }
}
