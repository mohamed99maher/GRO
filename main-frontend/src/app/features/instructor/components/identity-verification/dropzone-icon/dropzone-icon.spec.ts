import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DropzoneIcon } from './dropzone-icon';

describe('DropzoneIcon', () => {
  let component: DropzoneIcon;
  let fixture: ComponentFixture<DropzoneIcon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DropzoneIcon],
    }).compileComponents();

    fixture = TestBed.createComponent(DropzoneIcon);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
