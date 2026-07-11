import { Component, input, computed } from '@angular/core';
import { RatingItem } from '../../../core/models/rating-distribution';

@Component({
  selector: 'app-rate-comment',
  imports: [],
  templateUrl: './rate-comment.html',
  styleUrl: './rate-comment.css',
})
export class RateComment {
  readonly rating = input.required<RatingItem>();

  initials = computed(() => {
    const name = this.rating().studentName;
    if (!name) return '?';
    return name.charAt(0).toUpperCase();
  });

  stars = computed(() => {
    const count = this.rating().stars;
    return [1, 2, 3, 4, 5].map((star) => star <= count);
  });

  formattedDate = computed(() => {
    const date = this.rating().createdAt;
    if (!date) return '';
    const d = new Date(date);
    const now = new Date();
    const diff = now.getTime() - d.getTime();
    const days = Math.floor(diff / (1000 * 60 * 60 * 24));
    if (days === 0) return 'Today';
    if (days === 1) return 'Yesterday';
    if (days < 30) return `${days} months ago`;
    const months = Math.floor(days / 30);
    if (months < 12) return `${months} months ago`;
    const years = Math.floor(months / 12);
    return `${years} years ago`;
  });
}
