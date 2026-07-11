import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReplaceCourseModal } from './replace-course-modal';

describe('ReplaceCourseModal', () => {
  let component: ReplaceCourseModal;
  let fixture: ComponentFixture<ReplaceCourseModal>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReplaceCourseModal],
    }).compileComponents();

    fixture = TestBed.createComponent(ReplaceCourseModal);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
