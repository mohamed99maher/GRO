import { TestBed } from '@angular/core/testing';
import { SmartTestComponent } from './smart-test';

describe('SmartTestComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SmartTestComponent],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(SmartTestComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
