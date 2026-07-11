import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TestReview } from './test-review';

describe('TestReview', () => {
  let component: TestReview;
  let fixture: ComponentFixture<TestReview>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TestReview],
    }).compileComponents();

    fixture = TestBed.createComponent(TestReview);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
