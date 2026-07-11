import { CommonModule } from '@angular/common';
import { Component, computed, signal, inject } from '@angular/core';
import { ValidatorFn, ValidationErrors, FormArray, FormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink, RouterOutlet } from '@angular/router';
import { Info } from './info/info';
import { StudentInfo } from './student-info/student-info';
import { Profile as ProfileService } from '../../core/services/profile/profile';
import { BackendProfileData } from '../../core/models/profile';
import { AuthService } from '../../core/services/auth.service';




export type ProfileTab = 'personal' | 'notifications' | 'payment' | 'plans';

/** Requires the biography to contain at least `min` words. */
function minWordsValidator(min: number): ValidatorFn {
  return (control): ValidationErrors | null => {
    const value: string = (control.value ?? '').trim();
    if (!value) return null; // let `required` handle the empty case
    const wordCount = value.split(/\s+/).filter(Boolean).length;
    return wordCount < min ? { minWords: { requiredWords: min, actualWords: wordCount } } : null;
  };
}

/** Caps a FormArray of skills at `max` items. */
function maxSkillsValidator(max: number): ValidatorFn {
  return (control): ValidationErrors | null => {
    const arr = control as FormArray;
    return arr.length > max ? { maxSkills: { max, actual: arr.length } } : null;
  };
}


@Component({
  selector: 'app-profile',
  imports: [CommonModule, ReactiveFormsModule, RouterLink, RouterOutlet, Info, StudentInfo],
  templateUrl: './profile.html',
  styleUrl: './profile.css',
})
export class Profile {
      private readonly fb = new FormBuilder();
      private readonly authService = inject(AuthService);

  readonly userRole = computed<'instructor' | 'student'>(() => {
    const role = this.authService.userRole();
    return role === 'student' ? 'student' : 'instructor';
  });
  readonly profileData = signal<BackendProfileData | null>(null);

  readonly completionStats = computed(() => {
    const data = this.profileData();
    if (!data) return { percentage: 0, filled: 0, total: 0 };

    const checks: boolean[] = this.userRole() === 'student'
      ? [
          !!data.firstName,
          !!data.lastName,
          !!data.biography,
          !!data.interests?.[0]?.categoryName,
          !!data.adaptiveLevel,
          (data.interests?.[0]?.preferredTopics?.split(',').filter(t => t.trim()).length ?? 0) > 0,
          !!data.profilePictureUrl,
        ]
      : [
          !!data.firstName,
          !!data.lastName,
          !!data.biography,
          !!data.jobTitle,
          !!data.specialization,
          data.yearsOfExperience > 0,
          data.skills.length > 0,
          !!data.linkedIn,
          !!data.github,
          !!data.profilePictureUrl,
        ];

    const filled = checks.filter(Boolean).length;
    return { percentage: Math.round((filled / checks.length) * 100), filled, total: checks.length };
  });

  constructor(private profileService: ProfileService) {
    this.loadProfile();
  }

  private loadProfile(): void {
    this.profileService.getProfile().subscribe({
      next: (res) => {
        if (res.success) {
          this.profileData.set(res.data);
        }
      },
    });
  }

  readonly activeTab = signal<ProfileTab>('personal');
  readonly maxSkills = 5;
  readonly maxBioChars = 1000;
  readonly minBioWords = 50;

  readonly firstName = computed(() => this.authService.currentUser()?.firstName ?? '');
  readonly lastName = computed(() => this.authService.currentUser()?.lastName ?? '');
  readonly userEmail = signal(localStorage.getItem('email') || '');
  readonly initials = computed(() => {
    const f = this.firstName()[0] || '';
    const l = this.lastName()[0] || '';
    return (f + l).toUpperCase() || 'NA';
  });

  readonly avatarPreview = signal<string | null>(localStorage.getItem('profilePictureUrl'));
  readonly isDraggingImage = signal(false);
  readonly submitted = signal(false);

  readonly specializations = [
    'Software Engineering',
    'UI/UX Design',
    'Data Science',
    'Product Management',
    'Marketing',
  ];

  readonly profileForm: FormGroup = this.fb.group({
    firstName: ['Noha', [Validators.required]],
    lastName: ['Abdelmeged', [Validators.required]],
    biography: [
      '',
      [Validators.required, Validators.maxLength(this.maxBioChars), minWordsValidator(this.minBioWords)],
    ],
    jobTitle: ['UI / UX', [Validators.required]],
    specialization: ['Software Engineering', [Validators.required]],
    yearsOfExperience: [5, [Validators.required, Validators.min(0), Validators.max(60)]],
    skills: this.fb.array([this.fb.control('HTML5')], [maxSkillsValidator(this.maxSkills)]),
    newSkill: [''],
    linkedin: [''],
    github: [''],
  });

  get skills(): FormArray<FormControl<string>> {
    return this.profileForm.get('skills') as FormArray<FormControl<string>>;
  }

  get bioLength(): number {
    return (this.profileForm.get('biography')?.value ?? '').length;
  }

  get canAddMoreSkills(): boolean {
    return this.skills.length < this.maxSkills;
  }

  addSkill(): void {
    const control = this.profileForm.get('newSkill');
    const value = (control?.value ?? '').trim();
    if (!value || !this.canAddMoreSkills) return;

    const alreadyExists = this.skills.controls.some(
      (c) => c.value.toLowerCase() === value.toLowerCase()
    );
    if (alreadyExists) {
      control?.reset('');
      return;
    }

    this.skills.push(this.fb.control(value, { nonNullable: true }));
    control?.reset('');
  }

  onSkillInputKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' || event.key === ',') {
      event.preventDefault();
      this.addSkill();
    }
  }

  removeSkill(index: number): void {
    this.skills.removeAt(index);
  }

  onImageDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDraggingImage.set(true);
  }

  onImageDragLeave(): void {
    this.isDraggingImage.set(false);
  }

  onImageDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDraggingImage.set(false);
    const file = event.dataTransfer?.files?.[0];
    if (file) this.handleImageFile(file);
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (file) this.handleImageFile(file);
    input.value = '';
  }

  private handleImageFile(file: File): void {
    const validTypes = ['image/png', 'image/jpeg', 'image/webp'];
    const maxBytes = 2 * 1024 * 1024; // 2MB
    if (!validTypes.includes(file.type) || file.size > maxBytes) {
      return;
    }
    const reader = new FileReader();
    reader.onload = () => this.avatarPreview.set(reader.result as string);
    reader.readAsDataURL(file);
  }

  setActiveTab(tab: ProfileTab): void {
    this.activeTab.set(tab);
  }

  onSubmit(): void {
    this.submitted.set(true);
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }
    // eslint-disable-next-line no-console
    console.log('Profile saved:', this.profileForm.getRawValue());
  }
}
