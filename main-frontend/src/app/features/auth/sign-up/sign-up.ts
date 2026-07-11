import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../../core/services/auth.service';
import { GoogleAuthService } from '../../../core/services/google-auth';

@Component({
  selector: 'app-sign-up',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './sign-up.html',
  styleUrl: './sign-up.scss',
})
export class SignUpComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly router = inject(Router);
  private readonly googleAuthService = inject(GoogleAuthService);

  protected readonly error = signal<string | null>(null);
  protected readonly loading = signal(false);
  protected readonly googleLoading = signal(false);
  protected readonly passwordVisible = signal(false);

  protected readonly password = signal('');
  protected readonly isMinLengthMet = computed(() => this.password().length >= 8);
  protected readonly hasNumberMet = computed(() => /\d/.test(this.password()));

  protected readonly form = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]], // Remove client-side minLength validator since we display/enforce custom dynamic checkmarks and do form.invalid checks. Wait, or we can keep it, but since we have custom requirements, let's keep it to keep validation aligned or just require it. Let's make password required, and in the submit button we can check form.valid and both conditions.
  });

  ngOnInit(): void {
    this.form.controls.password.valueChanges.subscribe((val) => {
      this.password.set(val || '');
    });

    try {
      this.googleAuthService.initialize((idToken) => {
        this.authService.googleLogin(idToken).subscribe({
          next: (res) => {
            this.googleLoading.set(false);

            if (res.success) {
              this.router.navigate(['/']);
              return;
            }

            this.error.set(res.message || 'Google sign-up failed');
          },
          error: (err) => {
            this.googleLoading.set(false);
            this.error.set(this.authService.getErrorMessage(err, 'Google sign-up failed'));
          },
        });
      });
    } catch (err) {
      this.error.set(this.authService.getErrorMessage(err, 'Google sign-up is unavailable right now'));
    }
  }

  protected togglePasswordVisibility(): void {
    this.passwordVisible.update((visible) => !visible);
  }

  protected onSubmit(): void {
    if (this.form.invalid || !this.isMinLengthMet() || !this.hasNumberMet()) return;

    this.error.set(null);
    this.loading.set(true);

    const { fullName, email, password } = this.form.getRawValue();
    const normalizedEmail = email.trim();
    const normalizedFullName = fullName.trim();
    const fullNameParts = normalizedFullName.split(/\s+/).filter(Boolean);
    const firstName = fullNameParts[0] || '';
    const lastName = fullNameParts.slice(1).join(' ') || 'User';

    this.authService.register({
      fullName: normalizedFullName,
      firstName,
      lastName,
      email: normalizedEmail,
      userName: this.createUserName(normalizedEmail),
      password,
    }).subscribe({
      next: (res) => {
        this.loading.set(false);

        if (res.success) {
          this.router.navigate(['/auth/verify-email'], { queryParams: { email: normalizedEmail } });
          return;
        }

        this.error.set(res.message || 'Registration failed');
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(this.authService.getErrorMessage(err, 'Registration failed'));
      },
    });
  }

  protected googleAuth(): void {
    this.error.set(null);
    this.googleLoading.set(true);

    try {
      this.googleAuthService.signIn(() => this.googleLoading.set(false));
    } catch (err) {
      this.googleLoading.set(false);
      this.error.set(this.authService.getErrorMessage(err, 'Google sign-up is unavailable right now'));
    }
  }

  private createUserName(email: string): string {
    const localPart = email.split('@')[0] || 'gro_user';
    const normalized = localPart.replace(/[^a-zA-Z0-9._-]/g, '').slice(0, 50);

    return normalized.length >= 3 ? normalized : `${normalized}user`.slice(0, 50);
  }
}
