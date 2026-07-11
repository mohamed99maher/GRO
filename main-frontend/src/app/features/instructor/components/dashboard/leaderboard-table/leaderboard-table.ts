import { Component, input, model } from '@angular/core';
import { CourseLeaderboardRow } from '../../../interfaces/instructor-dashboard.interface';

@Component({
  selector: 'app-leaderboard-table',
  standalone: true,
  templateUrl: './leaderboard-table.html',
  styleUrl: './leaderboard-table.css',
})
export class LeaderboardTable {
  readonly rows = input.required<CourseLeaderboardRow[]>();
  readonly searchTerm = model<string>('');
}
