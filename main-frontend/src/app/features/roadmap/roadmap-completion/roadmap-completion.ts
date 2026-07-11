import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { RoadmapService } from '../../../core/services/roadmap.service';
import { CertificateService } from '../../../core/services/certificate.service';
import { RoadmapCertificateResponseDto } from '../../../core/models/certificate';
import { NavbarService } from '../../../core/services/navbar.service';
import { NgClass } from '@angular/common';

@Component({
  selector: 'app-roadmap-completion',
  imports: [NgClass],
  templateUrl: './roadmap-completion.html',
  styleUrl: './roadmap-completion.css',
  standalone: true,
})
export class RoadmapCompletionComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly roadmapService = inject(RoadmapService);
  private readonly certificateService = inject(CertificateService);
  private readonly navbarService = inject(NavbarService);

  protected roadmapId = signal(0);
  protected roadmapTitle = signal('');
  protected categoryName = signal('');
  protected score = signal<number | null>(null);
  protected certificate = signal<RoadmapCertificateResponseDto | null>(null);
  protected loadingCert = signal(true);
  protected certError = signal(false);

  /** Phase result mode */
  protected phaseResult = signal(false);
  protected phaseNumber = signal<number | null>(null);
  protected allPhasesDone = signal(false);

  /** Used by the template to render confetti particles */
  protected readonly confettiItems = Array.from({ length: 18 }, (_, i) => i);


  ngOnInit(): void {
    this.navbarService.setMode('default');

    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.roadmapId.set(id);

    // Pick up score and cert passed via router state (from assessment-quiz submit)
    const state = this.router.lastSuccessfulNavigation()?.extras.state as Record<string, any> | null;
    if (state?.['score'] != null) {
      this.score.set(state['score']);
    }
    if (state?.['roadmapTitle']) {
      this.roadmapTitle.set(state['roadmapTitle']);
    }
    if (state?.['cert']) {
      this.certificate.set(state['cert'] as RoadmapCertificateResponseDto);
      this.loadingCert.set(false);
    }
    if (state?.['phaseResult']) {
      this.phaseResult.set(true);
      this.phaseNumber.set(state['phaseNumber'] ?? null);
      this.allPhasesDone.set(state['allDone'] ?? false);
    }

    // Always load fresh roadmap data for title/category
    this.roadmapService.getRoadmapById(id).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          if (!this.roadmapTitle()) {
            this.roadmapTitle.set(res.data.title || 'Roadmap');
          }
          if (this.score() == null && res.data.lastExamScore != null) {
            this.score.set(res.data.lastExamScore);
          }
        }
      },
    });

    this.roadmapService.getLearningPaths().subscribe({
      next: (res) => {
        if (res.success) {
          const match = res.data.find((p) => p.id === id);
          if (match?.categoryName) {
            this.categoryName.set(match.categoryName);
          }
        }
      },
    });

    // Only generate certificate on final completion, not on phase result
    if (!this.phaseResult() && !this.certificate()) {
      this.certificateService.generateRoadmapCertificate(id).subscribe({
        next: (res) => {
          if (res.success && res.data) {
            this.certificate.set(res.data);
          } else {
            this.certError.set(true);
          }
          this.loadingCert.set(false);
        },
        error: () => {
          this.certError.set(true);
          this.loadingCert.set(false);
        },
      });
    }
  }

  protected get scoreLabel(): string {
    const s = this.score();
    if (s == null) return '--';
    return `${s}%`;
  }

  protected get scoreGrade(): 'excellent' | 'good' | 'pass' | 'fail' {
    const s = this.score();
    if (s == null) return 'pass';
    if (s >= 90) return 'excellent';
    if (s >= 75) return 'good';
    if (s >= 50) return 'pass';
    return 'fail';
  }

  protected get gradeLabel(): string {
    const g = this.scoreGrade;
    const map: Record<string, string> = {
      excellent: 'Excellent',
      good: 'Great Job',
      pass: 'Well Done',
      fail: 'Keep Going',
    };
    return map[g] ?? 'Completed';
  }

  protected goToRoadmaps(): void {
    this.router.navigate(['/road-maps']);
  }

  protected goToMyLearning(): void {
    this.router.navigate(['/my-learning']);
  }

  protected goToDetail(): void {
    this.router.navigate(['/road-maps', this.roadmapId()]);
  }

  protected downloadCertificate(): void {
    const cert = this.certificate();
    if (cert?.downloadUrl) {
      window.open(cert.downloadUrl, '_blank');
    }
  }
}
