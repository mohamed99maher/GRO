import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VerificationStepper } from './verification-stepper';

describe('VerificationStepper', () => {
  let component: VerificationStepper;
  let fixture: ComponentFixture<VerificationStepper>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VerificationStepper],
    }).compileComponents();

    fixture = TestBed.createComponent(VerificationStepper);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
