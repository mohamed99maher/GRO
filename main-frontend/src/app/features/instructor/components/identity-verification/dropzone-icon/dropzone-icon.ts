import { Component, input } from '@angular/core';
import { DropzoneIcon } from '../instructor-models/dropzone-icon';

@Component({
  selector: 'app-dropzone-icon',
  imports: [],
  templateUrl: './dropzone-icon.html',
  styleUrl: './dropzone-icon.css',
})
export class DropzoneIconComponent {
  readonly icon = input(DropzoneIcon.Document);

  readonly success = input(false);

  protected readonly DropzoneIcon = DropzoneIcon;

  readonly error = input(false);
}
