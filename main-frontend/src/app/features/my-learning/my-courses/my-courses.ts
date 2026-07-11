import { Component, inject, OnInit, signal } from '@angular/core';
import { EnrollmentService } from '../../../core/services/Enrollment/enrollment-service';
import { EnrolledCourse } from '../../../core/models/enrolled-course';
import { EnrolledCourseCard } from './enrolled-course-card/enrolled-course-card';

@Component({
  selector: 'app-my-courses',
  imports: [EnrolledCourseCard],
  templateUrl: './my-courses.html',
  styleUrl: './my-courses.css',
})
export class MyCoursesComponent implements OnInit {
  private enrollmentService = inject(EnrollmentService);
  courses = signal<EnrolledCourse[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.enrollmentService.GetMyCourses().subscribe({
      next: (res) => {
        this.courses.set(res.data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
