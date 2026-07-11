import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { NavbarService } from '../../../core/services/navbar.service';
import { RoadmapService } from '../../../core/services/roadmap.service';
import {
  RoadmapStep,
  RoadmapCourse,
  CurrentLesson,
  mapApiRoadmapToFrontend,
  LearningPathItem,
} from '../../../core/models/roadmap';
import { CurrentLessonCard } from './current-lesson-card/current-lesson-card';
import { RoadmapStepItem } from './roadmap-step-item/roadmap-step-item';

@Component({
  selector: 'app-roadmap-detail',
  imports: [CurrentLessonCard, RoadmapStepItem, RouterLink],
  templateUrl: './roadmap-detail.html',
  styleUrl: './roadmap-detail.css',
})
export class RoadmapDetail implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly roadmapService = inject(RoadmapService);
  private readonly navbarService = inject(NavbarService);

  protected loading = signal(true);
  protected error = signal<string | null>(null);
  protected categoryName = signal('');
  protected roadmapId = signal(0);
  protected steps = signal<RoadmapStep[]>([]);
  protected allPhasesCompleted = signal(false);
  protected isCompleted = signal(false);
  protected finalExamStatus = signal<string | null>(null);

  protected progressPercent = computed(() => {
    const steps = this.steps();
    if (!steps.length) return 0;
    const completed = steps.filter((s) => s.phaseStatus === 'Completed').length;
    return Math.round((completed / steps.length) * 100);
  });

  protected currentLesson = computed<CurrentLesson | null>(() => {
    const steps = this.steps();
    const currentStep = steps.find(
      (s) => s.phaseStatus !== 'Locked' && s.phaseStatus !== 'Completed',
    ) ?? steps[steps.length - 1];

    if (!currentStep) return null;

    const firstCourse = currentStep.courses[0];
    return {
      stepNumber: currentStep.stepNumber,
      totalSteps: steps.length,
      phaseName: currentStep.title,
      courseTitle: firstCourse?.title ?? currentStep.title,
      imageUrl: firstCourse?.imageUrl ?? '',
      courseId: firstCourse ? parseInt(firstCourse.id) : null,
    };
  });

  ngOnInit(): void {
    this.navbarService.setMode('default');

    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.error.set('Invalid roadmap ID');
      this.loading.set(false);
      return;
    }
    this.roadmapId.set(id);

    this.roadmapService.getLearningPaths().subscribe({
      next: (pathsRes) => {
        if (pathsRes.success) {
          const match = pathsRes.data.find((p) => p.id === id);
          if (match?.categoryName) {
            this.categoryName.set(match.categoryName);
          }
        }
      },
    });

    this.roadmapService.getRoadmapById(id).subscribe({
      next: (response) => {
        if (response.success && response.data) {
          const mapped = mapApiRoadmapToFrontend(response.data);
          if (!this.categoryName()) {
            this.categoryName.set(mapped.title || 'Roadmap');
          }
          this.steps.set(mapped.steps);
          this.allPhasesCompleted.set(mapped.allPhasesCompleted);
          this.isCompleted.set(mapped.isCompleted);
          this.finalExamStatus.set(mapped.finalExamStatus);
        } else {
          this.error.set(response.message || 'Failed to load roadmap');
        }
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.message || 'An error occurred');
        this.loading.set(false);
      },
    });
  }

  protected isStepLocked(_step: RoadmapStep): boolean {
    return false;
  }

  protected onAddToCart(course: RoadmapCourse): void {
    console.log('Add to cart:', course.title);
  }

  protected onSaveCourse(course: RoadmapCourse): void {
    console.log('Save course:', course.title);
  }

  protected onStartFinalExam(): void {
    const id = this.roadmapId();
    if (!id) return;
    this.roadmapService.generateFinalExam(id).subscribe({
      next: () => this.router.navigate(['/road-maps', id, 'final-exam']),
      error: () => this.router.navigate(['/road-maps', id, 'final-exam']),
    });
  }
}
