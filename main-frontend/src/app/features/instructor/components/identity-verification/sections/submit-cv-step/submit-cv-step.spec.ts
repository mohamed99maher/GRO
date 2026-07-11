import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SubmitCvStep } from './submit-cv-step';

describe('SubmitCvStep', () => {
  let component: SubmitCvStep;
  let fixture: ComponentFixture<SubmitCvStep>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SubmitCvStep],
    }).compileComponents();

    fixture = TestBed.createComponent(SubmitCvStep);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
