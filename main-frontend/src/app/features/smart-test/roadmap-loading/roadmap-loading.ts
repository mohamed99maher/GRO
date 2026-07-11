import { Component, OnInit, OnDestroy, signal, inject } from '@angular/core';
import { Router } from '@angular/router';
import { RoadmapService } from '../../../core/services/roadmap.service';

@Component({
  selector: 'app-roadmap-loading',
  templateUrl: './roadmap-loading.html',
  styleUrl: './roadmap-loading.css',
  standalone: true
})
export class RoadmapLoading implements OnInit, OnDestroy {
  private router = inject(Router);
  private roadmapService = inject(RoadmapService);

  readonly imgTeal = 'assets/images/AI.png';

  readonly progressPercent = signal(45);
  private progressInterval: any;
  private pollTimeout: any;

  ngOnInit() {
    this.progressInterval = setInterval(() => {
      const current = this.progressPercent();
      if (current < 90) {
        this.progressPercent.set(current + 2);
      }
    }, 300);

    this.pollRoadmap();
  }

  private pollRoadmap(): void {
    this.roadmapService.getRoadmap().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.router.navigate(['/road-maps']);
        } else {
          this.scheduleNextPoll();
        }
      },
      error: () => {
        this.scheduleNextPoll();
      }
    });
  }

  private scheduleNextPoll(): void {
    this.pollTimeout = setTimeout(() => this.pollRoadmap(), 3000);
  }

  ngOnDestroy() {
    if (this.progressInterval) {
      clearInterval(this.progressInterval);
    }
    if (this.pollTimeout) {
      clearTimeout(this.pollTimeout);
    }
  }
}