import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { InstructorApiService } from '../services/instructor-api.service';
import { catchError, map, of } from 'rxjs';

export const instructorGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const api = inject(InstructorApiService);
  const router = inject(Router);

  if (!auth.isLoggedIn()) {
    router.navigate(['/auth/sign-in'], {
      queryParams: {
        returnUrl: '/instructor/start',
      },
    });

    return false;
  }

  return api.getApplicationStatus().pipe(
    map((response) => {
      switch (response.data) {
        case 'Pending':
          return state.url === '/instructor/manual-review'
            ? true
            : router.createUrlTree(['/instructor/manual-review']);

        case 'Accepted':
          return state.url === '/instructor/approved'
            ? true
            : router.createUrlTree(['/instructor/approved']);

        case 'Rejected':
          return state.url === '/instructor/rejected'
            ? true
            : router.createUrlTree(['/instructor/rejected']);

        case 'NotEligible':
          return state.url === '/instructor/not-eligible'
            ? true
            : router.createUrlTree(['/instructor/not-eligible']);

        case 'NotApplied':
          return true;

        default:
          return router.createUrlTree(['/']);
      }
    }),
    catchError(() => of(router.createUrlTree(['/']))),
  );
};
