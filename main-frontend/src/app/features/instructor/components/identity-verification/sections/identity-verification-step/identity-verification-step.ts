import { Component, signal, computed, output, inject } from '@angular/core';
import { VerificationStepper } from '../../../../shared/verification-stepper/verification-stepper';
import { UploadDropzoneComponent } from '../upload-dropzone/upload-dropzone';
import { FileValidation } from '../../../utils/file-validation.util';
import { InstructorApplicationStoreService } from '../../../../services/instructor-application-store.service';
import { ActivatedRoute, Router } from '@angular/router';

type IdentityFileType = 'id' | 'selfie';

@Component({
  standalone: true,
  selector: 'app-identity-verification-step',
  imports: [VerificationStepper, UploadDropzoneComponent],
  templateUrl: './identity-verification-step.html',
  styleUrl: './identity-verification-step.css',
})
export class IdentityVerificationStep {
  readonly confirmed = signal(false);
  readonly idFile = signal<File | null>(null);
  readonly selfieFile = signal<File | null>(null);
  readonly continueClicked = output<void>();
  readonly idError = signal('');
  readonly selfieError = signal('');
  // private flow = inject(InstructorFlowService);
  private store = inject(InstructorApplicationStoreService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  onFileSelected(
    field: IdentityFileType,
    event: {
      file: File;
      onSuccess: () => void;
    },
  ): void {
    const result = FileValidation.image(event.file);

    if (field === 'id') {
      if (!result.valid) {
        this.idError.set(result.message!);
        this.idFile.set(null);
        return;
      }

      this.idError.set('');
      this.idFile.set(event.file);
      event.onSuccess();
      return;
    }

    if (!result.valid) {
      this.selfieError.set(result.message!);
      this.selfieFile.set(null);
      return;
    }

    this.selfieError.set('');
    this.selfieFile.set(event.file);
    event.onSuccess();
  }

  readonly canContinue = computed(
    () => !!this.confirmed() && !!this.idFile() && !!this.selfieFile(),
  );

  onConfirmationChange(event: Event): void {
    this.confirmed.set((event.target as HTMLInputElement).checked);
  }

  continue() {
    if (!this.idFile() || !this.selfieFile()) {
      return;
    }

    this.store.setIdentity(this.idFile()!, this.selfieFile()!);

    this.router.navigate(['../submit-cv'], { relativeTo: this.route });
  }
}
