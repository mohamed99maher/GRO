import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VerificationIcon } from './verification-icon';

describe('VerificationIcon', () => {
  let component: VerificationIcon;
  let fixture: ComponentFixture<VerificationIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VerificationIcon],
    }).compileComponents();

    fixture = TestBed.createComponent(VerificationIcon);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
