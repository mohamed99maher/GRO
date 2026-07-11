import { Component, Input, Output, EventEmitter , inject, signal, input} from '@angular/core';
import { Router } from '@angular/router';
import { DecimalPipe } from '@angular/common';
@Component({
  selector: 'app-promocode',
  imports: [DecimalPipe],
  templateUrl: './promocode.html',
  styleUrl: './promocode.css',
})
export class Promocode {
  private router = inject(Router); 
  @Input() step: number = 1; 
  @Input() subtotal: number = 0;
  @Input() discount: number = 0;
  @Input() total: number = 0;
@Output() onProceed = new EventEmitter<void>(); 
errorMessage = input<string | null>(null);
  submitAction() {
    this.onProceed.emit(); 
  }

  handleButtonClick() {
    if (this.step === 1 || this.step === 2) {
    this.onProceed.emit();
  }
  }}