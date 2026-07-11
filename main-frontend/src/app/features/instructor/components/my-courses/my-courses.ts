import { Component, computed, signal, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { InstructorCourseStatus } from '../../interfaces/instructor-dashboard.interface';
import { InstructorSidebar } from '../../shared/instructor-sidebar/instructor-sidebar';
import { DashboardWelcomeCard } from '../../shared/dashboard-welcome-card/dashboard-welcome-card';
import { InstructorCourseCardComponent } from './instructor-course-card/instructor-course-card';
import { InstructorNavItem } from '../../interfaces/instructor-nav-item';
import { OnInit } from '@angular/core';
import { InstructorApiService } from '../../services/instructor-api.service';
import { InstructorMyCourse } from '../../interfaces/instructor-dashboard.interface';

interface CourseTab {
  readonly label: string;
  readonly status: InstructorCourseStatus;
}

@Component({
  selector: 'app-my-courses',
  standalone: true,
  imports: [RouterLink, InstructorSidebar, DashboardWelcomeCard, InstructorCourseCardComponent],
  templateUrl: './my-courses.html',
  styleUrl: './my-courses.css',
})
export class MyCourses implements OnInit {
  readonly sidebarCollapsed = signal(false);
  readonly pageTitle = 'My Courses';
  readonly counts = signal({
    published: 0,
    draft: 0,
    underReview: 0,
    archived: 0,
  });

  readonly pageSubtitle = computed(
    () => `${this.counts().published} Published · ${this.counts().draft} Drafts`,
  );

  readonly activeStatus = signal<InstructorCourseStatus>('published');

  private readonly api = inject(InstructorApiService);
  private readonly router = inject(Router);

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses', active: true },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard' },
  ];

  readonly tabs = computed(() => [
    {
      label: `Published (${this.counts().published})`,
      status: 'published' as const,
    },
    {
      label: `Under Review (${this.counts().underReview})`,
      status: 'under-review' as const,
    },
    {
      label: `Archived (${this.counts().archived})`,
      status: 'archived' as const,
    },
    {
      label: `Draft (${this.counts().draft})`,
      status: 'draft' as const,
    },
  ]);

  readonly courses = signal<InstructorMyCourse[]>([]);

  readonly visibleCourses = computed(() =>
    this.courses().filter((course) => course.status === this.activeStatus()),
  );

  ngOnInit(): void {
    this.loadCourses();
  }

  toggleSidebar(): void {
    this.sidebarCollapsed.update((collapsed) => !collapsed);
  }

  selectStatus(status: InstructorCourseStatus): void {
    this.activeStatus.set(status);
  }

  private loadCourses(): void {
    this.api.getMyCourses().subscribe({
      next: (res) => {
        if (!res.success) {
          console.warn('getMyCourses returned success=false:', res.message);
          return;
        }

        const courses = res.data.courses;
        this.courses.set(courses);

        this.counts.set({
          published: courses.filter((c) => c.status === 'published').length,
          draft: courses.filter((c) => c.status === 'draft').length,
          underReview: courses.filter((c) => c.status === 'under-review').length,
          archived: courses.filter((c) => c.status === 'archived').length,
        });
      },

      error: (err) => {
        console.error('getMyCourses request failed:', err);
      },
    });
  }

  continueEditing(courseId: number): void {
    console.log('Continue editing', courseId);
  }

  cancelReview(courseId: number): void {
    console.log('Cancel review', courseId);
  }

  editCourse(courseId: number): void {
    this.router.navigate(['/instructor/my-courses', courseId]);
  }

  restoreCourse(courseId: number): void {
    console.log('Restore course', courseId);
  }
}
