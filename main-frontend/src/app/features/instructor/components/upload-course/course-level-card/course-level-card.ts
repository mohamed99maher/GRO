import { Component, input, output } from '@angular/core';
import {
  InstructorCourseLevel,
  InstructorLesson,
} from '../../../interfaces/instructor-dashboard.interface';
import { LessonEditor } from '../lesson-editor/lesson-editor';
import { UploadDropzoneComponent } from '../../identity-verification/sections/upload-dropzone/upload-dropzone';
import { DropzoneIcon } from '../../identity-verification/instructor-models/dropzone-icon';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-course-level-card',
  standalone: true,
  imports: [LessonEditor, UploadDropzoneComponent, FormsModule],
  templateUrl: './course-level-card.html',
  styleUrl: './course-level-card.css',
})
export class CourseLevelCard {
  readonly level = input.required<InstructorCourseLevel>();
  readonly levelIndex = input.required<number>();
  readonly toggleLevel = output<number>();
  readonly deleteLevel = output<number>();
  readonly addLesson = output<number>();
  readonly cancelLesson = output<number>();
  readonly editLesson = output<{ levelId: number; lessonId: number }>();
  readonly deleteLesson = output<{ levelId: number; lessonId: number }>();
  readonly toggleLesson = output<{ levelId: number; lessonId: number }>();

  readonly showLessonEditor = output<number>();

  readonly uploadIcon = DropzoneIcon.Camera;

  readonly saveLesson = output<{
    levelId: number;
    lessonId: number;
  }>();

  readonly cancelEditLesson = output<{
    levelId: number;
    lessonId: number;
  }>();

  lessonTitle(index: number, lesson: InstructorLesson): string {
    return `${index + 1}: ${lesson.title}`;
  }

  readonly uploadLesson = output<{
    levelId: number;
    lessonId: number;
    file: File;

    startUpload: () => void;
    completeUpload: () => void;
    resetUpload: () => void;
  }>();
}
