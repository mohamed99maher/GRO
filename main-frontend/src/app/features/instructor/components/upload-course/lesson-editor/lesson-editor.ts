import { Component, input, output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InstructorCourseLevel } from '../../../interfaces/instructor-dashboard.interface';

@Component({
  selector: 'app-lesson-editor',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './lesson-editor.html',
  styleUrl: './lesson-editor.css',
})
export class LessonEditor {
  readonly level = input.required<InstructorCourseLevel>();
  readonly cancelLesson = output<void>();
  readonly addLesson = output<void>();
}
