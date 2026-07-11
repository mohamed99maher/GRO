import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { VerifyEmailComponent } from './verify-email';

describe('VerifyEmailComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [VerifyEmailComponent],
      providers: [provideRouter([])]
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(VerifyEmailComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
