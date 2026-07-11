import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ApiResponse, CourseDto } from '../../models/course';
import { RatingDistributionResponse, RatingsResponse } from '../../models/rating-distribution';

@Injectable({
  providedIn: 'root',
})
export class CourseService {
  private readonly httpClient = inject(HttpClient);

  GetRelatedCourses(
    categoryId: number,
    pageSize: number = 6,
  ): Observable<ApiResponse<CourseDto>> {
    return this.GetCourseBySearch({
      categoryId,
      orderBy: 'ratingdesc',
      pageSize,
    });
  }

  GetCourseRatings(
    courseId: number,
    pageNumber: number = 1,
    pageSize: number = 5,
  ): Observable<RatingsResponse> {
    return this.httpClient.get<RatingsResponse>(
      `${environment.baseUrl}/Courses/${courseId}/ratings?pageNumber=${pageNumber}&pageSize=${pageSize}`,
    );
  }

  GetRatingDistribution(courseId: number): Observable<RatingDistributionResponse> {
    return this.httpClient.get<RatingDistributionResponse>(
      `${environment.baseUrl}/Courses/${courseId}/rating-distribution`,
    );
  }

  GetTrendingCourses(): Observable<ApiResponse<CourseDto>> {
    return this.httpClient.get<ApiResponse<CourseDto>>(
      environment.baseUrl + `/Courses?OrderBy=ratingdesc&PageSize=6`,
    );
  }
  GetCoursesById(id: number): Observable<any> {
    return this.httpClient.get(environment.baseUrl + `/Courses/${id}`);
  }

  GetLectureVideoUrl(lectureId: number): Observable<{ data: string; success: boolean; message: string }> {
    return this.httpClient.get<{ data: string; success: boolean; message: string }>(
      environment.baseUrl + `/Lectures/${lectureId}/video`,
    );
  }

  GetCourseBySearch(params?: {
    searchTerm?: string;
    level?: string;
    language?: string;
    hasSubtitles?: boolean;
    minDuration?: number;
    maxDuration?: number;
    minRating?: number;
    categoryId?: number;
    orderBy?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Observable<ApiResponse<CourseDto>> {
    let url = environment.baseUrl + `/Courses`;
    const query: string[] = [];
    if (params?.searchTerm != null)
      query.push(`SearchTerm=${encodeURIComponent(params.searchTerm)}`);
    if (params?.level) query.push(`Level=${encodeURIComponent(params.level)}`);
    if (params?.language) query.push(`Language=${encodeURIComponent(params.language)}`);
    if (params?.hasSubtitles != null) query.push(`HasSubtitles=${params.hasSubtitles}`);
    if (params?.minDuration != null) query.push(`MinDuration=${params.minDuration}`);
    if (params?.maxDuration != null) query.push(`MaxDuration=${params.maxDuration}`);
    if (params?.minRating != null) query.push(`MinRating=${params.minRating}`);
    if (params?.categoryId != null) query.push(`CategoryId=${params.categoryId}`);
    if (params?.orderBy) query.push(`OrderBy=${encodeURIComponent(params.orderBy)}`);
    query.push(`PageNumber=${params?.pageNumber ?? 1}`);
    query.push(`PageSize=${params?.pageSize ?? 10}`);
    if (query.length) url += `?${query.join('&')}`;
    return this.httpClient.get<ApiResponse<CourseDto>>(url);
  }
}
