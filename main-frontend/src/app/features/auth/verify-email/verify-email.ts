import { Component, OnInit, OnDestroy, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-verify-email',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './verify-email.html',
  styleUrl: './verify-email.scss'
})
export class VerifyEmailComponent implements OnInit, OnDestroy {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly email = signal('user@example.com');
  protected readonly loading = signal(false);
  protected readonly isVerified = signal(false);
  
  // Timer for OTP resend (starting at 50s)
  protected readonly timerSeconds = signal(50);
  private timerInterval: any;

  // Redirection timer (5s)
  protected readonly redirectSeconds = signal(5);
  private redirectInterval: any;

  protected readonly form = this.fb.group({
    code: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
  });

  ngOnInit(): void {
    // Read email query param
    this.route.queryParams.subscribe(params => {
      if (params['email']) {
        this.email.set(params['email']);
      }
    });

    this.startResendTimer();
  }

  ngOnDestroy(): void {
    this.clearTimers();
  }

  protected startResendTimer(): void {
    this.timerSeconds.set(50);
    if (this.timerInterval) clearInterval(this.timerInterval);
    this.timerInterval = setInterval(() => {
      this.timerSeconds.update(s => {
        if (s <= 1) {
          clearInterval(this.timerInterval);
          return 0;
        }
        return s - 1;
      });
    }, 1000);
  }

  protected resendOtp(): void {
    if (this.timerSeconds() > 0) return;
    this.startResendTimer();
    // In a real application, call authentication service to resend the code here.
  }

  protected onSubmit(): void {
    if (this.form.invalid || this.loading() || this.isVerified()) return;

    this.loading.set(true);

    // Simulate verification API delay
    setTimeout(() => {
      this.loading.set(false);
      this.isVerified.set(true);
      this.clearTimers();
      this.startRedirectionCountdown();
    }, 1200);
  }

  protected navigateToLogin(): void {
    this.clearTimers();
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

  private clearTimers(): void {
    if (this.timerInterval) clearInterval(this.timerInterval);
    if (this.redirectInterval) clearInterval(this.redirectInterval);
  }

  // Format helper for resend timer: e.g. 00:50
  protected getFormattedTime(): string {
    const s = this.timerSeconds();
    return `00:${s < 10 ? '0' + s : s}`;
  }
}
