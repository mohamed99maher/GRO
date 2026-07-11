import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../environments/environment';

export interface DashboardStatsDto {
  totalUsers: number;
  totalStudents: number;
  totalInstructors: number;
  activeUsers: number;
  publishedCourses: number;
  pendingCourses: number;
  instructorApplications: number;
  aiSourceTopics: number;
}

export interface ActivityDto {
  id: number;
  initials: string;
  text: string;
  boldText?: string;
  textSuffix?: string;
  time: string;
  role?: string;
  type: 'instructor' | 'student' | 'ai';
}

export interface PaginationMetadata {
  currentPage: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNext: boolean;
  hasPrevious: boolean;
}

export interface PagedResult<T> {
  items: T[];
  metadata: PaginationMetadata;
}

export interface UserListItemDto {
  id: number;
  name: string;
  firstName: string;
  lastName: string;
  email: string;
  role: 'Instructor' | 'Student';
  coursesCount: number;
  joinDate: string;
  lastSeen: string;
  lastSeenSubtitle?: string;
  isActive: boolean;
  avatarUrl: string;
}

export interface CertificateItemDto {
  name: string;
  size: string;
}

export interface RoadmapItemDto {
  name: string;
  progress: number;
}

export interface LearningCourseItemDto {
  name: string;
  progress: number;
  status: string;
  certificate: string;
}

export interface FeedbackItemDto {
  courseName: string;
  reviewer: string;
  comment: string;
  timeAgo: string;
  rating: number;
  likes: number;
}

export interface InstructorCourseProfileDto {
  name: string;
  category: string;
  studentsCount: number;
  rating: number | null;
  lastUpdated: string;
  status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject';
}

export interface UserDetailDto {
  id: number;
  name: string;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  isActive: boolean;
  avatarUrl: string;
  certificates: CertificateItemDto[];
  roadmaps: RoadmapItemDto[];
  learningCourses: LearningCourseItemDto[];
  feedbacks: FeedbackItemDto[];
  instructorCourses: InstructorCourseProfileDto[];
  briefBio?: string;
  demoVideoUrl?: string;
  cvPdfPath?: string;
  idCardImageUrl?: string;
  selfieWithIdImageUrl?: string;
  screeningReason?: string;
  qualificationScore?: number;
}

export interface BulkEmailDto {
  userIds: number[];
  subject: string;
  body: string;
}

export interface AdminCourseListItemDto {
  id: number;
  instructorName: string;
  instructorEmail: string;
  courseName: string;
  date: string;
  category: string;
  status: string;
  avatarUrl: string;
}

export interface UpdateCourseStatusDto {
  status: string;
}

export interface AiSourceDto {
  id: number;
  topicName: string;
  sourceName: string;
  sourceUrl: string;
  requests: number;
  roadmaps: number;
  sourceType: 'Official' | 'Trusted' | 'Educational';
}

export interface UpdateAiSourceDto {
  sourceUrl: string;
  sourceType: string;
}

export interface InstructorApplicationDashboardDto {
  id: number;
  name: string;
  email: string;
  date: string;
  aiScore: number;
  aiStatus: string;
  identityStatus: string;
  adminAction: string;
  avatarUrl: string;
}

export interface InstructorApplicationDetailDto {
  id: number;
  userId: string;
  briefBio: string;
  cvPdfPath: string;
  demoVideoUrl: string;
  idCardImageUrl: string;
  selfieWithIdImageUrl: string;
  qualificationScore: number;
  screeningReason: string;
  decision: string;
}

export interface UpdateInstructorDecisionDto {
  decision: string;
}

export interface AdminCourseDetailDto {
  id: number;
  title: string;
  description: string;
  price: number;
  originalPrice: number | null;
  imageUrl: string | null;
  categoryName: string;
  status: string;
  level: string;
  language: string;
  totalDurationInMinutes: number;
  averageRating: number;
  instructorName: string;
  instructorEmail: string;
  instructorAvatarUrl: string | null;
  instructorTitle: string | null;
  outcomes: string[];
  prerequisites: string[];
  skills: string[];
  modules: AdminModuleDetailDto[];
}

export interface AdminModuleDetailDto {
  id: number;
  title: string;
  displayOrder: number;
  lectures: AdminLectureDetailDto[];
}

