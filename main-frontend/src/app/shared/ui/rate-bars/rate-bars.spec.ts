import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RateBars } from './rate-bars';

describe('RateBars', () => {
  let component: RateBars;
  let fixture: ComponentFixture<RateBars>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RateBars],
    }).compileComponents();

    fixture = TestBed.createComponent(RateBars);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
