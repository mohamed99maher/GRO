import { Routes } from '@angular/router';
import { instructorGuard } from '../instructor-guards/instructor.guard';

export const instructorRoutes: Routes = [
  {
    path: '',
    redirectTo: 'start',
    pathMatch: 'full',
  },

  {
    path: 'start',
    loadComponent: () =>
      import('../components/identity-verification/identity-verification').then(
        (m) => m.IdentityVerification,
      ),
  },

  {
    path: 'identity',
    canActivate: [instructorGuard],
    loadComponent: () =>
      import('../components/identity-verification/sections/identity-verification-step/identity-verification-step').then(
        (m) => m.IdentityVerificationStep,
      ),
  },

  {
    path: 'submit-cv',
    canActivate: [instructorGuard],
    loadComponent: () =>
      import('../components/identity-verification/sections/submit-cv-step/submit-cv-step').then(
        (m) => m.SubmitCvStep,
      ),
  },

  {
    path: 'manual-review',
    canActivate: [instructorGuard],
    loadComponent: () =>
      import('../components/identity-verification/sections/manual-review-step/manual-review-step').then(
        (m) => m.ManualReviewStep,
      ),
  },

  {
    path: 'approved',
    canActivate: [instructorGuard],
    loadComponent: () =>
      import('../components/identity-verification/sections/approved-to-teach/approved-to-teach').then(
        (m) => m.ApprovedToTeach,
      ),
  },

  {
    path: 'dashboard',
    loadComponent: () =>
      import('../components/dashboard/instructor-dashboard/instructor-dashboard').then(
        (m) => m.InstructorDashboard,
      ),
  },

  {
    path: 'overview',
    loadComponent: () =>
      import('../components/dashboard/instructor-overview/instructor-overview').then(
        (m) => m.InstructorOverview,
      ),
  },

  {
    path: 'course-content',
    loadComponent: () =>
      import('../components/upload-course/course-content-builder/course-content-builder').then(
        (m) => m.CourseContentBuilder,
      ),
  },

  {
    path: 'preview-course',
    loadComponent: () =>
      import('../components/upload-course/preview-course/preview-course').then(
        (m) => m.PreviewCourse,
      ),
  },

  {
    path: 'course-review',
    loadComponent: () =>
      import('../components/upload-course/course-review/course-review').then((m) => m.CourseReview),
  },

  {
    path: 'review-submitted',
    loadComponent: () =>
      import('../components/upload-course/review-submitted/review-submitted').then(
        (m) => m.ReviewSubmitted,
      ),
  },

  {
    path: 'my-courses',
    loadComponent: () => import('../components/my-courses/my-courses').then((m) => m.MyCourses),
  },

  {
    path: 'my-courses/:id',
    loadComponent: () =>
      import('../components/course-details/course-details').then((m) => m.CourseDetailsComponent),
  },

  {
    path: 'earnings',
    loadComponent: () => import('../../earnings/earnings').then((m) => m.Earnings),
  },

  {
    path: 'rejected',
    canActivate: [instructorGuard],
    loadComponent: () =>
      import('../components/identity-verification/sections/submission-rejected/submission-rejected').then(
        (m) => m.SubmissionRejected,
      ),
  },

  {
    path: 'not-eligible',
    canActivate: [instructorGuard],
    loadComponent: () =>
      import('../components/identity-verification/sections/not-eligible/not-eligible').then(
        (m) => m.NotEligible,
      ),
  },
];
