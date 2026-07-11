import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, FormControl, FormArray } from '@angular/forms';
import { StudentFormModel } from '../../../core/models/profile';
import { Profile } from '../../../core/services/profile/profile';
import { CategoryService } from '../../../core/services/Category.service';
import { Category } from '../../../core/models/category';

@Component({
  selector: 'app-student-info',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './student-info.html',
  styleUrl: './student-info.css',
})
export class StudentInfo {
   private readonly fb = new FormBuilder();

  readonly maxBioChars = 1000;

  readonly avatarPreview = signal<string | null>(null);
  readonly isDraggingImage = signal(false);
  readonly submitted = signal(false);
  readonly loading = signal(false);

  readonly interests = signal<string[]>([]);
  readonly categories = signal<Category[]>([]);

  readonly skillLevels = [
    'Beginner',
    'Intermediate',
    'Advanced',
    'Expert',
  ];

  readonly studentForm: FormGroup = this.fb.group({
    lastName: ['', [Validators.required]],
    firstName: ['', [Validators.required]],
    interest: [''],
    skillLevel: [''],
    tags: this.fb.array<FormControl<string>>([]),
    newTag: [''],
    biography: ['', [Validators.maxLength(this.maxBioChars)]],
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
          this.categories.set(res.data);
          this.interests.set(res.data.map((c) => c.name));
        }
      },
    });

    this.profileService.getProfile().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          const form = this.profileService.mapToStudentForm(res.data);
          this.studentForm.patchValue({
            lastName: form.lastName,
            firstName: form.firstName,
            biography: form.biography,
            interest: form.interest,
            skillLevel: form.skillLevel,
          });
          this.tags.clear();
          form.tags.forEach((tag) => {
            this.tags.push(this.fb.control(tag, { nonNullable: true }));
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

  get tags(): FormArray<FormControl<string>> {
    return this.studentForm.get('tags') as FormArray<FormControl<string>>;
  }

  get canAddMoreTags(): boolean {
    return true;
  }

  get bioLength(): number {
    return (this.studentForm.get('biography')?.value ?? '').length;
  }

  addTag(): void {
    const control = this.studentForm.get('newTag');
    const value = (control?.value ?? '').trim();
    if (!value) return;

    const alreadyExists = this.tags.controls.some(
      (c) => c.value.toLowerCase() === value.toLowerCase()
    );
    if (alreadyExists) {
      control?.reset('');
      return;
    }

    this.tags.push(this.fb.control(value, { nonNullable: true }));
    control?.reset('');
  }

  onTagInputKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' || event.key === ',') {
      event.preventDefault();
      this.addTag();
    }
  }

  removeTag(index: number): void {
    this.tags.removeAt(index);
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
    if (this.studentForm.invalid) {
      this.studentForm.markAllAsTouched();
      return;
    }

    const raw = this.studentForm.getRawValue();
    const selected = this.categories().find((c) => c.name === raw.interest);
    const rawForm: StudentFormModel = {
      firstName: raw.firstName,
      lastName: raw.lastName,
      biography: raw.biography,
      interest: raw.interest,
      categoryId: selected?.id ?? 0,
      skillLevel: raw.skillLevel,
      tags: this.tags.controls.map((c) => c.value),
    };

    const payload = this.profileService.mapStudentToApi(rawForm);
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
