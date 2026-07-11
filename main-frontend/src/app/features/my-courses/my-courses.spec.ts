import { TestBed } from '@angular/core/testing';
import { MyCoursesComponent } from './my-courses';

describe('MyCoursesComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MyCoursesComponent],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(MyCoursesComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
