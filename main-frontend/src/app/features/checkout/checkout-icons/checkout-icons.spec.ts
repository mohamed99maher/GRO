import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckoutIcons } from './checkout-icons';

describe('CheckoutIcons', () => {
  let component: CheckoutIcons;
  let fixture: ComponentFixture<CheckoutIcons>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CheckoutIcons],
    }).compileComponents();

    fixture = TestBed.createComponent(CheckoutIcons);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
