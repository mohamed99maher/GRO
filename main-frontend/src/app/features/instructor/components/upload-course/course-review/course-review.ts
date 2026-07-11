import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { InstructorNavItem } from '../../../interfaces/instructor-dashboard.interface';
import { VerificationStepper } from '../../../shared/verification-stepper/verification-stepper';
import { UploadDropzoneComponent } from '../../identity-verification/sections/upload-dropzone/upload-dropzone';
import { DropzoneIcon } from '../../identity-verification/instructor-models/dropzone-icon';
import { InstructorSidebar } from '../../../shared/instructor-sidebar/instructor-sidebar';
import { DashboardWelcomeCard } from '../../../shared/dashboard-welcome-card/dashboard-welcome-card';
import { CourseCreationStateService } from '../../../services/course-creation-state.service';
import { InstructorApiService } from '../../../services/instructor-api.service';
import { DraftCourseStateService } from '../../../services/draft-course-state.service';
import { Category } from '../../../models/category';
import { GeneralResult } from '../../../models/general-result';

@Component({
  selector: 'app-course-review',
  standalone: true,
  imports: [
    FormsModule,
    RouterLink,
    VerificationStepper,
    UploadDropzoneComponent,
    InstructorSidebar,
    DashboardWelcomeCard,
  ],
  templateUrl: './course-review.html',
  styleUrl: './course-review.css',
})
export class CourseReview {
  private readonly state = inject(CourseCreationStateService);
  private readonly api = inject(InstructorApiService);
  private readonly draftState = inject(DraftCourseStateService);
  private readonly router = inject(Router);
  readonly sidebarCollapsed = signal(false);
  readonly pageTitle = 'Create New Course';
  readonly pageSubtitle = 'Start Building Your Course By Filling In The Basics.';
  readonly thumbnailIcon = DropzoneIcon.Camera;

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses' },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard', active: true },
  ];

  readonly course = this.state.course;
  readonly summary = () => {
    const course = this.course();

    return [
      {
        label: 'Title',
        value: course.title || '-',
      },
      {
        label: 'Category',
        value: this.categories().find((x) => x.id === course.categoryId)?.name ?? '-',
      },
      {
        label: 'Level',
        value: course.level,
      },
      {
        label: 'Language',
        value: course.language,
      },
      {
        label: 'Price',
        value: course.isFree ? 'Free' : `$${course.price}`,
      },
    ];
  };

  readonly thumbnailUploadError = signal('');

  readonly levels = ['Beginner', 'Intermediate', 'Advanced'];

  readonly languages = ['Arabic', 'English', 'French', 'Spanish'];

  readonly categories = signal<Category[]>([]);

  tagInput = '';

  addTag(): void {
    const value = this.tagInput.trim();

    if (!value) return;

    if (this.course().tags.includes(value)) {
      this.tagInput = '';
      return;
    }

    this.course.update((course) => ({
      ...course,
      tags: [...course.tags, value],
    }));

    this.tagInput = '';
  }

  removeTag(tag: string): void {
    this.course.update((course) => ({
      ...course,
      tags: course.tags.filter((t) => t !== tag),
    }));
  }

  constructor() {
    this.api.getCategories().subscribe({
      next: (res) => {
        if (res.success) {
          this.categories.set(res.data);
        }
      },
    });
  }

  toggleSidebar(): void {
    this.sidebarCollapsed.update((collapsed) => !collapsed);
  }

  selectLevel(level: string): void {
    this.course.update((c) => ({
      ...c,
      level,
    }));
  }

  addOutcome(): void {
    this.course.update((course) => ({
      ...course,
      outcomes: [...course.outcomes, ''],
    }));
  }

  removeOutcome(index: number): void {
    this.course.update((course) => ({
      ...course,
      outcomes: course.outcomes.filter((_, i) => i !== index),
    }));
  }

  addRequirement(): void {
    this.course.update((course) => ({
      ...course,
      prerequisites: [...course.prerequisites, ''],
    }));
  }

  removeRequirement(index: number): void {
    this.course.update((course) => ({
      ...course,
      prerequisites: course.prerequisites.filter((_, i) => i !== index),
    }));
  }

  onThumbnailSelected(event: {
    file: File;
    onSuccess: () => void;
    startUpload: () => void;
    completeUpload: () => void;
    resetUpload: () => void;
  }): void {
    this.thumbnailUploadError.set('');

    event.startUpload();

    this.api.uploadCourseImage(event.file).subscribe({
      next: (res) => {
        if (!res.success) {
          event.resetUpload();
          return;
        }

        this.course.update((c) => ({
          ...c,
          imageUrl: res.data,
        }));

        event.completeUpload();
      },
      error: () => {
        event.resetUpload();
      },
    });
  }

  submitCourse(): void {
    if (!this.validateBeforeSubmit()) {
      alert('Please complete all required fields before submitting.');
      return;
    }

    const courseId = this.draftState.getCourseId();

    if (!courseId) {
      return;
    }

    this.course.update((c) => ({
      ...c,
      reviewStatus: 'Pending',
    }));

    const course = this.course();
    this.api
      .updateCourse(courseId, {
        title: course.title,
        price: course.price,
        categoryId: course.categoryId,

        level: course.level,
        language: course.language,

        hasSubtitles: course.hasSubtitles,
        description: course.description,

        imageUrl: course.imageUrl || null,

        tags: course.tags.filter((tag) => tag.trim()),

        prerequisites: course.prerequisites.filter((x) => x.trim()),

        outcomes: course.outcomes.filter((x) => x.trim()),

        couponCode: course.couponCode,
        discount: course.discount,
        maxUses: course.maxUses,

        isFree: course.isFree,

        previewVideoUrl: course.previewVideoUrl || null,

        draft: false,
        isPublished: false,

        reviewStatus: course.reviewStatus,
      })
      .subscribe({
        next: () => {
          this.router.navigate(['/instructor/review-submitted']);
        },
        error: (err) => {
          console.log(err);
        },
      });
  }

  private validateBeforeSubmit(): boolean {
    const course = this.course();

    if (!course.title.trim()) return false;

    if (!course.description.trim()) return false;

    if (!course.categoryId) return false;

    if (!course.level) return false;

    if (!course.language) return false;

    if (!course.imageUrl) return false;

    if (!course.previewVideoUrl) return false;

    if (course.outcomes.filter((x) => x.trim()).length === 0) return false;

    if (course.prerequisites.filter((x) => x.trim()).length === 0) return false;

    if (course.tags.filter((tag) => tag.trim()).length === 0) {
      return false;
    }

    if (!course.isFree && course.price <= 0) return false;

    return true;
  }

  saveDraft(): void {
    const courseId = this.draftState.getCourseId();

    if (!courseId) {
      return;
    }

    const course = this.course();

    this.api
      .updateCourse(courseId, {
        title: course.title,
        price: course.price,
        categoryId: course.categoryId,
        level: course.level,
        language: course.language,
        hasSubtitles: course.hasSubtitles,
        description: course.description,
        imageUrl: course.imageUrl || null,

        tags: course.tags.filter((tag) => tag.trim()),

        prerequisites: course.prerequisites.filter((x) => x.trim()),

        outcomes: course.outcomes.filter((x) => x.trim()),

        couponCode: course.couponCode,
        discount: course.discount,
        maxUses: course.maxUses,

        isFree: course.isFree,

        draft: true,
        isPublished: false,

        previewVideoUrl: course.previewVideoUrl || null,
      })
      .subscribe({
        next: () => {
          this.router.navigate(['/instructor/my-courses']);
        },
        error: (err) => {
          console.log(err);
        },
      });
  }
}
