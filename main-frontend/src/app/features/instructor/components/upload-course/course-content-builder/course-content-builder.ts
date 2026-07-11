import { Component, computed, inject, signal, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  CourseSection,
  InstructorCourseLevel,
  InstructorNavItem,
} from '../../../interfaces/instructor-dashboard.interface';
import { VerificationStepper } from '../../../shared/verification-stepper/verification-stepper';
import { InstructorSidebar } from '../../../shared/instructor-sidebar/instructor-sidebar';
import { DashboardWelcomeCard } from '../../../shared/dashboard-welcome-card/dashboard-welcome-card';
import { CourseLevelCard } from '../course-level-card/course-level-card';
import { InstructorApiService } from '../../../services/instructor-api.service';
import { DraftCourseStateService } from '../../../services/draft-course-state.service';
import { UpdateLectureRequest } from '../../../models/update-lecture';

@Component({
  selector: 'app-course-content-builder',
  standalone: true,
  imports: [
    RouterLink,
    VerificationStepper,
    InstructorSidebar,
    DashboardWelcomeCard,
    CourseLevelCard,
  ],
  templateUrl: './course-content-builder.html',
  styleUrl: './course-content-builder.css',
})
export class CourseContentBuilder {
  readonly sidebarCollapsed = signal(false);
  readonly pageTitle = 'Course Content';
  readonly pageSubtitle = 'Organize And Structure Your Course Syllabus.';
  readonly courseName = computed(() => this.draftState.getCourseTitle());

  readonly isEditingCourseName = signal(false);
  readonly draftCourseName = signal('');

  private nextLessonId = 1;

  private courseNameBlurTimeout: ReturnType<typeof setTimeout> | undefined;

  startEditingCourseName(): void {
    this.draftCourseName.set(this.draftState.getCourseTitle());
    this.isEditingCourseName.set(true);
  }

  saveCourseName(): void {
    clearTimeout(this.courseNameBlurTimeout);
    const title = this.draftCourseName().trim();
    if (!title) return;
    const courseId = this.draftState.getCourseId();
    if (!courseId) return;
    this.api.updateDraftCourse(courseId, { title }).subscribe({
      next: (res) => {
        if (!res.success) return;
        this.draftState.courseTitle.set(title);
        this.isEditingCourseName.set(false);
      },
    });
  }

  onCourseNameBlur(): void {
    this.courseNameBlurTimeout = setTimeout(() => {
      this.isEditingCourseName.set(false);
    }, 200);
  }

  cancelEditCourseName(): void {
    clearTimeout(this.courseNameBlurTimeout);
    this.isEditingCourseName.set(false);
  }

  private formatFileSize(bytes: number): string {
    if (bytes < 1024) return bytes + ' B';
    if (bytes < 1024 * 1024) return (bytes / 1024).toFixed(1) + ' KB';
    return (bytes / (1024 * 1024)).toFixed(0) + ' MB';
  }

