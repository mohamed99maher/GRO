import { Component, computed, input, output } from '@angular/core';
import { RoadmapCourse } from '../../../core/models/roadmap';

@Component({
  selector: 'app-course-recommendation-card',
  standalone: true,
  imports: [],
  templateUrl: './course-recommendation-card.component.html',
  styleUrls: ['./course-recommendation-card.component.css']
})
export class CourseRecommendationCardComponent {
  course = input.required<RoadmapCourse>();
  addToCart = output<RoadmapCourse>();
  save = output<RoadmapCourse>();

  starStates = computed(() => {
    const rating = this.course().rating;
    const full = Math.floor(rating);
    const fraction = rating - full;
    return [1, 2, 3, 4, 5].map((star) => {
      if (star <= full) return 'full';
      if (star === full + 1 && fraction >= 0.5) return 'half';
      return 'empty';
    });
  });

  onAddToCart(): void {
    this.addToCart.emit(this.course());
  }

  onSave(): void {
    this.save.emit(this.course());
  }
}
