export interface CourseDetails {
  id: number;
  title: string;
  price: number;
  originalPrice: null;
  imageUrl: string;
  categoryId?: number;
  description: string;
  instructorName: string;
  instructorTitle: string;
  instructorImageUrl?: string;
  tags?: string[];
  prerequisites?: string[];
  outcomes?: string[];
  categoryName: string;
  level: string;
  language: string;
  totalDurationInMinutes: number;
  averageRating: number;
  ratingCount: number;
  viewCount: number;
  freePreviewCount: number;
  hasAccess: boolean;
  modules: Module[];
}

export interface Module {
  id: number;
  title: string;
  displayOrder: number;
  lectures: Lecture[];
}

export interface Lecture {
  id: number;
  title: string;
  videoUrl: null | string;
  isFreePreview: boolean;
  isLocked: boolean;
  durationInMinutes: number;
  displayOrder: number;
  questions: Question[];
}

interface Question {
  id: number;
  questionText: string;
  options: string[];
  topic: string;
}
