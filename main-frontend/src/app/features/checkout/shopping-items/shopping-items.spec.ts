import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShoppingItems } from './shopping-items';

describe('ShoppingItems', () => {
  let component: ShoppingItems;
  let fixture: ComponentFixture<ShoppingItems>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShoppingItems],
    }).compileComponents();

    fixture = TestBed.createComponent(ShoppingItems);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