  private readonly api = inject(InstructorApiService);
  private readonly draftState = inject(DraftCourseStateService);

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses' },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard', active: true },
  ];

  readonly levels = signal<InstructorCourseLevel[]>(
    this.draftState
      .getSections()
      .map((section) => this.createLevel(section.moduleId, section.title, section.displayOrder)),
  );

  private createLevel(
    moduleId: number,
    title: string,
    displayOrder: number,
  ): InstructorCourseLevel {
    return {
      id: moduleId,
      title,
      displayOrder,

      expanded: true,

      lessons: [],

      isAddingLesson: true,

      draftLesson: {
        title: '',
        access: 'paid',
      },
    };
  }

  toggleSidebar(): void {
    this.sidebarCollapsed.update((collapsed) => !collapsed);
  }

  toggleLevel(levelId: number): void {
    this.levels.update((levels) =>
      levels.map((level) =>
        level.id === levelId ? { ...level, expanded: !level.expanded } : level,
      ),
    );
  }

  deleteLevel(levelId: number): void {
    this.api.deleteModule(levelId).subscribe({
      next: (res) => {
        if (!res.success) return;

        this.levels.update((levels) => levels.filter((level) => level.id !== levelId));
      },

      error: (err) => {
        console.error(err);
      },
    });
  }

  addLesson(levelId: number): void {
    console.count('ADD LESSON CLICKED');
    console.log('levelId =>', levelId);

    const level = this.levels().find((x) => x.id === levelId);

    console.log('Level =>', level);

    if (!level) return;

    const title = level.draftLesson.title.trim();

    if (!title) return;

    const request = {
      moduleId: level.id,
      title,
      videoUrl: '',
      isFreePreview: level.draftLesson.access === 'free',
      durationInMinutes: 1,
      displayOrder: level.lessons.length + 1,
      fullTranscript: '',
      summaryPointsJson: '',
    };

    console.log('Request =>', request);

    this.api.createDraftLecture(request).subscribe({
      next: (res) => {
        console.log('Response =>', res);

        if (!res.success) return;

        this.levels.update((levels) =>
          levels.map((item) => {
            if (item.id !== levelId) return item;

            return {
              ...item,
              expanded: true,
              lessons: [
                ...item.lessons,
                {
                  id: res.data.lectureId,
                  title,
                  access: item.draftLesson.access,

                  expanded: true,

                  isEditing: false,

                  editDraft: {
                    title,
                    access: item.draftLesson.access,
                  },

                  uploadState: 'empty',
                  uploadProgress: 0,

                  videoUrl: '',
                  durationInMinutes: 1,
                  displayOrder: item.lessons.length + 1,
                  fullTranscript: '',
                  summaryPointsJson: '',
                },
              ],
              isAddingLesson: false,

              draftLesson: {
                title: '',
                access: 'paid',
              },
            };
          }),
        );
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  cancelLesson(levelId: number): void {
    this.levels.update((levels) =>
      levels.map((level) =>
        level.id === levelId
          ? {
              ...level,

              isAddingLesson: false,

              draftLesson: {
                title: '',
                access: 'paid',
              },
            }
          : level,
      ),
    );
  }

  toggleLesson(levelId: number, lessonId: number): void {
    this.levels.update((levels) =>
      levels.map((level) =>
        level.id === levelId
          ? {
              ...level,
              lessons: level.lessons.map((lesson) =>
                lesson.id === lessonId ? { ...lesson, expanded: !lesson.expanded } : lesson,
              ),
            }
          : level,
      ),
    );
  }

  deleteLesson(levelId: number, lessonId: number): void {
    this.api.deleteLecture(lessonId).subscribe({
      next: (res) => {
        if (!res.success) return;

        this.levels.update((levels) =>
          levels.map((level) =>
            level.id === levelId
              ? {
                  ...level,
                  lessons: level.lessons.filter((lesson) => lesson.id !== lessonId),
                }
              : level,
          ),
        );
      },

      error: (err) => {
        console.error(err);
      },
    });
  }

  addSection() {
    const courseId = this.draftState.getCourseId();

    if (!courseId) return;

    const displayOrder = this.levels().length + 1;

    this.api
      .createModule({
        title: `Section ${displayOrder}`,

        courseId,

        displayOrder,
      })
      .subscribe({
        next: (res) => {
          console.log('Create Module Response =>', res);

          if (!res.success) return;

          const newSection: CourseSection = {
            moduleId: res.data.id,
            title: res.data.title,
            displayOrder: res.data.displayOrder,
            lessons: 0,
          };

          this.draftState.addSection(newSection);

          const level = this.createLevel(
            newSection.moduleId,
            newSection.title,
            newSection.displayOrder,
          );

          level.isAddingLesson = true;

          this.levels.update((levels) => [...levels, level]);
        },
      });
  }

  showLessonEditor(levelId: number): void {
    console.log('SHOW LESSON EDITOR =>', levelId);

    this.levels.update((levels) =>
      levels.map((level) =>
        level.id === levelId
          ? {
              ...level,
              isAddingLesson: true,
            }
          : level,
      ),
    );

    const level = this.levels().find((x) => x.id === levelId);

    console.log('AFTER UPDATE =>', level);
  }

  uploadLesson(
    levelId: number,
    lessonId: number,
    file: File,
    startUpload: () => void,
    completeUpload: () => void,
    resetUpload: () => void,
  ) {
    startUpload();

    this.api.uploadLectureVideo(file).subscribe({
      next: (uploadRes) => {
        if (!uploadRes.success) {
          resetUpload();
          return;
        }

        const level = this.levels().find((x) => x.id === levelId);

        if (!level) {
          resetUpload();
          return;
        }

        const lesson = level.lessons.find((x) => x.id === lessonId);

        if (!lesson) {
          resetUpload();
          return;
        }

        const body: UpdateLectureRequest = {
          title: lesson.title,
          videoUrl: uploadRes.data.videoUrl,
          isFreePreview: lesson.access === 'free',
          durationInMinutes: Math.ceil(uploadRes.data.durationInSeconds / 60),
          displayOrder: level.lessons.findIndex((x) => x.id === lessonId) + 1,
          fullTranscript: '',
          summaryPointsJson: '[]',
        };

        this.api.updateLecture(lessonId, body).subscribe({
          next: () => {
            completeUpload();

            this.levels.update((levels) =>
              levels.map((l) =>
                l.id !== levelId
                  ? l
                  : {
                      ...l,
                      lessons: l.lessons.map((item) =>
                        item.id !== lessonId
                          ? item
                          : {
                              ...item,
                              videoUrl: uploadRes.data.videoUrl,
                              durationInMinutes: Math.ceil(uploadRes.data.durationInSeconds / 60),
                              fileSize: this.formatFileSize(file.size),
                              uploadState: 'success',
                              uploadProgress: 100,
                            },
                      ),
                    },
              ),
            );
          },

          error: () => {
            resetUpload();
          },
        });
      },

      error: () => {
        resetUpload();
      },
    });
  }

  editLesson(levelId: number, lessonId: number): void {
    this.levels.update((levels) =>
      levels.map((level) =>
        level.id !== levelId
          ? level
          : {
              ...level,
              lessons: level.lessons.map((lesson) =>
                lesson.id !== lessonId
                  ? lesson
                  : {
                      ...lesson,
                      isEditing: true,
                      draftTitle: lesson.title,
                      draftAccess: lesson.access,
                    },
              ),
            },
      ),
    );
  }

  cancelEditLesson(levelId: number, lessonId: number): void {
    this.levels.update((levels) =>
      levels.map((level) =>
        level.id !== levelId
          ? level
          : {
              ...level,
              lessons: level.lessons.map((lesson) =>
                lesson.id !== lessonId
                  ? lesson
                  : {
                      ...lesson,
                      isEditing: false,
                    },
              ),
            },
      ),
    );
  }

  saveLesson(levelId: number, lessonId: number): void {
    const level = this.levels().find((l) => l.id === levelId);

    if (!level) return;

    const lesson = level.lessons.find((l) => l.id === lessonId);

    if (!lesson) return;

    const request = {
      title: lesson.draftTitle!,
      videoUrl: lesson.videoUrl,
      isFreePreview: lesson.access === 'free',
      durationInMinutes: lesson.durationInMinutes,
      displayOrder: lesson.displayOrder,
      fullTranscript: lesson.fullTranscript,
      summaryPointsJson: lesson.summaryPointsJson,
    };

    this.api.updateLecture(lesson.id, request).subscribe((res) => {
      if (!res.success) return;

      this.levels.update((levels) =>
        levels.map((level) =>
          level.id !== levelId
            ? level
            : {
                ...level,
                lessons: level.lessons.map((item) =>
                  item.id !== lessonId
                    ? item
                    : {
                        ...item,
                        title: item.draftTitle!,
                        isEditing: false,
                      },
                ),
              },
        ),
      );
    });
  }
}
