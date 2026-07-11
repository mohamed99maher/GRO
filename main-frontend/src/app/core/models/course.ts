export interface CourseDto {
  id: number;
  title: string;
  price: number;
  instructorName: string;
  categoryName: string;
  imageUrl: string;
  createdAt: string;
  level: string;
  language: string;
  totalDurationInMinutes: number;
  averageRating: number;
  ratingCount: number;
  originalPrice:number
}

export interface PaginationMetadata {
  currentPage: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNext: boolean;
  hasPrevious: boolean;
}

export interface ApiResponse<T> {
  data: {
    items: T[];
    metadata: PaginationMetadata;
  };
  success: boolean;
  message: string;
  errors: null | string[];
}

export interface SearchFilters {
  rating?: string;
  language?: string;
  level?: string;
  videoDuration?: string;
  categoryId?: number;
  subtitles?: boolean;
  subtitleMode?: 'auto' | 'off';
  price?: string;
}
