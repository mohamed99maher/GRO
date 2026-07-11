import { ApplicationConfig, provideBrowserGlobalErrorListeners, isDevMode } from '@angular/core';
import { provideRouter, withInMemoryScrolling, withViewTransitions } from '@angular/router';
import { provideClientHydration, withEventReplay } from '@angular/platform-browser';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { provideServiceWorker } from '@angular/service-worker';



import { authInterceptor } from './core/interceptors/auth.interceptor';
import { loadInterceptor } from './core/interceptors/load-interceptor';
import { provideToastr } from 'ngx-toastr';
import { routes } from './app.routes';
import { environment } from '../environments/environment';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),

    provideRouter(
      routes,
      withInMemoryScrolling({ scrollPositionRestoration: 'top' }),
      withViewTransitions(),
    ),

    provideClientHydration(withEventReplay()),
    provideHttpClient(withFetch(), withInterceptors([authInterceptor , loadInterceptor])),
    provideToastr({
      timeOut: 2000, 
      positionClass: 'toast-bottom-right', 
      preventDuplicates: true, 
    }),

    provideHttpClient(
      withFetch(),
      withInterceptors([authInterceptor])
    ),

    provideServiceWorker('ngsw-worker.js', {
      enabled: true,
      registrationStrategy: 'registerWhenStable:30000'
    })
  ],
};