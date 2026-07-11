export interface CreateDraftCourseRequest {
  title: string;
}

export interface CreateDraftCourseResponse {
  courseId: number;
}

export type CourseReviewStatus = 'None' | 'Pending' | 'Approved' | 'Rejected';
