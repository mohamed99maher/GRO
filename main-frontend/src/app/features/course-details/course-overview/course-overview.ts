import { Component, Input } from '@angular/core';
import { CourseDetails } from '../../../core/models/course-details';

@Component({
  selector: 'app-course-overview',
  imports: [],
  templateUrl: './course-overview.html',
  styleUrl: './course-overview.css',
})
export class CourseOverview {
  @Input() course!: CourseDetails;
}
