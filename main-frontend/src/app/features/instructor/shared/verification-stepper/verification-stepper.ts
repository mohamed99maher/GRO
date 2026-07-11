import { Component, computed, input } from '@angular/core';

type VerificationStepperConnectorMode = 'between' | 'centered';

@Component({
  selector: 'app-verification-stepper',
  standalone: true,
  templateUrl: './verification-stepper.html',
  styleUrl: './verification-stepper.css',
})
export class VerificationStepper {
  readonly totalSteps = input<number>(3);

  readonly currentStep = input.required<number>();

  readonly connectorMode = input<VerificationStepperConnectorMode>('between');

  readonly stepsArray = computed(() => Array.from({ length: this.totalSteps() }));

  isCompleted(index: number): boolean {
    return index < this.currentStep();
  }

  isConnectorCompleted(index: number): boolean {
    return index < this.currentStep() - 1;
  }
}
