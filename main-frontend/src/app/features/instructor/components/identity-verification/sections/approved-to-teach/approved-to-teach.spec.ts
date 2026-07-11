import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ApprovedToTeach } from './approved-to-teach';

describe('ApprovedToTeach', () => {
  let component: ApprovedToTeach;
  let fixture: ComponentFixture<ApprovedToTeach>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ApprovedToTeach],
    }).compileComponents();

    fixture = TestBed.createComponent(ApprovedToTeach);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
