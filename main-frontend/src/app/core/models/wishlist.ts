export interface WishlistItem {
  wishlistId: number;
  courseId: number;
  title: string;
  imageUrl: string | null;
  price: number;
  originalPrice: number | null;
  instructorName: string | null;
  averageRating: number | null;
  ratingCount: number | null;
  totalDurationInMinutes: number | null;
  viewCount: number | null;
  moduleCount: number | null;
}

export interface WishlistResponse {
  data: WishlistItem[];
  success: boolean;
  message: string;
  errors: any;
}

export interface WishlistActionResponse {
  success: boolean;
  message: string;
  errors: any;
}
