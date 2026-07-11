import { Component , Input} from '@angular/core';

@Component({
  selector: 'app-checkout-icons',
  imports: [],
  templateUrl: './checkout-icons.html',
  styleUrl: './checkout-icons.css',
})
export class CheckoutIcons {

  @Input() name : 'check' | 'apple' | 'google' | 'user' | 'email' |'verify'| 'cards'| 'wallet'| 'star' | 'video' | 'clock'| 'key'='check' ;
 // @Input() auth: 
}
