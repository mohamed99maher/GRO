import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { InstructorSidebar } from '../../../shared/instructor-sidebar/instructor-sidebar';
import { DashboardWelcomeCard } from '../../../shared/dashboard-welcome-card/dashboard-welcome-card';
// import { InstructorNavItem } from '../../../interfaces/instructor-nav-item';
import { InstructorNavItem } from '../../../interfaces/instructor-dashboard.interface';

@Component({
  selector: 'app-review-submitted',
  standalone: true,
  imports: [RouterLink, InstructorSidebar, DashboardWelcomeCard],
  templateUrl: './review-submitted.html',
  styleUrl: './review-submitted.css',
})
export class ReviewSubmitted {
  readonly sidebarCollapsed = signal(false);
  readonly pageTitle = 'Course Content';
  readonly pageSubtitle = 'Organize And Structure Your Course Syllabus.';

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses' },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard', active: true },
  ];

  toggleSidebar(): void {
    this.sidebarCollapsed.update((collapsed) => !collapsed);
  }
}
