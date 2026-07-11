import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CourseAI } from './course-ai';

describe('CourseAI', () => {
  let component: CourseAI;
  let fixture: ComponentFixture<CourseAI>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourseAI],
    }).compileComponents();

    fixture = TestBed.createComponent(CourseAI);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
