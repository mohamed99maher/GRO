import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssessmentTips } from './assessment-tips';

describe('AssessmentTips', () => {
  let component: AssessmentTips;
  let fixture: ComponentFixture<AssessmentTips>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AssessmentTips],
    }).compileComponents();

    fixture = TestBed.createComponent(AssessmentTips);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
