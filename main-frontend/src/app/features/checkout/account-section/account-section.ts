import { Component, OnInit, inject, signal, Output, EventEmitter } from '@angular/core';
import { ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { GoogleAuthService } from '../../../core/services/google-auth';
import { CommonModule } from '@angular/common';
import { FormGroup } from '@angular/forms';
import { NonNullableFormBuilder } from '@angular/forms';
import { CheckoutIcons } from '../checkout-icons/checkout-icons';

@Component({
  selector: 'app-account-section',
  imports: [ReactiveFormsModule, RouterLink, CommonModule, CheckoutIcons],

  templateUrl: './account-section.html',
  styleUrl: './account-section.css',
})
export class AccountSection implements OnInit {
  //private fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly googleAuthService = inject(GoogleAuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(NonNullableFormBuilder);

  loading = signal(false);
  googleLoading = signal(false);
  error = signal<string | null>(null);
  passwordVisible = signal(false);

  // accountForm!: FormGroup;
  //@Output() onContinue = new EventEmitter<any>();
  accountForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
  });

  /*  constructor() {
   this.accountForm = this.fb.group({
      fullName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]] 
    });
  }*/
  ngOnInit(): void {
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
      this.error.set(
        this.authService.getErrorMessage(err, 'Google sign-up is unavailable right now'),
      );
    }
  }

  protected googleAuth(): void {
    this.error.set(null);
    this.googleLoading.set(true);

    try {
      this.googleAuthService.signIn(() => this.googleLoading.set(false));
    } catch (err) {
      this.googleLoading.set(false);
      this.error.set(
        this.authService.getErrorMessage(err, 'Google sign-up is unavailable right now'),
      );
    }
  }

  /* handleContinue() {
    if (this.accountForm.valid) {
      this.onContinue.emit(this.accountForm.value);
      
    }}*/
  handleContinue() {
    if (this.accountForm.invalid) return;

    this.loading.set(true);
    this.error.set(null);

    const { fullName, email, password } = this.accountForm.getRawValue();

    const normalizedEmail = email.trim();
    const normalizedFullName = fullName.trim();

    const fullNameParts = normalizedFullName.split(/\s+/).filter(Boolean);

    const firstName = fullNameParts[0] || '';
    const lastName = fullNameParts.slice(1).join(' ') || 'User';

    this.authService
      .register({
        fullName: normalizedFullName,
        firstName,
        lastName,
        email: normalizedEmail,
        userName: this.createUserName(normalizedEmail),
        password,
      })
      .subscribe({
        next: (res) => {
          this.loading.set(false);

          if (res.success) {
            this.router.navigate(['/auth/verify-email'], {
              queryParams: {
                email: normalizedEmail,
              },
            });

            return;
          }

          this.error.set(res.message);
        },

        error: (err) => {
          this.loading.set(false);

          this.error.set(this.authService.getErrorMessage(err, 'Registration failed'));
        },
      });
  }

  private createUserName(email: string): string {
    const localPart = email.split('@')[0] || 'gro_user';
    const normalized = localPart.replace(/[^a-zA-Z0-9._-]/g, '').slice(0, 50);

    return normalized.length >= 3 ? normalized : `${normalized}user`.slice(0, 50);
  }
}
