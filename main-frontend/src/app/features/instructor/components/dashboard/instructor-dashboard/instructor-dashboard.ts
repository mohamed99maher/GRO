import { Component, signal, inject } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { InstructorNavItem } from '../../../interfaces/instructor-dashboard.interface';
import { VerificationStepper } from '../../../shared/verification-stepper/verification-stepper';
import { InstructorSidebar } from '../../../shared/instructor-sidebar/instructor-sidebar';
import { DashboardWelcomeCard } from '../../../shared/dashboard-welcome-card/dashboard-welcome-card';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { InstructorApiService } from '../../../services/instructor-api.service';
import { DraftCourseStateService } from '../../../services/draft-course-state.service';

@Component({
  selector: 'app-instructor-dashboard',
  standalone: true,
  imports: [VerificationStepper, InstructorSidebar, DashboardWelcomeCard, ReactiveFormsModule],
  templateUrl: './instructor-dashboard.html',
  styleUrl: './instructor-dashboard.css',
})
export class InstructorDashboard {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly router = inject(Router);

  private readonly instructorApi = inject(InstructorApiService);

  private readonly draftState = inject(DraftCourseStateService);

  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(100)]],
  });

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses' },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard', active: true },
  ];

  readonly sidebarCollapsed = signal(false);

  readonly pageTitle = 'Course Content';

  readonly pageSubtitle = 'Organize and structure your course syllabus.';

  createDraftCourse(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const { title } = this.form.getRawValue();

    this.instructorApi.createDraftCourse({ title }).subscribe({
      next: (res) => {
        this.loading.set(false);

        if (!res.success) {
          this.error.set(res.message);
          return;
        }

        const courseId = res.data.courseId;

        this.draftState.setDraft(courseId, title);

        this.instructorApi
          .createModule({
            title: 'Section 1',
            courseId,
            displayOrder: 1,
          })
          .subscribe({
            next: (moduleRes) => {
              if (!moduleRes.success) {
                this.error.set(moduleRes.message);
                return;
              }

              this.draftState.setSections([
                {
                  moduleId: moduleRes.data.id,
                  title: moduleRes.data.title,
                  displayOrder: moduleRes.data.displayOrder,
                  lessons: 0,
                },
              ]);

              this.router.navigate(['/instructor/course-content']);
            },

            error: (err) => {
              this.error.set(err?.error?.message ?? 'Failed to create first section.');
            },
          });
      },

      error: (err) => {
        this.loading.set(false);
        this.error.set(err?.error?.message ?? 'Failed to create course.');
      },
    });
  }

  toggleSidebar(): void {
    this.sidebarCollapsed.update((collapsed) => !collapsed);
  }
}
