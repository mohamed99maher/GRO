import { CommonModule } from '@angular/common';
import { Component, effect, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Profile } from '../../../core/services/profile/profile';
import { BackendProfileData } from '../../../core/models/profile';


interface NotificationOption {
  key: 'emailNotifications' | 'newEnrollments' | 'newReviews' | 'earningsUpdates';
  title: string;
  description: string;
}



@Component({
  selector: 'app-notifications',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './notifications.html',
  styleUrl: './notifications.css',
})
export class Notifications {
      private readonly fb = new FormBuilder();

  readonly options: NotificationOption[] = [
    {
      key: 'emailNotifications',
      title: 'Email Notifications',
      description: 'Receive global summary emails and account-related alerts directly to your inbox.',
    },
    {
      key: 'newEnrollments',
      title: 'New Student Enrollments',
      description: 'Get notified when the quality assurance team reviews your newly submitted course content.',
    },
    {
      key: 'newReviews',
      title: 'New Reviews & Ratings',
      description: 'Stay on top of student feedback with instant alerts for every new rating and text review.',
    },
    {
      key: 'earningsUpdates',
      title: 'Earnings & Withdrawal Updates',
      description: 'Confirmation of monthly earnings processing and withdrawal request status changes.',
    },
  ];

  private profileService = inject(Profile);
  private profileData: BackendProfileData | null = null;

  readonly notificationsForm: FormGroup = this.fb.group({
    emailNotifications: [true],
    newEnrollments: [false],
    newReviews: [false],
    earningsUpdates: [false],
  });

  constructor() {
    effect(() => {
      const data = this.profileService.profileData();
      if (data) {
        this.profileData = data;
        this.notificationsForm.patchValue({
          emailNotifications: data.emailNotifications,
          newEnrollments: data.newEnrollments,
          newReviews: data.newReviews,
          earningsUpdates: data.earningsUpdates,
        });
      }
    });
  }

  toggle(key: NotificationOption['key']): void {
    const control = this.notificationsForm.get(key);
    control?.setValue(!control.value);
  }

  onSubmit(): void {
    if (!this.profileData) return;
    const payload: BackendProfileData = {
      ...this.profileData,
      ...this.notificationsForm.getRawValue(),
    };
    this.profileService.updateProfile(payload).subscribe();
  }

}
