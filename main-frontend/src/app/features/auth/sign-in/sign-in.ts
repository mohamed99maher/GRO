import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ActivatedRoute } from '@angular/router';

import { AuthService } from '../../../core/services/auth.service';
import { CartService } from '../../../core/services/cart.service';
import { GoogleAuthService } from '../../../core/services/google-auth';

@Component({
  selector: 'app-sign-in',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './sign-in.html',
  styleUrl: './sign-in.scss',
})
export class SignInComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly googleAuthService = inject(GoogleAuthService);

  protected readonly error = signal<string | null>(null);
  protected readonly messageType = signal<'success' | 'error'>('success');
  protected readonly loading = signal(false);
  protected readonly googleLoading = signal(false);
  protected readonly passwordVisible = signal(false);
  protected readonly emailValid = signal(false);

  private readonly cartService = inject(CartService);

  protected readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
  });

  ngOnInit(): void {
    this.form.controls.email.valueChanges.subscribe(() => {
      this.emailValid.set(this.form.controls.email.valid);
    });

    try {
      this.googleAuthService.initialize((idToken) => {
        this.authService.googleLogin(idToken).subscribe({
          next: (res) => {
            this.googleLoading.set(false);

            if (res.success) {
              const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? '/';
              this.cartService.syncGuestCart().subscribe({
                next: () => this.router.navigateByUrl(returnUrl),
                error: () => this.router.navigateByUrl(returnUrl),
              });
              return;
            }

            this.error.set(res.message || 'Google sign-in failed');
            this.messageType.set('error');
          },
          error: (err) => {
            this.googleLoading.set(false);
            this.error.set(this.authService.getErrorMessage(err, 'Google sign-in failed'));
            this.messageType.set('error');
          },
        });
      });
    } catch (err) {
      this.error.set(this.authService.getErrorMessage(err, 'Google sign-in is unavailable right now'));
      this.messageType.set('error');
    }
  }

  protected googleAuth(): void {
    this.error.set(null);
    this.googleLoading.set(true);

    try {
      this.googleAuthService.signIn(() => this.googleLoading.set(false));
    } catch (err) {
      this.googleLoading.set(false);
      this.error.set(this.authService.getErrorMessage(err, 'Google sign-in is unavailable right now'));
      this.messageType.set('error');
    }
  }

  protected togglePasswordVisibility(): void {
    this.passwordVisible.update((visible) => !visible);
  }

  protected onSubmit(): void {
    if (this.form.invalid) return;

    this.error.set(null);
    this.loading.set(true);

    const { email, password } = this.form.getRawValue();

    this.authService.login({ email, password }).subscribe({
      next: (res) => {
        this.loading.set(false);

        if (res.success) {
          this.error.set('Login successful!');
          this.messageType.set('success');

          const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') ?? '/';
          this.cartService.syncGuestCart().subscribe({
            next: () => {
              this.router.navigateByUrl(returnUrl);
            },
            error: () => {
              this.router.navigateByUrl(returnUrl);
            },
          });
        } else {
          this.error.set(res.message || 'Login failed');
          this.messageType.set('error');
        }
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(this.authService.getErrorMessage(err, 'Login failed'));
        this.messageType.set('error');
      },
    });
  }
}