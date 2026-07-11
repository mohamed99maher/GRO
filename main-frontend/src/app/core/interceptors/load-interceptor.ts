import { HttpInterceptorFn } from '@angular/common/http';
import { LoadingService } from '../services/loading.service';
import { finalize  } from 'rxjs';
import { inject } from '@angular/core';

export const loadInterceptor: HttpInterceptorFn = (req, next) => {
  let loadingService=inject(LoadingService);
  loadingService.showLoader();
  
  return next(req).pipe(
    finalize(() => {
      loadingService.hideLoader();
    })
  );
};
