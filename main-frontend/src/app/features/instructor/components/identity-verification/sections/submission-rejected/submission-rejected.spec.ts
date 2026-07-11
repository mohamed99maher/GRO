import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SubmissionRejected } from './submission-rejected';

describe('SubmissionRejected', () => {
  let component: SubmissionRejected;
  let fixture: ComponentFixture<SubmissionRejected>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SubmissionRejected],
    }).compileComponents();

    fixture = TestBed.createComponent(SubmissionRejected);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
