import { Component, inject, DestroyRef } from '@angular/core';
import { NavbarService } from '../../core/services/navbar.service';
import { AiRoadmapPageComponent } from './ai-roadmap-page/ai-roadmap-page.component';

@Component({
  selector: 'app-roadmap',
  imports: [AiRoadmapPageComponent],
  templateUrl: './roadmap.html',
  styleUrl: './roadmap.css'
})
export class RoadmapComponent {
  private navbarService = inject(NavbarService);
  private destroyRef = inject(DestroyRef);

  constructor() {
    this.navbarService.setMode('minimal');
    this.destroyRef.onDestroy(() => this.navbarService.reset());
  }
}
