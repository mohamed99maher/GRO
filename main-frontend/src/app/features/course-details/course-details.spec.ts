import { TestBed } from '@angular/core/testing';
import { CourseDetailsComponent } from './course-details';

describe('CourseDetailsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourseDetailsComponent],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(CourseDetailsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
