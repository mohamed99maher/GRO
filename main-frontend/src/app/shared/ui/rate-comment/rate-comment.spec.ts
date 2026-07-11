import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RateComment } from './rate-comment';

describe('RateComment', () => {
  let component: RateComment;
  let fixture: ComponentFixture<RateComment>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RateComment],
    }).compileComponents();

    fixture = TestBed.createComponent(RateComment);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
