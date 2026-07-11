import { Component, input } from '@angular/core';

@Component({
  selector: 'app-dashboard-welcome-card',
  standalone: true,
  templateUrl: './dashboard-welcome-card.html',
  styleUrl: './dashboard-welcome-card.css',
})
export class DashboardWelcomeCard {
  readonly title = input.required<string>();
  readonly subtitle = input.required<string>();
}
