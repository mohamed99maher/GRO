import { Component, signal } from '@angular/core';
import { ValidatorFn, ValidationErrors, FormArray, FormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { InstructorFormModel } from '../../../core/models/profile';
import { CommonModule } from '@angular/common';
import { Profile } from '../../../core/services/profile/profile';
import { CategoryService } from '../../../core/services/Category.service';




function minWordsValidator(min: number): ValidatorFn {
  return (control): ValidationErrors | null => {
    const value: string = (control.value ?? '').trim();
    if (!value) return null;
    const wordCount = value.split(/\s+/).filter(Boolean).length;
    return wordCount < min ? { minWords: { requiredWords: min, actualWords: wordCount } } : null;
  };
}

function maxSkillsValidator(max: number): ValidatorFn {
  return (control): ValidationErrors | null => {
    const arr = control as FormArray;
    return arr.length > max ? { maxSkills: { max, actual: arr.length } } : null;
  };
}



@Component({
  selector: 'app-info',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './info.html',
  styleUrl: './info.css',
})
export class Info {
   private readonly fb = new FormBuilder();

  readonly maxSkills = 5;
  readonly maxBioChars = 1000;
  readonly minBioWords = 50;

  readonly avatarPreview = signal<string | null>(null);
  readonly isDraggingImage = signal(false);
  readonly submitted = signal(false);
  readonly loading = signal(false);

  readonly specializations = signal<string[]>([]);

  readonly profileForm: FormGroup = this.fb.group({
    firstName: ['', [Validators.required]],
    lastName: ['', [Validators.required]],
    biography: [
      '',
      [Validators.required, Validators.maxLength(this.maxBioChars), minWordsValidator(this.minBioWords)],
    ],
    jobTitle: ['', [Validators.required]],
    specialization: ['', [Validators.required]],
    yearsOfExperience: [0, [Validators.required, Validators.min(0), Validators.max(60)]],
    skills: this.fb.array<FormControl<string>>([], [maxSkillsValidator(this.maxSkills)]),
    newSkill: [''],
    linkedin: [''],
    github: [''],
  });

  constructor(
    private profileService: Profile,
    private categoryService: CategoryService,
  ) {}

  ngOnInit(): void {
    this.loading.set(true);

    this.categoryService.getCategories().subscribe({
      next: (res) => {
        if (res.success) {
          this.specializations.set(res.data.map((c) => c.name));
        }
      },
    });

    this.profileService.getProfile().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          const form = this.profileService.mapToInstructorForm(res.data);
          this.profileForm.patchValue({
            firstName: form.firstName,
            lastName: form.lastName,
            biography: form.biography,
            jobTitle: form.jobTitle,
            specialization: form.specialization,
            yearsOfExperience: form.yearsOfExperience,
            linkedin: form.linkedin,
            github: form.github,
          });
          this.skills.clear();
          form.skills.forEach((skill) => {
            this.skills.push(this.fb.control(skill, { nonNullable: true }));
          });
          if (res.data.profilePictureUrl) {
            this.avatarPreview.set(res.data.profilePictureUrl);
          }
        }
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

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
    const maxBytes = 2 * 1024 * 1024;
    if (!validTypes.includes(file.type) || file.size > maxBytes) return;

    this.profileService.uploadProfilePicture(file).subscribe({
      next: (res) => {
        if (res.success && res.data?.profilePictureUrl) {
          this.avatarPreview.set(res.data.profilePictureUrl);
        }
      },
    });
  }

  onSubmit(): void {
    this.submitted.set(true);
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    const raw = this.profileForm.getRawValue();
    const rawForm: InstructorFormModel = {
      firstName: raw.firstName,
      lastName: raw.lastName,
      biography: raw.biography,
      jobTitle: raw.jobTitle,
      specialization: raw.specialization,
      yearsOfExperience: raw.yearsOfExperience,
      skills: this.skills.controls.map((c) => c.value),
      linkedin: raw.linkedin,
      github: raw.github,
    };

    const payload = this.profileService.mapInstructorToApi(rawForm);
    this.profileService.updateProfile(payload).subscribe({
      next: () => {
        this.submitted.set(false);
      },
      error: () => {
        this.submitted.set(false);
      },
    });
  }
}
