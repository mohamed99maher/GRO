import { Component, computed, input, output } from '@angular/core';
import { InstructorMyCourse } from '../../../interfaces/instructor-dashboard.interface';
@Component({
  selector: 'app-instructor-course-card',
  standalone: true,
  templateUrl: './instructor-course-card.html',
  styleUrl: './instructor-course-card.css',
})
export class InstructorCourseCardComponent {
  readonly course = input.required<InstructorMyCourse>();
  readonly continueEditing = output<number>();

  readonly cancelReview = output<number>();

  readonly editCourse = output<number>();

  readonly restoreCourse = output<number>();

  readonly showMetrics = computed(
    () => this.course().status === 'published' || this.course().status === 'archived',
  );

  readonly badgeLabel = computed(() => {
    switch (this.course().status) {
      case 'under-review':
        return 'Under Review';
      case 'archived':
        return 'Archived';
      case 'draft':
        return 'Draft';
      default:
        return 'Published';
    }
  });

  continueEditingClicked(): void {
    this.continueEditing.emit(this.course().id);
  }

  cancelReviewClicked(): void {
    this.cancelReview.emit(this.course().id);
  }

  editCourseClicked(): void {
    this.editCourse.emit(this.course().id);
  }

  restoreCourseClicked(): void {
    this.restoreCourse.emit(this.course().id);
  }
}
