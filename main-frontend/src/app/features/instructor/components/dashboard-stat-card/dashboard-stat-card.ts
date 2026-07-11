import { Component, input } from '@angular/core';
import { DashboardStat } from '../../interfaces/instructor-dashboard.interface';

@Component({
  selector: 'app-dashboard-stat-card',
  standalone: true,
  templateUrl: './dashboard-stat-card.html',
  styleUrl: './dashboard-stat-card.css',
})
export class DashboardStatCard {
  readonly stat = input.required<DashboardStat>();
}
