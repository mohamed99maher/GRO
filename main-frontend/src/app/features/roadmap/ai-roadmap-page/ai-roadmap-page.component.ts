import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { RoadmapResultsCardComponent } from '../roadmap-results-card/roadmap-results-card.component';
import { SectionHeadingComponent } from '../../../shared/ui/section-heading/section-heading.component';
import { RoadmapStepCardComponent } from '../roadmap-step-card/roadmap-step-card.component';
import { PricingFooterComponent } from '../pricing-footer/pricing-footer.component';
import { RoadmapStep, RoadmapCourse, RoadmapPricingSummary, mapApiRoadmapToFrontend } from '../../../core/models/roadmap';
import { RoadmapService } from '../../../core/services/roadmap.service';

@Component({
  selector: 'app-ai-roadmap-page',
  standalone: true,
  imports: [
    RoadmapResultsCardComponent,
    SectionHeadingComponent,
    RoadmapStepCardComponent,
    PricingFooterComponent
  ],
  templateUrl: './ai-roadmap-page.component.html',
  styleUrls: ['./ai-roadmap-page.component.css']
})
export class AiRoadmapPageComponent implements OnInit {
  private router = inject(Router);
  private roadmapService = inject(RoadmapService);

  loading = signal(true);
  error = signal<string | null>(null);
  roadmapId = signal<number | null>(null);
  steps = signal<RoadmapStep[]>([]);
  pricingSummary = signal<RoadmapPricingSummary | null>(null);

  showPricingFooter = computed(() => {
    const totalCourses = this.steps().reduce((sum, s) => sum + s.courses.length, 0);
    return totalCourses > 1 && this.pricingSummary() !== null;
  });

  roadmapTitle = signal('Your AI Roadmap Is Ready');
  studentLevel = signal('');
  coursesCount = signal('00 Courses');
  lastExamScore = signal('');

  ngOnInit(): void {
    this.roadmapService.getRoadmap().subscribe({
      next: (response) => {
        if (response.success && response.data) {
          const mapped = mapApiRoadmapToFrontend(response.data);
          this.roadmapId.set(mapped.id);
          this.steps.set(mapped.steps);
          this.pricingSummary.set(mapped.pricingSummary);
          this.roadmapTitle.set(mapped.title || 'Your AI Roadmap Is Ready');
          this.studentLevel.set(mapped.studentLevel ?? '');
          this.coursesCount.set(mapped.pricingSummary.coursesCount);
          this.lastExamScore.set(mapped.lastExamScore != null ? `${mapped.lastExamScore}%` : '');
        } else {
          this.error.set(response.message || 'Failed to load roadmap');
        }
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.message || 'An error occurred while loading the roadmap');
        this.loading.set(false);
      }
    });
  }

  onReviewTest(): void {
    this.router.navigate(['/road-maps', 'test-review']);
  }

  onViewDetails(): void {
    const id = this.roadmapId();
    if (id) {
      this.router.navigate(['/road-maps', id]);
    }
  }

  onChangeStep(updatedStep: RoadmapStep): void {
    this.steps.update(steps =>
      steps.map(s => s.stepNumber === updatedStep.stepNumber ? updatedStep : s)
    );
  }

  onAddToCart(course: RoadmapCourse): void {
    console.log('Add to cart:', course.title);
  }

  onSaveCourse(course: RoadmapCourse): void {
    console.log('Save course:', course.title);
  }

  onSaveToLearning(): void {
    console.log('Save full roadmap to My Learning');
  }

  onBuyRoadmap(): void {
    console.log('Buy full roadmap');
  }
}
