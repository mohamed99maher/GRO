import { Component, computed, input, output, signal, inject } from '@angular/core';
import { Router } from '@angular/router';
import { RoadmapStep, RoadmapCourse } from '../../../../core/models/roadmap';

interface DocumentationRow {
  title: string;
  status: 'done' | 'assessment';
  link?: string;
}

@Component({
  selector: 'app-roadmap-step-item',
  imports: [],
  templateUrl: './roadmap-step-item.html',
  styleUrl: './roadmap-step-item.css',
})
export class RoadmapStepItem {
  readonly step = input.required<RoadmapStep>();
  readonly isLocked = input(false);
  readonly roadmapId = input<number>(0);

  readonly addToCart = output<RoadmapCourse>();
  readonly saveCourse = output<RoadmapCourse>();

  private readonly router = inject(Router);

  protected readonly collapsed = signal(false);

  protected hasMultipleCourses = computed(() => this.step().courses.length > 1);
  protected progressPercent = computed(() => {
    const stepData = this.step();
    if (stepData.phaseStatus === 'Completed') return 100;
    if (this.isLocked()) return 0;
    return Math.min((stepData.requiredCourseProgress ?? 0), 100);
  });

  protected documentationRows = computed<DocumentationRow[]>(() => {
    const stepData = this.step();
    const rows: DocumentationRow[] = [];

    if (stepData.externalCourses.length) {
      for (const ec of stepData.externalCourses) {
        rows.push({ title: ec.title, status: 'done', link: ec.externalLink });
      }
    } else if (stepData.skills.length) {
      for (const skill of stepData.skills) {
        rows.push({ title: skill, status: 'done' });
      }
    }

    if (!this.isLocked()) {
      rows.push({ title: `${stepData.title} Assessment`, status: 'assessment' });
    }

    return rows;
  });

  protected toggleCollapsed(): void {
    this.collapsed.update((value) => !value);
  }

  protected onAddToCart(): void {
    const course = this.step().courses[0];
    if (course) this.addToCart.emit(course);
  }

  protected onSave(): void {
    const course = this.step().courses[0];
    if (course) this.saveCourse.emit(course);
  }

  protected onChangeCourse(): void {
    console.log('Change course:', this.step().title);
  }

  protected onStartAssessment(): void {
    const id = this.roadmapId();
    const stepNumber = this.step().stepNumber;
    if (id) {
      this.router.navigate(['/road-maps', id, 'phase', stepNumber, 'quiz']);
    }
  }
}
