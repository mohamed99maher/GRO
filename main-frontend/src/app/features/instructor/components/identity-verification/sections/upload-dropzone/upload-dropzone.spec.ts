import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UploadDropzoneComponent } from './upload-dropzone';

describe('UploadDropzoneComponent', () => {
  let component: UploadDropzoneComponent;
  let fixture: ComponentFixture<UploadDropzoneComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UploadDropzoneComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(UploadDropzoneComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
