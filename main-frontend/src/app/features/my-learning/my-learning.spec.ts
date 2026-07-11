import { TestBed } from '@angular/core/testing';
import { MyLearningComponent } from './my-learning';

describe('MyLearningComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MyLearningComponent],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(MyLearningComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
