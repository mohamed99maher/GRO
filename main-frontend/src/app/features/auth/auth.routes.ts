import { Routes } from '@angular/router';
import { AuthLayout } from '../../layouts/auth-layout/auth-layout';
import { redirectAuthGuard } from './redirect-auth.guard';

export const authRoutes: Routes = [
  {
    path: '',
    component: AuthLayout,
    canActivate: [redirectAuthGuard],
    children: [
      {
        path: 'sign-in',
        loadComponent: () => import('./sign-in/sign-in').then(m => m.SignInComponent),
        title: 'Sign In'
      },
      {
        path: 'sign-up',
        loadComponent: () => import('./sign-up/sign-up').then(m => m.SignUpComponent),
        title: 'Sign Up'
      },
      {
        path: 'verify-email',
        loadComponent: () => import('./verify-email/verify-email').then(m => m.VerifyEmailComponent),
        title: 'Verify Email'
      },
      {
        path: 'forgot-password',
        loadComponent: () => import('./forgot-password/forgot-password').then(m => m.ForgotPasswordComponent),
        title: 'Forgot Password'
      },
      { path: '', redirectTo: 'sign-in', pathMatch: 'full' },
    ]
  }
];
