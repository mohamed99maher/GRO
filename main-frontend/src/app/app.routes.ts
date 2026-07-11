import { inject } from '@angular/core';
import { Routes, Router, CanActivateChildFn } from '@angular/router';
import { MainLayout } from './layouts/main-layout/main-layout';
import { authGuard } from './core/guards/auth.guard';

export const offlineGuard: CanActivateChildFn = (childRoute, state) => {
  const router = inject(Router);
  if (state.url === '/offline') {
    return true;
  }
  if (typeof window !== 'undefined' && !navigator.onLine) {
    const currentUrl = router.url;
    if (currentUrl && currentUrl !== '/offline') {
      localStorage.setItem('last_active_url', currentUrl);
    }
    return router.parseUrl('/offline');
  }
  return true;
};

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then((m) => m.authRoutes),
    title: 'Auth',
  },
  {
    path: '',
    component: MainLayout,
    canActivateChild: [offlineGuard],
    children: [
      {
        path: '',
        loadComponent: () => import('./features/home/home').then((m) => m.HomeComponent),
        title: 'Home',
      },
      {
        path: 'search',
        loadComponent: () => import('./features/search/search').then((m) => m.SearchComponent),
        title: 'Search',
      },
      {
        path: 'course-details/:id',
        loadComponent: () =>
          import('./features/course-details/course-details').then((m) => m.CourseDetailsComponent),
        title: 'Course Details',
      },
      {
        path: 'my-learning',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/my-learning/my-learning').then((m) => m.MyLearningComponent),
        title: 'My Learning',
      },
      {
        path: 'instructor',
        canActivate: [authGuard],
        loadChildren: () =>
          import('./features/instructor/instructor-routes/instructor.routes').then(
            (m) => m.instructorRoutes,
          ),
        title: 'Instructor Application',
      },
      {
        path: 'profile',
        loadComponent: () => import('./features/profile/profile').then((m) => m.Profile),
        children: [
          {
            path: 'notifications',
            loadComponent: () =>
              import('./features/profile/notifications/notifications').then((m) => m.Notifications),
          },
          {
            path: 'payment',
            loadComponent: () =>
              import('./features/profile/payment/payment').then((m) => m.Payment),
          },
          {
            path: 'plans',
            loadComponent: () => import('./features/profile/plans/plans').then((m) => m.Plans),
          },
        ],
      },
      {
        path: 'my-courses',
        loadComponent: () =>
          import('./features/my-courses/my-courses').then((m) => m.MyCoursesComponent),
        title: 'My Courses',
      },
      {
        path: 'checkout',
        loadChildren: () =>
          import('./features/checkout/checkout.routes').then((m) => m.checkoutRoutes),
        title: 'Checkout',
      },
      {
        path: 'payment-success',
        loadComponent: () =>
          import('./features/checkout/payment-success/payment-success').then(
            (m) => m.PaymentSuccess,
          ),
      },
      {
        path: 'payment-fail',
        loadComponent: () =>
          import('./features/checkout/payment-fail/payment-fail').then((m) => m.PaymentFail),
      },

      {
        path: 'certificate/:code',
        loadComponent: () =>
          import('./features/certificate/certificate').then((m) => m.Certificate),
        title: 'Certificate',
      },
      {
        path: 'overview',
        loadComponent: () => import('./features/overview/overview').then((m) => m.Overview),
        title: 'overview',
      },
      {
        path: 'earnings',
        loadComponent: () => import('./features/earnings/earnings').then((m) => m.Earnings),
        title: 'earnings',
      },
      {
        path: 'road-maps',
        canActivate: [authGuard],
        canActivateChild: [authGuard],
        children: [
          {
            path: 'test-review',
            loadComponent: () =>
              import('./features/roadmap/test-review/test-review').then((m) => m.TestReview),
            title: 'Test Review',
          },
          {
            path: ':id/phase/:phaseNumber/quiz',
            loadComponent: () =>
              import('./features/smart-test/assessment-quiz/assessment-quiz').then(
                (m) => m.AssessmentQuiz,
              ),
            title: 'Phase Assessment',
          },
          {
            path: ':id/final-exam',
            loadComponent: () =>
              import('./features/smart-test/assessment-quiz/assessment-quiz').then(
                (m) => m.AssessmentQuiz,
              ),
            title: 'Final Exam',
          },
          {
            path: ':id/completion',
            loadComponent: () =>
              import('./features/roadmap/roadmap-completion/roadmap-completion').then(
                (m) => m.RoadmapCompletionComponent,
              ),
            title: 'Roadmap Completion',
          },
          {
            path: ':id',
            loadComponent: () =>
              import('./features/roadmap/roadmap-detail/roadmap-detail').then(
                (m) => m.RoadmapDetail,
              ),
            title: 'Roadmap Detail',
          },
          {
            path: '',
            loadComponent: () =>
              import('./features/roadmap/roadmap').then((m) => m.RoadmapComponent),
            title: 'Roadmap',
          },
        ],
      },
      {
        path: 'offline',
        loadComponent: () => import('./features/offline/offline').then((m) => m.OfflineComponent),
        title: 'Offline',
      },
      {
        path: 'ai-assistant',
        loadComponent: () => import('./features/ai-assistant/ai-assistant').then((m) => m.AIAssistantComponent),
        title: 'AI Assistant',
      },
      {
        path: 'loading',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/smart-test/roadmap-loading/roadmap-loading').then(
            (m) => m.RoadmapLoading,
          ),
        title: 'Generating Roadmap',
      },
      {
        path: 'smart-test',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/smart-test/smart-test').then((m) => m.SmartTestComponent),
        title: 'Smart Test',
        children: [
          {
            path: 'selection',
            loadComponent: () =>
              import('./features/smart-test/track-selection/track-selection').then(
                (m) => m.TrackSelection,
              ),
            title: 'Track Selection',
          },
          {
            path: 'quiz',
            loadComponent: () =>
              import('./features/smart-test/assessment-quiz/assessment-quiz').then(
                (m) => m.AssessmentQuiz,
              ),
            title: 'Assessment Quiz',
          },
        ],
      },
      {
        path: '**',
        loadComponent: () =>
          import('./features/not-found/not-found').then((m) => m.NotFoundComponent),
        title: 'Not Found',
      },
    ],
  },
];