import { Component, output, inject } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-not-eligible',
  standalone: true,
  templateUrl: './not-eligible.html',
  styleUrl: './not-eligible.css',
})
export class NotEligible {
  readonly backToHome = output<void>();
  private router = inject(Router);

  onBackToHome(): void {
    this.router.navigate(['/']);
  }
}
