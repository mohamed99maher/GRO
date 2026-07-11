import { Component, OnInit, OnDestroy, inject, signal, computed } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-forgot-password',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.html',
  styleUrl: './forgot-password.scss'
})
export class ForgotPasswordComponent implements OnInit, OnDestroy {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly router = inject(Router);

  protected readonly step = signal<'request' | 'reset' | 'success'>('request');
  protected readonly loading = signal(false);
  protected readonly emailValid = signal(false);
  protected readonly passwordVisible = signal(false);
  protected readonly confirmPasswordVisible = signal(false);

  protected readonly password = signal('');
  protected readonly isMinLengthMet = computed(() => this.password().length >= 8);
  protected readonly hasNumberMet = computed(() => /\d/.test(this.password()));

  protected readonly redirectSeconds = signal(5);
  private redirectInterval: any;

  protected readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
    confirmPassword: ['', [Validators.required]],
  });

  ngOnInit(): void {
    // Watch email changes to show checkmark
    this.form.controls.email.valueChanges.subscribe(() => {
      this.emailValid.set(this.form.controls.email.valid);
    });

    // Watch password changes for strength hints
    this.form.controls.password.valueChanges.subscribe(val => {
      this.password.set(val || '');
    });
  }

  ngOnDestroy(): void {
    this.clearRedirectTimer();
  }

  protected togglePasswordVisibility(): void {
    this.passwordVisible.update(v => !v);
  }

  protected toggleConfirmPasswordVisibility(): void {
    this.confirmPasswordVisible.update(v => !v);
  }

  protected requestReset(): void {
    if (this.form.controls.email.invalid || this.loading()) return;
    this.loading.set(true);

    // Mock API request to send password reset link
    setTimeout(() => {
      this.loading.set(false);
      this.step.set('reset');
    }, 1200);
  }

  protected resetPassword(): void {
    const { password, confirmPassword } = this.form.getRawValue();
    if (!this.isMinLengthMet() || !this.hasNumberMet() || password !== confirmPassword || this.loading()) return;

    this.loading.set(true);

    // Mock API request to reset password
    setTimeout(() => {
      this.loading.set(false);
      this.step.set('success');
      this.startRedirectionCountdown();
    }, 1200);
  }

  protected navigateToLogin(): void {
    this.clearRedirectTimer();
    this.router.navigate(['/auth/sign-in']);
  }

  private startRedirectionCountdown(): void {
    this.redirectSeconds.set(5);
    this.redirectInterval = setInterval(() => {
      this.redirectSeconds.update(s => {
        if (s <= 1) {
          this.navigateToLogin();
          return 0;
        }
        return s - 1;
      });
    }, 1000);
  }

  private clearRedirectTimer(): void {
    if (this.redirectInterval) clearInterval(this.redirectInterval);
  }

  // Check if password and confirm password match
  protected passwordsMatch(): boolean {
    const { password, confirmPassword } = this.form.getRawValue();
    return password !== '' && password === confirmPassword;
  }
}
