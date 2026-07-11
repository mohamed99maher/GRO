import { TestBed } from '@angular/core/testing';
import { InstructorComponent } from './instructor';

describe('InstructorComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InstructorComponent],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(InstructorComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
