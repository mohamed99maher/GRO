import { Component, computed, signal, inject, OnInit } from '@angular/core';
import {
  CourseLeaderboardRow,
  InstructorNavItem,
  InstructorStatCard,
  InstructorOverviewResponse,
  CourseLeaderboardEntry,
} from '../../../interfaces/instructor-dashboard.interface';
import { InstructorSidebar } from '../../../shared/instructor-sidebar/instructor-sidebar';
import { DashboardWelcomeCard } from '../../../shared/dashboard-welcome-card/dashboard-welcome-card';
import { OverviewStatCard } from '../overview-stat-card/overview-stat-card';
import { InstructorSearchBar } from '../instructor-search-bar/instructor-search-bar';
import { LeaderboardTable } from '../leaderboard-table/leaderboard-table';
import { InstructorApiService } from '../../../services/instructor-api.service';

@Component({
  selector: 'app-instructor-overview',
  standalone: true,
  imports: [
    InstructorSidebar,
    DashboardWelcomeCard,
    OverviewStatCard,
    InstructorSearchBar,
    LeaderboardTable,
  ],
  templateUrl: './instructor-overview.html',
  styleUrl: './instructor-overview.css',
})
export class InstructorOverview implements OnInit {
  private readonly api = inject(InstructorApiService);

  readonly sidebarCollapsed = signal(false);
  readonly searchTerm = signal('');
  readonly pageTitle = 'Dashboard';

  readonly overviewData = signal<InstructorOverviewResponse | null>(null);
  readonly leaderboardData = signal<CourseLeaderboardEntry[]>([]);

  readonly pageSubtitle = computed(() => {
    const data = this.overviewData();
    return data ? `Welcome back, ${data.firstName}` : 'Loading dashboard data...';
  });

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview', active: true },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses' },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard' },
  ];

  readonly stats = computed<InstructorStatCard[]>(() => {
    const data = this.overviewData();
    if (!data) return [];
    return [
      { label: 'Total Courses', value: String(data.totalCourses), icon: 'courses' },
      { label: 'Average Rating', value: data.averageRating.toFixed(1), icon: 'rating' },
      { label: 'Total Students', value: data.totalStudents.toLocaleString(), icon: 'students' },
      { label: 'Total Earnings', value: `${data.totalEarnings.toLocaleString()} L.E`, icon: 'earnings' },
    ];
  });

  readonly leaderboard = computed<CourseLeaderboardRow[]>(() =>
    this.leaderboardData().map((entry) => ({
      rank: entry.rank,
      courseName: entry.courseName,
      students: entry.students,
      rating: entry.rating.toFixed(1),
      earnings: `${entry.earnings.toLocaleString()} L.E`,
    })),
  );

  readonly filteredLeaderboard = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    if (!term) return this.leaderboard();

    return this.leaderboard().filter((row) => row.courseName.toLowerCase().includes(term));
  });

  ngOnInit(): void {
    this.api.getOverview().subscribe({
      next: (res) => {
        if (res.success) {
          this.overviewData.set(res.data);
        }
      },
      error: console.error,
    });

    this.api.getCourseLeaderboard().subscribe({
      next: (res) => {
        if (res.success) {
          this.leaderboardData.set(res.data);
        }
      },
      error: console.error,
    });
  }

  toggleSidebar(): void {
    this.sidebarCollapsed.update((collapsed) => !collapsed);
  }
}
