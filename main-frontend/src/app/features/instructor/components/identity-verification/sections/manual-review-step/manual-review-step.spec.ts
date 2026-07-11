import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ManualReviewStep } from './manual-review-step';

describe('ManualReviewStep', () => {
  let component: ManualReviewStep;
  let fixture: ComponentFixture<ManualReviewStep>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ManualReviewStep],
    }).compileComponents();

    fixture = TestBed.createComponent(ManualReviewStep);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
