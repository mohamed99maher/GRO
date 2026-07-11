import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  // Form definition
  readonly loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]]
  });

  // State management
  readonly errorMessage = signal<string | null>(null);
  readonly isLoading = signal<boolean>(false);
  readonly showPassword = signal<boolean>(false);

  // Assets
  readonly imgVuesaxLinearEyeSlash = "assets/2136e972d8d464c5f44bfa1214effd27209b1c78.svg";
  readonly imgVector = "assets/b119f60f8fa3d1c43e3159e233b6fea78b653ecd.svg"; // apple logo
  readonly imgGroup = "assets/9cefa4d7d3d1584400530f0e231febe86e034e1e.svg"; // GRO logo main
  readonly imgVector1 = "assets/1592ba02dc345029d76de0712fc73883df36f1ec.svg"; // GRO logo side
  readonly imgEllipse1 = "assets/80b73ff2beddedf6da5ff7be3cb4fec92a3698a9.svg"; // dot
  readonly imgVector14 = "assets/3b9b1c966856caa32aab1e2e2a6776a25f68b9a0.svg"; // blob 1
  readonly imgVector15 = "assets/e514e3063b5aa1690b5aad5f199013711cbfe7a0.svg"; // blob 2
  readonly imgVector13 = "assets/fc228c98520f61e98cd968b661debcb373d3427e.svg"; // blob 3
  readonly imgGroup1 = "assets/7bce90db1083e8586421c30dc929aeca2d87943a.svg"; // Google
  readonly imgLine15 = "assets/93f64258ad1a32b79b38955953a7f23037211da7.svg"; // line
  readonly imgVuesaxLinearSms = "assets/4f6273972d44173366fad670529e0d5460d5de44.svg"; // sms icon
  readonly imgVuesaxLinearTickCircle = "assets/81d60ffd72ec45102aac871069619b2153b2c8e6.svg"; // check
  readonly imgVuesaxLinearKey = "assets/ecdc8dac19ffb0c586bb4499950fa17b139e44b7.svg"; // key
  readonly imgVuesaxLinearArrowRight = "assets/76b24de6875a3ba7f5adf666d8f7e16a693fa4ec.svg"; // arrow

  togglePasswordVisibility() {
    this.showPassword.update(show => !show);
  }

  onSubmit() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const { email, password } = this.loginForm.value;
    if (!email || !password) return;

    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.authService.login(email, password).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.isLoading.set(false);
        this.errorMessage.set(err.error?.message || 'Invalid email or password. Please try again.');
      }
    });
  }
}
