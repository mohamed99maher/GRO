import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';

interface StatCard {
  label: string;
  value: string;
  svg: string | SafeHtml;
}

interface SavedCard {
  id: string;
  last4: string;
  holder: string;
  expiry: string;
  /** The design hides the delete action on the default/last card in the list. */
  deletable: boolean;
}

/** Validates MM/YY, and that the expiry isn't already in the past. */
function expiryValidator(control: { value: string }) {
  const value = control.value ?? '';
  const match = /^(\d{2})\/(\d{2})$/.exec(value);
  if (!match) return { expiryFormat: true };

  const month = Number(match[1]);
  const year = Number(match[2]) + 2000;
  if (month < 1 || month > 12) return { expiryFormat: true };

  const now = new Date();
  const currentYear = now.getFullYear();
  const currentMonth = now.getMonth() + 1;
  if (year < currentYear || (year === currentYear && month < currentMonth)) {
    return { expiryPast: true };
  }
  return null;
}


@Component({
  selector: 'app-payment',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './payment.html',
  styleUrl: './payment.css',
})
export class Payment {
     private readonly fb = new FormBuilder();

     private  sanitiz = inject(DomSanitizer);

readonly stats: StatCard[] = [
    { 
      label: 'Total Revenue', 
      value: '25.8K L.E',
      svg: this.sanitiz.bypassSecurityTrustHtml(`<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none"><path d="M14.2617 15.998H9.26172" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M12.6609 2.51814L12.6309 2.58814L9.73094 9.31814H6.88094C6.20094 9.31814 5.55094 9.45814 4.96094 9.70814L6.71094 5.52814L6.75094 5.42814L6.82094 5.26814C6.84094 5.20814 6.86094 5.14814 6.89094 5.09814C8.20094 2.06814 9.68094 1.37814 12.6609 2.51814Z" stroke="white" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/><path d="M18.0505 9.51813C17.6005 9.37813 17.1205 9.31813 16.6405 9.31813H9.73047L12.6305 2.58813L12.6605 2.51813C12.8105 2.56813 12.9505 2.63813 13.1005 2.69813L15.3105 3.62813C16.5405 4.13813 17.4005 4.66813 17.9205 5.30813C18.0205 5.42813 18.1005 5.53813 18.1705 5.66813C18.2605 5.80813 18.3305 5.94813 18.3705 6.09813C18.4105 6.18813 18.4405 6.27813 18.4605 6.35813C18.7305 7.19813 18.5705 8.22813 18.0505 9.51813Z" stroke="white" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/><path d="M21.5217 14.1984V16.1484C21.5217 16.3484 21.5117 16.5484 21.5017 16.7484C21.3117 20.2384 19.3617 21.9984 15.6617 21.9984H7.86172C7.62172 21.9984 7.38172 21.9784 7.15172 21.9484C3.97172 21.7384 2.27172 20.0384 2.06172 16.8584C2.03172 16.6284 2.01172 16.3884 2.01172 16.1484V14.1984C2.01172 12.1884 3.23172 10.4584 4.97172 9.70836C5.57172 9.45836 6.21172 9.31836 6.89172 9.31836H16.6517C17.1417 9.31836 17.6217 9.38836 18.0617 9.51836C20.0517 10.1284 21.5217 11.9884 21.5217 14.1984Z" stroke="white" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/><path d="M6.71 5.52814L4.96 9.70814C3.22 10.4581 2 12.1881 2 14.1981V11.2681C2 8.42814 4.02 6.05814 6.71 5.52814Z" stroke="white" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/><path d="M21.5186 11.2677V14.1977C21.5186 11.9977 20.0586 10.1277 18.0586 9.52766C18.5786 8.22766 18.7286 7.20766 18.4786 6.35766C18.4586 6.26766 18.4286 6.17766 18.3886 6.09766C20.2486 7.05766 21.5186 9.02766 21.5186 11.2677Z" stroke="white" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></svg>`)
    },
    { 
      label: 'Current Balance', 
      value: '5.1K L.E',
      svg: this.sanitiz.bypassSecurityTrustHtml(`<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none"><path d="M12 14.5C13.3807 14.5 14.5 13.3807 14.5 12C14.5 10.6193 13.3807 9.5 12 9.5C10.6193 9.5 9.5 10.6193 9.5 12C9.5 13.3807 10.6193 14.5 12 14.5Z" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M18.5 9.5V14.5" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M5 22C7.20914 22 9 20.2091 9 18C9 15.7909 7.20914 14 5 14C2.79086 14 1 15.7909 1 18C1 20.2091 2.79086 22 5 22Z" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M5.25 16.75V17.68C5.25 18.03 5.07001 18.36 4.76001 18.54L4 19" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M2 15.2V9C2 5.5 4 4 7 4H17C20 4 22 5.5 22 9V15C22 18.5 20 20 17 20H8.5" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/></svg>`)
    },
    { 
      label: 'Total Withdrawals', 
      value: '20.7K L.E',
      svg: this.sanitiz.bypassSecurityTrustHtml(`<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none"><path d="M2 10H22" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M11.5483 20.4998H6.43829C2.88829 20.4998 1.98828 19.6198 1.98828 16.1098V7.88977C1.98828 4.70977 2.72831 3.68977 5.51831 3.52977C5.79831 3.51977 6.10829 3.50977 6.43829 3.50977H17.5483C21.0983 3.50977 21.9983 4.38977 21.9983 7.89977V12.3098" stroke="white" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/><path d="M6 16H10" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M22 18C22 18.75 21.79 19.46 21.42 20.06C20.73 21.22 19.46 22 18 22C16.54 22 15.27 21.22 14.58 20.06C14.21 19.46 14 18.75 14 18C14 15.79 15.79 14 18 14C20.21 14 22 15.79 22 18Z" stroke="white" stroke-width="1.5" stroke-miterlimit="10" stroke-linecap="round" stroke-linejoin="round"/><path d="M16.4414 17.9995L17.4314 18.9895L19.5614 17.0195" stroke="white" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"/></svg>`)
    },
  ];

