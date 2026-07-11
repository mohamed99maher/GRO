import { Component, computed, input, output, signal } from '@angular/core';
import { RoadmapStep, RoadmapCourse, ExternalCourse } from '../../../core/models/roadmap';
import { CourseRecommendationCardComponent } from '../course-recommendation-card/course-recommendation-card.component';
import { ReplaceCourseModal } from '../replace-course-modal/replace-course-modal';

interface CourseOption {
  id: number;
  title: string;
  author: string;
  rating: string;
  ratingsCount: string;
  lectures: string;
  hours: string;
  originalPrice: string;
  salePrice: string;
  views: string;
  image: string;
}

@Component({
  selector: 'app-roadmap-step-card',
  standalone: true,
  imports: [CourseRecommendationCardComponent, ReplaceCourseModal],
  templateUrl: './roadmap-step-card.component.html',
  styleUrls: ['./roadmap-step-card.component.css']
})
export class RoadmapStepCardComponent {
  step = input.required<RoadmapStep>();
  change = output<RoadmapStep>();
  addToCart = output<RoadmapCourse>();
  save = output<RoadmapCourse>();

  showReplaceModal = signal(false);
  hasMultipleCourses = computed(() => this.step().courses.length > 1);

  replaceAlternatives = computed<CourseOption[]>(() =>
    this.step().courses.map((c, i) => ({
      id: parseInt(c.id) || i + 1,
      title: c.title,
      author: c.authorName,
      rating: c.rating.toString(),
      ratingsCount: '',
      lectures: c.lecturesCount,
      hours: c.totalHours,
      originalPrice: c.originalPrice,
      salePrice: c.price,
      views: c.views,
      image: c.imageUrl,
    }))
  );

  onChange(): void {
    this.showReplaceModal.set(true);
  }

  onConfirmReplace(selected: CourseOption): void {
    const replacement = this.step().courses.find(
      c => (parseInt(c.id) || 0) === selected.id
    );
    if (replacement) {
      const updatedStep: RoadmapStep = {
        ...this.step(),
        courses: [replacement],
      };
      this.change.emit(updatedStep);
    }
    this.showReplaceModal.set(false);
  }

  onCancelReplace(): void {
    this.showReplaceModal.set(false);
  }

  onAddToCart(course: RoadmapCourse): void {
    this.addToCart.emit(course);
  }

  onSave(course: RoadmapCourse): void {
    this.save.emit(course);
  }
}
