import { Component, Input, Output, EventEmitter, signal } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';
import { CourseItem } from '../../courses.component';
import { AdminCourseDetailDto } from '../../../../../services/admin-api.service';

@Component({
  selector: 'app-course-details',
  templateUrl: './course-details.component.html',
  imports: [CommonModule, NgClass],
  standalone: true,
  host: { class: 'w-full' }
})
export class CourseDetailsComponent {
  @Input() course!: CourseItem | null;
  @Input() detail: AdminCourseDetailDto | null = null;
  @Output() back = new EventEmitter<void>();
  @Output() statusChanged = new EventEmitter<'In Review' | 'RC - Changes' | 'Approve' | 'Reject'>();

  readonly reviewFeedbackNotes = signal<string>('');
  readonly expandedModules = signal<Set<number>>(new Set());

  toggleModule(index: number) {
    const set = new Set(this.expandedModules());
    if (set.has(index)) set.delete(index); else set.add(index);
    this.expandedModules.set(set);
  }

  isModuleExpanded(index: number): boolean {
    return this.expandedModules().has(index);
  }

  get totalSections(): number {
    return this.detail?.modules?.length ?? 0;
  }

  get totalLessons(): number {
    const d = this.detail;
    if (!d) return 0;
    return d.modules.reduce((sum, m) => sum + m.lectures.length, 0);
  }

  get lessonCountText(): string {
    const n = this.totalLessons;
    return `${n} lesson${n !== 1 ? 's' : ''}`;
  }

  get durationHours(): number {
    if (!this.detail) return 0;
    return Math.round(this.detail.totalDurationInMinutes / 60);
  }

  formatDuration(minutes: number): string {
    const h = Math.floor(minutes / 60);
    const m = minutes % 60;
    if (h > 0) return `${h}h ${m}m`;
    return `${m}m`;
  }

  onBack() {
    this.back.emit();
  }

  setCourseReviewStatus(status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject') {
    this.statusChanged.emit(status);
  }
}