export interface AdminLectureDetailDto {
  id: number;
  title: string;
  durationInMinutes: number;
  videoUrl: string | null;
  isFreePreview: boolean;
  displayOrder: number;
}

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly http = inject(HttpClient);
  private readonly api = environment.apiUrl;

  getDashboardStats(): Observable<DashboardStatsDto> {
    return this.http.get<DashboardStatsDto>(`${this.api}/admin/dashboard/stats`);
  }

  getActivities(): Observable<ActivityDto[]> {
    return this.http.get<ActivityDto[]>(`${this.api}/admin/activities`);
  }

  getUsers(params?: { searchTerm?: string; isActive?: string; role?: string; pageNumber?: number; pageSize?: number }): Observable<PagedResult<UserListItemDto>> {
    let p = new HttpParams();
    if (params?.searchTerm) p = p.set('searchTerm', params.searchTerm);
    if (params?.isActive) p = p.set('isActive', params.isActive);
    if (params?.role) p = p.set('role', params.role);
    if (params?.pageNumber) p = p.set('pageNumber', params.pageNumber);
    if (params?.pageSize) p = p.set('pageSize', params.pageSize);
    return this.http.get<PagedResult<UserListItemDto>>(`${this.api}/admin/users`, { params: p });
  }

  getUserDetail(id: number): Observable<UserDetailDto> {
    return this.http.get<any>(`${this.api}/admin/users/${id}`).pipe(
      map(res => (res?.data ?? res) as UserDetailDto)
    );
  }

  sendBulkEmail(dto: BulkEmailDto): Observable<any> {
    return this.http.post(`${this.api}/admin/users/bulk-email`, dto);
  }

  getAdminCourses(params?: { searchTerm?: string; category?: string; status?: string; sortDir?: string; pageNumber?: number; pageSize?: number }): Observable<PagedResult<AdminCourseListItemDto>> {
    let p = new HttpParams();
    if (params?.searchTerm) p = p.set('searchTerm', params.searchTerm);
    if (params?.category) p = p.set('category', params.category);
    if (params?.status) p = p.set('status', params.status);
    if (params?.sortDir) p = p.set('sortDir', params.sortDir);
    if (params?.pageNumber) p = p.set('pageNumber', params.pageNumber);
    if (params?.pageSize) p = p.set('pageSize', params.pageSize);
    return this.http.get<PagedResult<AdminCourseListItemDto>>(`${this.api}/admin/courses`, { params: p });
  }

  getCourseDetail(id: number): Observable<AdminCourseDetailDto> {
    return this.http.get<any>(`${this.api}/admin/courses/${id}`).pipe(
      map(res => (res?.data ?? res) as AdminCourseDetailDto)
    );
  }

  updateCourseStatus(id: number, dto: UpdateCourseStatusDto): Observable<any> {
    return this.http.patch(`${this.api}/admin/courses/${id}/status`, dto);
  }

  getAiSources(params?: { searchTerm?: string; type?: string; sortBy?: string; sortDir?: string; pageNumber?: number; pageSize?: number }): Observable<PagedResult<AiSourceDto>> {
    let p = new HttpParams();
    if (params?.searchTerm) p = p.set('searchTerm', params.searchTerm);
    if (params?.type) p = p.set('type', params.type);
    if (params?.sortBy) p = p.set('sortBy', params.sortBy);
    if (params?.sortDir) p = p.set('sortDir', params.sortDir);
    if (params?.pageNumber) p = p.set('pageNumber', params.pageNumber);
    if (params?.pageSize) p = p.set('pageSize', params.pageSize);
    return this.http.get<PagedResult<AiSourceDto>>(`${this.api}/admin/ai-sources`, { params: p });
  }

  updateAiSource(id: number, dto: UpdateAiSourceDto): Observable<any> {
    return this.http.patch(`${this.api}/admin/ai-sources/${id}`, dto);
  }

  getInstructorApplications(params?: { searchTerm?: string; aiStatus?: string; adminAction?: string; pageNumber?: number; pageSize?: number }): Observable<PagedResult<InstructorApplicationDashboardDto>> {
    let p = new HttpParams();
    if (params?.searchTerm) p = p.set('searchTerm', params.searchTerm);
    if (params?.aiStatus) p = p.set('aiStatus', params.aiStatus);
    if (params?.adminAction) p = p.set('adminAction', params.adminAction);
    if (params?.pageNumber) p = p.set('pageNumber', params.pageNumber);
    if (params?.pageSize) p = p.set('pageSize', params.pageSize);
    return this.http.get<PagedResult<InstructorApplicationDashboardDto>>(`${this.api}/instructorapplications/dashboard`, { params: p });
  }

  getInstructorApplicationDetail(id: number): Observable<InstructorApplicationDetailDto> {
    return this.http.get<InstructorApplicationDetailDto>(`${this.api}/instructorapplications/${id}`);
  }

  updateInstructorDecision(id: number, dto: UpdateInstructorDecisionDto): Observable<any> {
    return this.http.put(`${this.api}/instructorapplications/${id}/decision`, dto);
  }
}
