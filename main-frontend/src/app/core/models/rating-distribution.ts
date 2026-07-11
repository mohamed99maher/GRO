import { PaginationMetadata } from './course';

export interface RatingDistribution {
  oneStar: number;
  twoStars: number;
  threeStars: number;
  fourStars: number;
  fiveStars: number;
}

export interface RatingItem {
  id: number;
  stars: number;
  reviewComment: string | null;
  studentName: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface RatingsData {
  distribution: RatingDistribution;
  ratings: {
    items: RatingItem[];
    metadata: PaginationMetadata;
  };
}

export interface RatingsResponse {
  data: RatingsData;
  success: boolean;
  message: string;
  errors: null | string[];
}

export interface RatingDistributionResponse {
  data: RatingDistribution;
  success: boolean;
  message: string;
  errors: null | string[];
}
