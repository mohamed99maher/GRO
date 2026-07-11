export interface EnrolledCourse {
  courseId: number;
  title: string;
  imageUrl: string | null;
  instructorName: string;
  instructorTitle: string | null;
  level: string;
  language: string;
  totalDurationInMinutes: number;
  averageRating: number;
  ratingCount: number;
  progressPercentage: number;
  enrolledAt: string;
}

export interface EnrolledCoursesResponse {
  data: EnrolledCourse[];
  success: boolean;
  message: string;
  errors: null | string[];
}
