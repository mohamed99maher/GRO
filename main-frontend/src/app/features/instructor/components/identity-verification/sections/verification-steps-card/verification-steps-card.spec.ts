import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VerificationStepsCard } from './verification-steps-card';

describe('VerificationStepsCard', () => {
  let component: VerificationStepsCard;
  let fixture: ComponentFixture<VerificationStepsCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VerificationStepsCard],
    }).compileComponents();

    fixture = TestBed.createComponent(VerificationStepsCard);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
