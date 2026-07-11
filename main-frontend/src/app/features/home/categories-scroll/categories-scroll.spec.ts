import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoriesScroll } from './categories-scroll';

describe('CategoriesScroll', () => {
  let component: CategoriesScroll;
  let fixture: ComponentFixture<CategoriesScroll>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CategoriesScroll],
    }).compileComponents();

    fixture = TestBed.createComponent(CategoriesScroll);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
