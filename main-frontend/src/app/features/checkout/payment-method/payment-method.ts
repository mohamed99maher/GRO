import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Input } from '@angular/core';
import { FormBuilder, FormGroup, Validators , ReactiveFormsModule} from '@angular/forms';
import { CheckoutIcons } from "../checkout-icons/checkout-icons";


@Component({
  selector: 'app-payment-method',
  imports: [CommonModule, ReactiveFormsModule, CheckoutIcons],
  templateUrl: './payment-method.html',
  styleUrl: './payment-method.css',
})
export class PaymentMethod {



  @Input() isEnabled: boolean = false; 
    activeTab: 'cards' | 'wallets' = 'cards';

  paymentForm: FormGroup;
  

  constructor(private fb: FormBuilder) {
    this.paymentForm = this.fb.group({
      cardNumber: ['', [Validators.required, Validators.pattern('^[0-9]{16}$')]], // 16 رقم
      expiryDate: ['', [Validators.required, Validators.pattern('^(0[1-9]|1[0-2])\/?([0-9]{2})$')]], // MM/YY
      cvv: ['', [Validators.required, Validators.pattern('^[0-9]{3}$')]], // 3 أرقام
      cardholderName: ['', Validators.required],
      saveCard: [false]
    });
  }

  setTab(tab: 'cards' | 'wallets') {
    if (!this.isEnabled) return; // 
    this.activeTab = tab;
  }
}
