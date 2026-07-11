import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-payment-fail',
  imports: [RouterLink],
  templateUrl: './payment-fail.html',
  styleUrl: './payment-fail.css',
})
export class PaymentFail {
  readonly images = 'images/not-found404.png';

}
