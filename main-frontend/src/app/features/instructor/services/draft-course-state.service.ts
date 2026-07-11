// store courseId and courseTitle
import { Injectable, signal } from '@angular/core';
import { CourseSection } from '../interfaces/instructor-dashboard.interface';

@Injectable({
  providedIn: 'root',
})
export class DraftCourseStateService {
  readonly courseId = signal<number | null>(null);
  readonly courseTitle = signal('');
  readonly sections = signal<CourseSection[]>([]);

  setDraft(courseId: number, courseTitle: string): void {
    this.courseId.set(courseId);
    this.courseTitle.set(courseTitle);
  }

  getCourseId() {
    return this.courseId();
  }

  getCourseTitle() {
    return this.courseTitle();
  }

  clear(): void {
    this.courseId.set(null);
    this.courseTitle.set('');
    this.sections.set([]);
  }

  setSections(sections: CourseSection[]): void {
    this.sections.set(sections);
  }

  addSection(section: CourseSection): void {
    this.sections.update((list) => [...list, section]);
  }

  getSections(): CourseSection[] {
    return this.sections();
  }
}
