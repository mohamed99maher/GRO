import { Component, input } from '@angular/core';
import { VerificationStep } from '../../../interfaces/verification-step.interface';

@Component({
  selector: 'app-verification-icon',
  imports: [],
  templateUrl: './verification-icon.html',
  styleUrl: './verification-icon.css',
})
export class VerificationIcon {
  type = input.required<VerificationStep['icon']>();
}
