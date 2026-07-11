import { Component, input, output } from '@angular/core';
import { RoadmapPricingSummary } from '../../../core/models/roadmap';

@Component({
  selector: 'app-pricing-footer',
  standalone: true,
  imports: [],
  templateUrl: './pricing-footer.component.html',
  styleUrls: ['./pricing-footer.component.css']
})
export class PricingFooterComponent {
  summary = input.required<RoadmapPricingSummary>();
  saveToLearning = output<void>();
  buyRoadmap = output<void>();

  onSaveToLearning(): void {
    this.saveToLearning.emit();
  }

  onBuyRoadmap(): void {
    this.buyRoadmap.emit();
  }
}
