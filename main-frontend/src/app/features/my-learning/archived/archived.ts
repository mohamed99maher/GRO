import { Component, inject, OnInit, signal } from '@angular/core';
import { CourseCard } from '../../../shared/ui/course-card/course-card';
import { CourseService } from '../../../core/services/Course/course-service';
import { CourseDto } from '../../../core/models/course';

@Component({
  selector: 'app-archived',
  imports: [CourseCard],
  templateUrl: './archived.html',
  styleUrl: './archived.css',
})
export class ArchivedComponent implements OnInit {
  private courseService = inject(CourseService);
  courses = signal<CourseDto[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.courseService.GetCourseBySearch({ pageSize: 12 }).subscribe({
      next: (res) => {
        this.courses.set(res.data.items);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
