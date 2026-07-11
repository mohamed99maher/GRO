import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class InstructorApplicationStoreService {
  readonly idCard = signal<File | null>(null);

  readonly selfie = signal<File | null>(null);

  readonly cv = signal<File | null>(null);

  readonly video = signal<File | null>(null);

  readonly bio = signal('');

  setIdentity(idCard: File, selfie: File) {
    this.idCard.set(idCard);
    this.selfie.set(selfie);
  }

  setApplication(cv: File, video: File, bio: string) {
    this.cv.set(cv);
    this.video.set(video);
    this.bio.set(bio);
  }

  clear() {
    this.idCard.set(null);
    this.selfie.set(null);
    this.cv.set(null);
    this.video.set(null);
    this.bio.set('');
  }

  createFormData(): FormData {
    const formData = new FormData();

    formData.append('Bio', this.bio());

    formData.append('Cv', this.cv()!);

    formData.append('DemoVideo', this.video()!);

    formData.append('IdCardImage', this.idCard()!);

    formData.append('SelfieWithIdImage', this.selfie()!);

    return formData;
  }
}
