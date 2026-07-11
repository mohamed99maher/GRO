import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CourseSearchCard } from './course-search-card';

describe('CourseSearchCard', () => {
  let component: CourseSearchCard;
  let fixture: ComponentFixture<CourseSearchCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourseSearchCard],
    }).compileComponents();

    fixture = TestBed.createComponent(CourseSearchCard);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
