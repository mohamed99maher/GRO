import { Component, output, inject } from '@angular/core';
import { VerificationStepper } from '../../../../shared/verification-stepper/verification-stepper';
import { Router } from '@angular/router';

@Component({
  selector: 'app-manual-review-step',
  standalone: true,
  imports: [VerificationStepper],
  templateUrl: './manual-review-step.html',
  styleUrl: './manual-review-step.css',
})
export class ManualReviewStep {
  readonly backToHome = output<void>();
  readonly contactSupport = output<void>();
  readonly currentStep = 2;
  readonly totalSteps = 3;
  private router = inject(Router);

  onContactSupport(): void {
    window.open(
      'https://mail.google.com/mail/?view=cm&fs=1&to=support@smartadaptivelearning.com',
      '_blank',
    );
  }

  onBackToHome(): void {
    this.router.navigate(['/']);
  }
}
