import { Component, input } from '@angular/core';
import { DashboardActivity } from '../../interfaces/instructor-dashboard.interface';

@Component({
  selector: 'app-dashboard-activity-list',
  standalone: true,
  templateUrl: './dashboard-activity-list.html',
  styleUrl: './dashboard-activity-list.css',
})
export class DashboardActivityList {
  readonly activities = input.required<DashboardActivity[]>();
}
