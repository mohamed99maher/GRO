export interface InstructorNavItem {
  label: string;
  icon: string;
  route?: string;
  active?: boolean;
}

export interface InstructorLesson {
  id: number;
  title: string;
  access: 'paid' | 'free';
  expanded: boolean;

  uploadState: 'empty' | 'uploading' | 'success' | 'failed';
  uploadProgress: number;

  videoUrl: string;
  durationInMinutes: number;
  displayOrder: number;
  fullTranscript: string;
  summaryPointsJson: string;

  fileSize?: string;
  isEditing?: boolean;

  draftTitle?: string;
  draftAccess?: 'free' | 'paid';
}

export interface InstructorCourseCard {
  id: number;
  title: string;
  lessons: number;
  price: string;
  students: number;
  rating: string;
  revenue: string;
  status: InstructorCourseStatus;
}

export interface ReviewSummaryItem {
  label: string;
  value: string;
}

export interface InstructorStatCard {
  label: string;
  value: string;
  icon: string;
}

export interface CourseLeaderboardRow {
  rank: number;
  courseName: string;
  students: number;
  rating: string;
  earnings: string;
}

export type InstructorCourseStatus = 'published' | 'under-review' | 'archived' | 'draft';

export interface InstructorCourseLevel {
  id: number;
  title: string;
  displayOrder: number;
  expanded: boolean;
  isAddingLesson: boolean;

  lessons: InstructorLesson[];

  draftLesson: {
    title: string;
    access: 'paid' | 'free';
  };
}

export interface PreviewRequirement {
  label: string;
  value: string;
}

export interface RevenueLine {
  label: string;
  value: string;
  tone?: 'success' | 'danger';
}

export interface DashboardActivity {
  title: string;
  description: string;
  time: string;
  meta: string;
}

export interface DashboardStat {
  label: string;
  value: string;
  icon: string;
  change: string;
}

export interface DashboardCourse {
  title: string;
  category: string;
  lessons: number;
  students: number;
  rating: string;
  revenue: string;
  progress: number;
  accent: string;
}

export interface CourseSection {
  moduleId: number;
  title: string;
  displayOrder: number;
  lessons: number;
}

export interface InstructorMyCourse {
  id: number;
  title: string;
  imageUrl: string | null;

  price: number;
  lessonsCount: number;

  studentsCount: number;
  rating: number;
  revenue: number;

  status: 'published' | 'draft' | 'under-review' | 'archived';
}

export interface InstructorMyCoursesResponse {
  publishedCount: number;
  draftCount: number;
  underReviewCount: number;
  archivedCount: number;
  courses: InstructorMyCourse[];
}

export interface InstructorOverviewResponse {
  firstName: string;
  totalCourses: number;
  averageRating: number;
  totalStudents: number;
  totalEarnings: number;
}

export interface CourseLeaderboardEntry {
  rank: number;
  courseName: string;
  students: number;
  rating: number;
  earnings: number;
}

export interface WalletData {
  fullName: string;
  totalRevenue: number;
  currentBalance: number;
  totalWithdrawals: number;
  todayRevenue: number;
}

export interface PaymentMethod {
  id: number;
  method: string;
  details: string;
  isDefault: boolean;
}

export interface WithdrawalRecord {
  date: string;
  time: string;
  method: string;
  amount: number;
  status: string;
}
