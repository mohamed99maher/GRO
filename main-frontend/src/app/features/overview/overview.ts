import { Component } from '@angular/core';
import { RateBars } from '../../shared/ui/rate-bars/rate-bars';
import { RateComment } from '../../shared/ui/rate-comment/rate-comment';
import { RatingDistribution, RatingItem } from '../../core/models/rating-distribution';
import { DashboardSideBar } from '../../shared/ui/dashboard-side-bar/dashboard-side-bar';
type OverviewStat = {
  label: string;
  value: string;
  accent?: boolean;
};

type ReviewRow = RatingItem & {
  time: string;
};

@Component({
  selector: 'app-overview',
  imports: [RateBars, RateComment , DashboardSideBar],
  templateUrl: './overview.html',
  styleUrl: './overview.css',
})
export class Overview {
  readonly stats: OverviewStat[] = [
    { label: 'Students Enrolled', value: '10' },
    { label: 'Saved By Students', value: '10' },
    { label: 'Rating', value: '4.8' },
    { label: 'Total Earnings', value: '2500 L.E', accent: true },
  ];

  readonly distribution: RatingDistribution = {
    oneStar: 0,
    twoStars: 0,
    threeStars: 0,
    fourStars: 0,
    fiveStars: 124,
  };

  readonly reviewRows: ReviewRow[] = [
    {
      id: 1,
      stars: 5,
      studentName: 'Lina Zhou',
      reviewComment:
        'I appreciated the hands-on approach and real-world examples presented throughout the course. It really helped solidify my understanding.',
      createdAt: '2026-07-07T10:00:00.000Z',
      updatedAt: null,
      time: '5h ago',
    },
    {
      id: 2,
      stars: 5,
      studentName: 'David Kim',
      reviewComment:
        'The instructor\'s clarity and enthusiasm made complex topics much easier to grasp. Highly recommend to anyone looking to deepen their skills!',
      createdAt: '2026-07-05T10:00:00.000Z',
      updatedAt: null,
      time: '2d ago',
    },
    {
      id: 3,
      stars: 5,
      studentName: 'Maria Gonzalez',
      reviewComment:
        'I loved the interactive quizzes and practical assignments. They reinforced learning and kept me engaged throughout the course.',
      createdAt: '2026-07-06T10:00:00.000Z',
      updatedAt: null,
      time: '1d ago',
    },
    {
      id: 4,
      stars: 5,
      studentName: 'Ahmed Hassan',
      reviewComment:
        'The course content was thorough and up-to-date, giving me confidence to apply what I learned directly to my job.',
      createdAt: '2026-07-07T12:00:00.000Z',
      updatedAt: null,
      time: '3h ago',
    },
    {
      id: 5,
      stars: 5,
      studentName: 'Sofia Martinez',
      reviewComment:
        'Great balance between theory and practice. The community discussions also added a lot of value to the learning experience.',
      createdAt: '2026-07-07T03:00:00.000Z',
      updatedAt: null,
      time: '12h ago',
    },
  ];

  readonly latestReviews: RatingItem[] = this.reviewRows;
}
