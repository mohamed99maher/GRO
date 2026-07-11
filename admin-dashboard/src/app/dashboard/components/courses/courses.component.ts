import { Component, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';

import { CourseListComponent } from './components/course-list/course-list.component';
import { CourseDetailsComponent } from './components/course-details/course-details.component';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { AdminApiService, AdminCourseListItemDto, AdminCourseDetailDto } from '../../../services/admin-api.service';

export interface CourseItem {
  id: number;
  instructorName: string;
  instructorEmail: string;
  courseName: string;
  date: string;
  category: string;
  status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject';
  avatarUrl: string;
}

@Component({
  selector: 'app-courses',
  templateUrl: './courses.component.html',
  imports: [
    CommonModule,
    CourseListComponent,
    CourseDetailsComponent,
    SpinnerComponent
  ],
  standalone: true,
  host: { class: 'w-full' }
})
export class CoursesComponent implements OnInit {
  private readonly api = inject(AdminApiService);
  readonly imgUserAvatar = 'assets/9e8b842c14a04d7027e96eaba8efc9cb52d09d67.png';

  readonly selectedCourseForReview = signal<CourseItem | null>(null);
  readonly courseDetail = signal<AdminCourseDetailDto | null>(null);
  readonly coursesList = signal<CourseItem[]>([]);
  readonly loading = signal(true);;

  ngOnInit() {
    this.loadCourses();
  }

  private loadCourses() {
    this.loading.set(true);
    this.api.getAdminCourses({ status: 'In Review' }).subscribe({
      next: res => { this.coursesList.set(res.items as CourseItem[]); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  openCourseReview(course: CourseItem) {
    this.selectedCourseForReview.set(course);
    this.courseDetail.set(null);
    this.api.getCourseDetail(course.id).subscribe(d => this.courseDetail.set(d));
  }

  closeCourseReview() {
    this.selectedCourseForReview.set(null);
    this.courseDetail.set(null);
  }

  updateCourseStatus(courseId: number, status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject') {
    this.api.updateCourseStatus(courseId, { status }).subscribe(() => {
      this.coursesList.update(list => 
        list.map(c => c.id === courseId ? { ...c, status } : c)
      );
      const selected = this.selectedCourseForReview();
      if (selected && selected.id === courseId) {
        this.selectedCourseForReview.set({ ...selected, status });
      }
    });
  }

  setCourseReviewStatus(status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject') {
    const course = this.selectedCourseForReview();
    if (!course) return;
    this.updateCourseStatus(course.id, status);
    this.selectedCourseForReview.set(null);
  }
}
