import { Component, DestroyRef, inject, input, output } from '@angular/core';
import { SectionHeadingComponent } from '../../../shared/ui/section-heading/section-heading.component';
import { NavbarService } from '../../../core/services/navbar.service';

@Component({
  selector: 'app-roadmap-results-card',
  standalone: true,
  imports: [SectionHeadingComponent],
  templateUrl: './roadmap-results-card.component.html',
  styleUrls: ['./roadmap-results-card.component.css'],
})
export class RoadmapResultsCardComponent {
  title = input('Your AI Roadmap Is Ready');
  description = input("We've analyzed your responses and created your learning path.");
  currentLevel = input('Junior Frontend Developer');
  estimatedTime = input('3 Months');
  coursesCount = input('00 Courses');
  score = input('24%');
  reviewLabel = input('Test Review');
  readonly reviewClick = output<void>();
}
