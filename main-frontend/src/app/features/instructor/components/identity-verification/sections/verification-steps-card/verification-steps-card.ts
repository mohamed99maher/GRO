import { Component, input } from '@angular/core';
import { VerificationStep } from '../../../../interfaces/verification-step.interface';
import { VerificationIcon } from '../../verification-icon/verification-icon';

@Component({
  selector: 'app-verification-steps-card',
  imports: [VerificationIcon],
  templateUrl: './verification-steps-card.html',
  styleUrl: './verification-steps-card.css',
})
export class VerificationStepsCard {
  steps = input<VerificationStep[]>([]);
}
