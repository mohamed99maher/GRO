import { Component, output, inject } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-submission-rejected',
  standalone: true,
  imports: [],
  templateUrl: './submission-rejected.html',
  styleUrl: './submission-rejected.css',
})
export class SubmissionRejected {
  readonly backToHome = output<void>();
  readonly contactSupport = output<void>();
  private router = inject(Router);

  onBackToHome(): void {
    this.router.navigate(['/']);
  }

  onContactSupport(): void {
    window.location.href = 'mailto:support@smartadaptivelearning.com';
  }
}
