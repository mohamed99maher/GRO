import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RoadmapLoading } from './roadmap-loading';

describe('RoadmapLoading', () => {
  let component: RoadmapLoading;
  let fixture: ComponentFixture<RoadmapLoading>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RoadmapLoading],
    }).compileComponents();

    fixture = TestBed.createComponent(RoadmapLoading);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
