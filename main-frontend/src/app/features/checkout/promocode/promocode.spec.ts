import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Promocode } from './promocode';

describe('Promocode', () => {
  let component: Promocode;
  let fixture: ComponentFixture<Promocode>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Promocode],
    }).compileComponents();

    fixture = TestBed.createComponent(Promocode);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
