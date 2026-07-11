import { Component, input, computed } from '@angular/core';
import { RatingDistribution } from '../../../core/models/rating-distribution';

@Component({
  selector: 'app-rate-bars',
  imports: [],
  templateUrl: './rate-bars.html',
  styleUrl: './rate-bars.css',
  host: {
    class: 'flex-1 min-w-0 self-center',
  },
})
export class RateBars {
  readonly distribution = input.required<RatingDistribution>();

  readonly maxCount = computed(() => {
    const d = this.distribution();
    return Math.max(d.oneStar, d.twoStars, d.threeStars, d.fourStars, d.fiveStars, 1);
  });
}
