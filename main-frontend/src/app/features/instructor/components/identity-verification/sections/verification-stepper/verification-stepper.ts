import { Component, input, computed, inject } from '@angular/core';

@Component({
  selector: 'app-verification-stepper',
  standalone: true,
  templateUrl: './verification-stepper.html',
  styleUrl: './verification-stepper.css',
})
export class VerificationStepper {
  readonly totalSteps = input<number>(3);

  readonly currentStep = input.required<number>();

  readonly stepsArray = computed(() => Array.from({ length: this.totalSteps() }));

  isCompleted(index: number): boolean {
    return index < this.currentStep();
  }

  isConnectorCompleted(index: number): boolean {
    return index < this.currentStep() - 1;
  }
}
