import { Routes } from '@angular/router';
import { authGuard } from './services/auth.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard').then(m => m.DashboardComponent),
    canActivate: [authGuard],
    children: [
      {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full'
      },
      {
        path: 'home',
        loadComponent: () => import('./dashboard/components/dashboard-home/dashboard-home.component').then(m => m.DashboardHomeComponent)
      },
      {
        path: 'users',
        loadComponent: () => import('./dashboard/components/users/users.component').then(m => m.UsersComponent)
      },
      {
        path: 'instructors',
        loadComponent: () => import('./dashboard/components/instructors/instructors.component').then(m => m.InstructorsComponent)
      },
      {
        path: 'courses',
        loadComponent: () => import('./dashboard/components/courses/courses.component').then(m => m.CoursesComponent)
      },
      {
        path: 'ai-sources',
        loadComponent: () => import('./dashboard/components/ai-sources/ai-sources.component').then(m => m.AiSourcesComponent)
      }
    ]
  }
];
