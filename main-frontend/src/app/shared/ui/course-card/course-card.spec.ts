import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CourseCard } from './course-card';

describe('CourseCard', () => {
  let fixture: ComponentFixture<CourseCard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CourseCard]
    }).compileComponents();

    fixture = TestBed.createComponent(CourseCard);
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should render title', () => {
    const el = fixture.nativeElement as HTMLElement;
    expect(el.textContent).toContain('Web development');
  });

  it('should render price', () => {
    const el = fixture.nativeElement as HTMLElement;
    expect(el.textContent).toContain('L.E 250.00');
  });
});
