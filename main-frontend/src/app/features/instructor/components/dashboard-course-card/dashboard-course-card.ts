import { Component, input } from '@angular/core';
import { DashboardCourse } from '../../interfaces/instructor-dashboard.interface';

@Component({
  selector: 'app-dashboard-course-card',
  standalone: true,
  templateUrl: './dashboard-course-card.html',
  styleUrl: './dashboard-course-card.css',
})
export class DashboardCourseCard {
  readonly course = input.required<DashboardCourse>();
}
