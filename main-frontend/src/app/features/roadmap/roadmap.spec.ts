import { TestBed } from '@angular/core/testing';
import { RoadmapComponent } from './roadmap';

describe('RoadmapComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RoadmapComponent],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(RoadmapComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
