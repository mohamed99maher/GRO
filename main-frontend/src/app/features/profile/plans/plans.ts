import { CommonModule } from '@angular/common';
import { Component, computed, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ReactiveFormsModule, FormBuilder, FormGroup } from '@angular/forms';

export type BillingCycle = 'monthly' | 'yearly';
export type PlanId = 'free' | 'standard' | 'premium';

interface Plan {
  id: PlanId;
  name: string;
  monthlyPrice: number;
  monthlyOriginalPrice: number;
  description: string;
  features: string[];
  highlighted: boolean;
}

@Component({
  selector: 'app-plans',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './plans.html',
  styleUrl: './plans.css',
})
export class Plans {
     private readonly fb = new FormBuilder();
  private selectionTimeoutId?: ReturnType<typeof setTimeout>;

  readonly plans: Plan[] = [
    {
      id: 'free',
      name: 'Free',
      monthlyPrice: 0,
      monthlyOriginalPrice: 0,
      description: 'Lorem ipsum eget faucibus volutpat euismod malesuada egestas',
      features: [
        'Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae.',
        'Curabitur nec lacus elit. Pellentesque convallis nisi ac augue pharetra eu tristique neque consequat.',
      ],
      highlighted: false,
    },
    {
      id: 'standard',
      name: 'Standard',
      monthlyPrice: 20,
      monthlyOriginalPrice: 25,
      description: 'Lorem ipsum eget faucibus volutpat euismod malesuada egestas',
      features: [
        'Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae.',
        'Curabitur nec lacus elit. Pellentesque convallis nisi ac augue pharetra eu tristique neque consequat.',
      ],
      highlighted: true,
    },
    {
      id: 'premium',
      name: 'Premium',
      monthlyPrice: 35,
      monthlyOriginalPrice: 50,
      description: 'Lorem ipsum eget faucibus volutpat euismod malesuada egestas',
      features: [
        'Vestibulum ante ipsum primis in faucibus orci luctus et ultrices posuere cubilia Curae.',
        'Curabitur nec lacus elit. Pellentesque convallis nisi ac augue pharetra eu tristique neque consequat.',
      ],
      highlighted: false,
    },
  ];

  readonly plansForm: FormGroup = this.fb.group({
    billingCycle: ['monthly' as BillingCycle],
    // 'free' reflects the plan the user is currently subscribed to.
    selectedPlan: ['free' as PlanId],
  });

  private readonly billingCycle = toSignal(this.plansForm.get('billingCycle')!.valueChanges, {
    initialValue: this.plansForm.get('billingCycle')!.value as BillingCycle,
  });

  private readonly selectedPlan = toSignal(this.plansForm.get('selectedPlan')!.valueChanges, {
    initialValue: this.plansForm.get('selectedPlan')!.value as PlanId,
  });

  readonly isYearly = computed(() => this.billingCycle() === 'yearly');

  /** Briefly holds the id of the plan that was just clicked, to drive the checkmark/"Selected!" animation. */
  readonly justSelectedPlan = signal<PlanId | null>(null);

  setBillingCycle(cycle: BillingCycle): void {
    this.plansForm.get('billingCycle')?.setValue(cycle);
  }

  selectPlan(id: PlanId): void {
    if (this.isCurrentPlan(id)) return;

    this.plansForm.get('selectedPlan')?.setValue(id);
    this.justSelectedPlan.set(id);

    clearTimeout(this.selectionTimeoutId);
    this.selectionTimeoutId = setTimeout(() => this.justSelectedPlan.set(null), 900);
  }

  ngOnDestroy(): void {
    clearTimeout(this.selectionTimeoutId);
  }

  isCurrentPlan(id: PlanId): boolean {
    return this.selectedPlan() === id;
  }

  /** Yearly billing is discounted ~20% (2 months free), applied to the monthly price. */
  displayPrice(plan: Plan): number {
    if (plan.monthlyPrice === 0) return 0;
    return this.isYearly() ? Math.round(plan.monthlyPrice * 12 * 0.8) : plan.monthlyPrice;
  }

  displayOriginalPrice(plan: Plan): number {
    if (plan.monthlyOriginalPrice === 0) return 0;
    return this.isYearly() ? plan.monthlyOriginalPrice * 12 : plan.monthlyOriginalPrice;
  }

  onSave(): void {
    // eslint-disable-next-line no-console
    console.log('Plan selection saved:', this.plansForm.getRawValue());
  }

}
