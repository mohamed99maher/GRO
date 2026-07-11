import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import {
  InstructorNavItem,
  PreviewRequirement,
  RevenueLine,
} from '../../../interfaces/instructor-dashboard.interface';
import { VerificationStepper } from '../../../shared/verification-stepper/verification-stepper';
import { UploadDropzoneComponent } from '../../identity-verification/sections/upload-dropzone/upload-dropzone';
import { DropzoneIcon } from '../../identity-verification/instructor-models/dropzone-icon';
import { InstructorSidebar } from '../../../shared/instructor-sidebar/instructor-sidebar';
import { DashboardWelcomeCard } from '../../../shared/dashboard-welcome-card/dashboard-welcome-card';
import { InstructorApiService } from '../../../services/instructor-api.service';
import { DraftCourseStateService } from '../../../services/draft-course-state.service';
import { CourseCreationStateService } from '../../../services/course-creation-state.service';

@Component({
  selector: 'app-preview-course',
  standalone: true,
  imports: [
    FormsModule,
    RouterLink,
    VerificationStepper,
    UploadDropzoneComponent,
    InstructorSidebar,
    DashboardWelcomeCard,
  ],
  templateUrl: './preview-course.html',
  styleUrl: './preview-course.css',
})
export class PreviewCourse {
  private readonly api = inject(InstructorApiService);
  private readonly draftState = inject(DraftCourseStateService);
  private readonly router = inject(Router);
  readonly state = inject(CourseCreationStateService);

  readonly sidebarCollapsed = signal(false);
  readonly pageTitle = 'Create New Course';
  readonly pageSubtitle = 'Start Building Your Course By Filling In The Basics.';
  readonly uploadIcon = DropzoneIcon.Camera;

  readonly course = this.state.course;

  readonly previewUploadState = this.state.previewUploadState;
  readonly previewUploadError = signal('');

  constructor() {
    if (!this.course().title) {
      this.course.update((course) => ({
        ...course,
        title: this.draftState.getCourseTitle() || '',
      }));
    }
  }
  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses' },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard', active: true },
  ];

  readonly requirements: PreviewRequirement[] = [
    { label: 'Format', value: 'MP4 (H.264 Codec Preferred)' },
    { label: 'Resolution', value: '720p Minimum (1080p Recommended)' },
    { label: 'Audio', value: '44.1 KHz • Clear Voice • No Background Noise' },
    { label: 'File Size', value: 'Maximum 500 MB' },
  ];

  readonly revenueLines = computed<RevenueLine[]>(() => {
    const listingPrice = Number(this.course().price) || 0;

    const platformFee = listingPrice * 0.2;
    const earnings = Math.max(listingPrice - platformFee, 0);

    return [
      {
        label: 'Listing Price',
        value: this.formatCurrency(listingPrice),
      },
      {
        label: 'Platform Fee (20%)',
        value: this.formatCurrency(platformFee),
        tone: 'danger',
      },
      {
        label: 'Your Earnings Per Sale',
        value: this.formatCurrency(earnings),
        tone: 'success',
      },
    ];
  });

  toggleSidebar(): void {
    this.sidebarCollapsed.update((collapsed) => !collapsed);
  }

  onPreviewVideoSelected(event: {
    file: File;
    startUpload: () => void;
    completeUpload: () => void;
    resetUpload: () => void;
  }): void {
    this.previewUploadError.set('');

    const validationError = this.validatePreviewVideo(event.file);
    if (validationError) {
      this.previewUploadError.set(validationError);
      return;
    }

    event.startUpload();
    this.previewUploadState.set('uploading');

    this.api.uploadLectureVideo(event.file).subscribe({
      next: (res) => {
        if (!res.success) {
          event.resetUpload();
          this.previewUploadState.set('empty');
          return;
        }

        event.completeUpload();

        this.course.update((course) => ({
          ...course,
          previewVideoUrl: res.data.videoUrl,
        }));

        this.previewUploadState.set('success');
      },
      error: () => {
        event.resetUpload();
        this.previewUploadState.set('empty');
      },
    });
  }

  onDiscountInput(event: Event): void {
    const raw = (event.target as HTMLInputElement).value.replace(/%/g, '');
    const cleaned = raw.replace(/[^0-9]/g, '');

    this.course.update((course) => ({
      ...course,
      discount: cleaned ? Number(cleaned) : null,
    }));
  }

  private validatePreviewVideo(file: File): string | null {
    if (!file.name.toLowerCase().endsWith('.mp4') && !file.type.includes('mp4')) {
      return 'Only MP4 files are allowed.';
    }
    if (file.size > 4 * 1024 * 1024 * 1024) {
      return 'Maximum file size is 4 GB.';
    }
    return null;
  }

  private formatCurrency(value: number): string {
    if (!value) return '00';

    return value.toLocaleString('en-US', {
      maximumFractionDigits: 0,
      minimumFractionDigits: 0,
    });
  }

  onFreeCourseChanged(value: boolean): void {
    this.course.update((course) => ({
      ...course,
      isFree: value,
      price: value ? 0 : course.price,
    }));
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
