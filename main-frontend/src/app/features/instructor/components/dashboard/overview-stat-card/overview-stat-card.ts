import { Component, input } from '@angular/core';
import { InstructorStatCard } from '../../../interfaces/instructor-dashboard.interface';

@Component({
  selector: 'app-overview-stat-card',
  standalone: true,
  templateUrl: './overview-stat-card.html',
  styleUrl: './overview-stat-card.css',
})
export class OverviewStatCard {
  readonly stat = input.required<InstructorStatCard>();
}
