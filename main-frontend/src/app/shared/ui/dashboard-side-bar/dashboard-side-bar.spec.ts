import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DashboardSideBar } from './dashboard-side-bar';

describe('DashboardSideBar', () => {
  let component: DashboardSideBar;
  let fixture: ComponentFixture<DashboardSideBar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardSideBar],
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardSideBar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
