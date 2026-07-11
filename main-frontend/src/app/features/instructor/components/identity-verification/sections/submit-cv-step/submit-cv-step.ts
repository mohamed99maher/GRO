import { Component, signal, computed, inject } from '@angular/core';
import { VerificationStepper } from '../../../../shared/verification-stepper/verification-stepper';
import { UploadDropzoneComponent } from '../upload-dropzone/upload-dropzone';
import { DropzoneIcon } from '../../instructor-models/dropzone-icon';
import { FileValidation } from '../../../utils/file-validation.util';
import { validateVideoDuration } from '../../../utils/video.util';
import { InstructorApplicationStoreService } from '../../../../services/instructor-application-store.service';
import { InstructorApiService } from '../../../../services/instructor-api.service';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpEventType } from '@angular/common/http';
import { LoadingPopup } from '../../../loading-popup/loading-popup';

@Component({
  selector: 'app-submit-cv-step',
  standalone: true,
  imports: [VerificationStepper, UploadDropzoneComponent, LoadingPopup],
  templateUrl: './submit-cv-step.html',
  styleUrl: './submit-cv-step.css',
})
export class SubmitCvStep {
  readonly DropzoneIcon = DropzoneIcon;
  readonly about = signal('');
  readonly accepted = signal(false);
  readonly cvFile = signal<File | null>(null);
  readonly videoFile = signal<File | null>(null);
  readonly cvError = signal('');
  readonly videoError = signal('');
  readonly aboutError = signal('');

  readonly uploading = signal(false);
  readonly uploadProgress = signal(0);

  private store = inject(InstructorApplicationStoreService);
  private api = inject(InstructorApiService);

  private router = inject(Router);
  private route = inject(ActivatedRoute);

  private progressTimer?: number;

  private startFakeProgress() {
    this.progressTimer = window.setInterval(() => {
      if (this.uploadProgress() < 90) {
        this.uploadProgress.update((value) => value + 1);
      }
    }, 150);
  }

  private stopFakeProgress() {
    if (this.progressTimer) {
      clearInterval(this.progressTimer);
      this.progressTimer = undefined;
    }
  }

  async onFileSelected(
    field: 'cv',
    event: {
      file: File;
      onSuccess: () => void;
    },
  ) {
    if (field === 'cv') {
      const result = FileValidation.pdf(event.file);

      if (!result.valid) {
        this.cvError.set(result.message!);

        this.cvFile.set(null);

        return;
      }
      this.cvError.set('');

      event.onSuccess();
      this.cvFile.set(event.file);

      return;
    }
  }

  async onVideoSelected(event: { file: File; onSuccess: () => void }) {
    const result = FileValidation.video(event.file);

    if (!result.valid) {
      this.videoError.set(result.message!);

      this.videoFile.set(null);

      return;
    }

    const validDuration = await validateVideoDuration(event.file);

    if (!validDuration) {
      this.videoError.set('Video must not exceed 5 minutes.');

      this.videoFile.set(null);

      return;
    }

    this.videoError.set('');

    event.onSuccess();

    this.videoFile.set(event.file);
  }

  onAboutChange(value: string) {
    this.about.set(value);

    if (!value.trim()) {
      this.aboutError.set('Brief bio is required.');

      return;
    }

    if (value.length < 20) {
      this.aboutError.set('Bio must be at least 20 characters.');

      return;
    }

    if (value.length > 1000) {
      this.aboutError.set('Bio cannot exceed 1000 characters.');

      return;
    }

    this.aboutError.set('');
  }

  readonly canContinue = computed(() => {
    return (
      !!this.cvFile() &&
      !!this.videoFile() &&
      this.aboutError() === '' &&
      this.about().trim().length > 0 &&
      this.accepted()
    );
  });

  saveApplication(): void {
    if (!this.canContinue()) {
      return;
    }

    this.store.setApplication(this.cvFile()!, this.videoFile()!, this.about());

    const formData = this.store.createFormData();

    this.uploading.set(true);
    this.uploadProgress.set(0);

    this.startFakeProgress();

    this.api.apply(formData).subscribe({
      next: (event) => {
        if (event.type === HttpEventType.UploadProgress) {
          const progress = Math.round((100 * event.loaded) / (event.total ?? 1));

          this.uploadProgress.set(progress);
        }

        if (event.type === HttpEventType.Response) {
          this.stopFakeProgress();

          this.uploadProgress.set(100);

          setTimeout(() => {
            this.uploading.set(false);

            this.router.navigate(['../manual-review'], {
              relativeTo: this.route,
            });
          }, 300);
        }
      },

      error: (error) => {
        this.stopFakeProgress();
        this.uploading.set(false);
        this.uploadProgress.set(0);

        if (error.error?.message === 'You have already submitted an instructor application.') {
          this.checkApplicationStatus();
          return;
        }

        console.error(error);
      },
    });
  }

  checkApplicationStatus() {
    this.api.getApplicationStatus().subscribe({
      next: (response) => {
        switch (response.data) {
          case 'Pending':
            this.router.navigate(['../manual-review'], {
              relativeTo: this.route,
            });
            break;

          case 'Accepted':
            this.router.navigate(['../approved'], {
              relativeTo: this.route,
            });
            break;

          case 'Rejected':
            this.router.navigate(['../rejected'], {
              relativeTo: this.route,
            });
            break;

          case 'NotEligible':
            this.router.navigate(['../not-eligible'], {
              relativeTo: this.route,
            });
            break;

          case 'NotApplied':
            break;

          default:
            console.error('Unknown status');
            break;
        }
      },

      error: (err) => {
        const error = err as any;

        if (error.error?.message === 'You have already submitted an instructor application.') {
          this.checkApplicationStatus();
          return;
        }

        console.error(error);
      },
    });
  }
}
