import { Component, inject, OnInit, signal } from '@angular/core';
import { LearningPathCard } from './learning-path-card/learning-path-card';
import { RoadmapService } from '../../../core/services/roadmap.service';
import { LearningPathItem } from '../../../core/models/roadmap';

@Component({
  selector: 'app-learning-path',
  imports: [LearningPathCard],
  templateUrl: './learning-path.html',
  styleUrl: './learning-path.css',
})
export class LearningPathComponent implements OnInit {
  private roadmapService = inject(RoadmapService);
  learningPaths = signal<LearningPathItem[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.roadmapService.getLearningPaths().subscribe({
      next: (res) => {
        this.learningPaths.set(res.data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
