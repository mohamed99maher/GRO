import { Component, input, OnDestroy, output, signal, effect, computed } from '@angular/core';
import { DropzoneIconComponent } from '../../dropzone-icon/dropzone-icon';
import { UploadState } from '../../instructor-models/upload-state';
import { DropzoneIcon } from '../../instructor-models/dropzone-icon';

@Component({
  selector: 'app-upload-dropzone',
  standalone: true,
  imports: [DropzoneIconComponent],
  templateUrl: './upload-dropzone.html',
  styleUrl: './upload-dropzone.css',
})
export class UploadDropzoneComponent implements OnDestroy {
  readonly label = input.required<string>();
  readonly hint = input.required<string>();
  readonly accept = input('');
  readonly icon = input(DropzoneIcon.Document);

  readonly state = signal(UploadState.Empty);
  readonly progress = signal(0);

  readonly error = input('');

  readonly initialState = input<string>('');

  private uploadInterval?: ReturnType<typeof setInterval>;

  protected isHovered = signal(false);
  protected showError = computed(() => {
    return !!this.error() && !this.isHovered();
  });

  constructor() {
    effect(() => {
      if (this.error()) {
        this.state.set(UploadState.Empty);
      }
    });

    effect(() => {
      const state = this.initialState();
      if (state === UploadState.Success) {
        this.state.set(UploadState.Success);
        this.progress.set(100);
      }
    });
  }

  onChange(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (!input.files?.length) return;

    this.startUpload(input.files[0]);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();

    const file = event.dataTransfer?.files?.[0];

    if (!file) return;

    this.startUpload(file);
  }

  changeFile(input: HTMLInputElement) {
    input.value = '';
    input.click();
  }

  readonly fileSelected = output<{
    file: File;

    onSuccess: () => void;

    startUpload: () => void;
    completeUpload: () => void;
    resetUpload: () => void;
  }>();

  private startUploadAnimation(): void {
    this.state.set(UploadState.Uploading);
    this.progress.set(0);

    clearInterval(this.uploadInterval);

    this.uploadInterval = setInterval(() => {
      this.progress.update((v) => Math.min(v + 1, 100));

      if (this.progress() >= 100) {
        clearInterval(this.uploadInterval);

        setTimeout(() => {
          this.state.set(UploadState.Success);
        }, 300);
      }
    }, 20);
  }

  ngOnDestroy() {
    clearInterval(this.uploadInterval);
  }

  protected isCenteredLabel = computed(() => {
    return (
      this.label() === 'Government-Issued ID Card' || this.label() === 'Live Selfie With Your ID'
    );
  });

  private startUpload(file: File) {
    const start = () => this.startUploadAnimation();

    const complete = () => {
      clearInterval(this.uploadInterval);
      this.progress.set(100);

      setTimeout(() => {
        this.state.set(UploadState.Success);
      }, 200);
    };

    const reset = () => {
      clearInterval(this.uploadInterval);
      this.progress.set(0);
      this.state.set(UploadState.Empty);
    };

    this.fileSelected.emit({
      file,

      onSuccess: complete,

      startUpload: start,
      completeUpload: complete,
      resetUpload: reset,
    });
  }
}
