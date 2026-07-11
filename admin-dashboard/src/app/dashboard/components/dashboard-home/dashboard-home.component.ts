import { Component, signal, computed, Output, EventEmitter, inject, OnInit } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';
import { AdminApiService, DashboardStatsDto, ActivityDto } from '../../../services/admin-api.service';

@Component({
  selector: 'app-dashboard-home',
  templateUrl: './dashboard-home.component.html',
  imports: [CommonModule, NgClass],
  standalone: true,
  host: { class: 'w-full' }
})
export class DashboardHomeComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  @Output() navigate = new EventEmitter<'dashboard' | 'users' | 'instructors' | 'courses' | 'ai-sources'>();

  readonly activeTab = signal<'instructor' | 'student' | 'ai'>('instructor');
  readonly stats = signal<DashboardStatsDto | null>(null);
  readonly activities = signal<ActivityDto[]>([]);

  // Current activities based on tab
  readonly currentActivities = computed(() => {
    return this.activities().filter(a => a.type === this.activeTab());
  });

  ngOnInit() {
    this.api.getDashboardStats().subscribe(s => this.stats.set(s));
    this.api.getActivities().subscribe(a => this.activities.set(a));
  }

  selectTab(tab: 'instructor' | 'student' | 'ai') {
    this.activeTab.set(tab);
  }

  onQuickAction(item: 'dashboard' | 'users' | 'instructors' | 'courses' | 'ai-sources') {
    this.navigate.emit(item);
  }
}
