import { Component, inject, output } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-approved-to-teach',
  standalone: true,
  imports: [],
  templateUrl: './approved-to-teach.html',
  styleUrl: './approved-to-teach.css',
})
export class ApprovedToTeach {
  readonly backToHome = output<void>();
  private readonly router = inject(Router);

  openDashboard(): void {
    this.router.navigate(['/instructor/dashboard']);
  }
}
