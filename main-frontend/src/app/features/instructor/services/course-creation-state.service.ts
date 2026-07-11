import { Injectable, signal } from '@angular/core';
import { CourseReviewStatus } from '../models/course';

@Injectable({
  providedIn: 'root',
})
export class CourseCreationStateService {
  readonly course = signal({
    title: '',
    description: '',

    language: 'English',

    level: 'Beginner',

    hasSubtitles: false,

    isFree: false,

    price: 0,

    couponCode: '',

    discount: null as number | null,

    maxUses: null as number | null,

    tags: [] as string[],
    prerequisites: [''],

    outcomes: ['', ''],

    imageUrl: '',

    previewVideoUrl: '',

    reviewStatus: 'None' as CourseReviewStatus,
    categoryId: null as number | null,
  });

  readonly previewUploadState = signal<'empty' | 'uploading' | 'success'>('empty');
}