  readonly savedCards = signal<SavedCard[]>([
    { id: 'card-1', last4: '8371', holder: 'Liam Johnson', expiry: '11/25', deletable: true },
    { id: 'card-2', last4: '1923', holder: 'Sophia Martinez', expiry: '04/27', deletable: true },
    { id: 'card-3', last4: '4810', holder: 'Liam Johnson', expiry: '11/25', deletable: true },
    { id: 'card-4', last4: '3376', holder: 'Emma Nguyen', expiry: '09/24', deletable: false },
  ]);

  readonly editingCardId = signal<string | null>(null);
  readonly submitted = signal(false);

  readonly paymentForm: FormGroup = this.fb.group({
    cardNumber: ['', [Validators.required, Validators.pattern(/^(\d{4} ){3}\d{4}$/)]],
    expiryDate: ['', [Validators.required, expiryValidator]],
    cvv: ['', [Validators.required, Validators.pattern(/^\d{3,4}$/)]],
    cardholderName: ['', [Validators.required]],
  });

  /** Formats raw digits into groups of 4 as the user types: 0000 0000 0000 0000 */
  onCardNumberInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = input.value.replace(/\D/g, '').slice(0, 16);
    const formatted = digits.replace(/(\d{4})(?=\d)/g, '$1 ');
    this.paymentForm.get('cardNumber')?.setValue(formatted, { emitEvent: false });
    input.value = formatted;
  }

  /** Formats raw digits into MM/YY as the user types. */
  onExpiryInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = input.value.replace(/\D/g, '').slice(0, 4);
    const formatted = digits.length > 2 ? `${digits.slice(0, 2)}/${digits.slice(2)}` : digits;
    this.paymentForm.get('expiryDate')?.setValue(formatted, { emitEvent: false });
    input.value = formatted;
  }

  onCvvInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const digits = input.value.replace(/\D/g, '').slice(0, 4);
    this.paymentForm.get('cvv')?.setValue(digits, { emitEvent: false });
    input.value = digits;
  }

  editCard(card: SavedCard): void {
    this.editingCardId.set(card.id);
    this.paymentForm.patchValue({
      cardNumber: `**** **** **** ${card.last4}`,
      expiryDate: card.expiry,
      cardholderName: card.holder,
      cvv: '',
    });
  }

  removeCard(id: string): void {
    this.savedCards.update((cards) => cards.filter((c) => c.id !== id));
  }

  onSave(): void {
    this.submitted.set(true);
    if (this.paymentForm.invalid) {
      this.paymentForm.markAllAsTouched();
      return;
    }

    const { cardNumber, expiryDate, cardholderName } = this.paymentForm.getRawValue();
    const last4 = (cardNumber as string).replace(/\D/g, '').slice(-4);

    if (this.editingCardId()) {
      this.savedCards.update((cards) =>
        cards.map((c) =>
          c.id === this.editingCardId() ? { ...c, last4, holder: cardholderName, expiry: expiryDate } : c
        )
      );
    } else {
      this.savedCards.update((cards) => [
        ...cards,
        { id: `card-${Date.now()}`, last4, holder: cardholderName, expiry: expiryDate, deletable: true },
      ]);
    }

    this.editingCardId.set(null);
    this.submitted.set(false);
    this.paymentForm.reset();
  }

}
