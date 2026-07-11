import { Component } from '@angular/core';
import { VerificationStepper } from '../../shared/verification-stepper/verification-stepper';
import { VerificationStepsCard } from './sections/verification-steps-card/verification-steps-card';
import { VerificationStep } from '../../interfaces/verification-step.interface';
import { inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-identity-verification',
  imports: [VerificationStepper, VerificationStepsCard],
  templateUrl: './identity-verification.html',
  styleUrl: './identity-verification.css',
})
export class IdentityVerification {
  readonly currentStep = 1;
  readonly totalSteps = 3;
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  readonly steps: VerificationStep[] = [
    {
      title: 'Verify Identity',
      description: 'Upload your ID and a live selfie.',
      icon: 'document',
    },
    {
      title: 'Upload CV & Intro Video',
      description: 'Share your experience and a short introduction video.',
      icon: 'camera',
    },
    {
      title: 'Document Review',
      description: "We're checking your information for accuracy and authenticity.",
      icon: 'shield',
    },
    {
      title: 'Start Creating',
      description: "You're ready to build and publish your first course.",
      icon: 'check',
    },
  ];

  startVerification() {
    this.router.navigate(['/instructor/identity']);
  }
}
