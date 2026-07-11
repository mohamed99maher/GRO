import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { HttpEvent, HttpRequest } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GeneralResult } from '../models/general-result';
import { CreateDraftCourseRequest, CreateDraftCourseResponse } from '../models/course';
import { ModuleResponse } from '../models/module';
import { CreateLectureRequest, CreateLectureResponse } from '../models/lecture';
import { VideoUploadResponse } from '../models/video';
import { UpdateLectureRequest } from '../models/update-lecture';
import { Category } from '../models/category';
import {
  InstructorMyCoursesResponse,
  InstructorOverviewResponse,
  CourseLeaderboardEntry,
  WalletData,
  PaymentMethod,
  WithdrawalRecord,
} from '../interfaces/instructor-dashboard.interface';

@Injectable({
  providedIn: 'root',
})
export class InstructorApiService {
  private http = inject(HttpClient);

  apply(formDate: FormData): Observable<HttpEvent<any>> {
    return this.http.post<any>(`${environment.baseUrl}/InstructorApplications/apply`, formDate, {
      observe: 'events',
      reportProgress: true,
    });
  }

  getApplicationStatus() {
    return this.http.get<{
      data: string;
      success: boolean;
      message: string;
    }>(`${environment.baseUrl}/InstructorApplications/status`);
  }

  createDraftCourse(request: CreateDraftCourseRequest) {
    return this.http.post<GeneralResult<CreateDraftCourseResponse>>(
      `${environment.baseUrl}/Courses/draft`,
      request,
    );
  }

  updateDraftCourse(courseId: number, body: { title: string }) {
    return this.http.put<GeneralResult<any>>(`${environment.baseUrl}/Courses/${courseId}`, body);
  }

  createModule(body: { title: string; courseId: number; displayOrder: number }) {
    return this.http.post<GeneralResult<ModuleResponse>>(`${environment.baseUrl}/Modules`, body);
  }

  createDraftLecture(body: CreateLectureRequest) {
    console.log('Service Body =>', body);

    return this.http.post<GeneralResult<CreateLectureResponse>>(
      `${environment.baseUrl}/Lectures/draft`,
      body,
    );
  }

  uploadVideo(file: File) {
    const formData = new FormData();

    formData.append('videoFile', file);

    return this.http.post<GeneralResult<VideoUploadResponse>>(
      `${environment.baseUrl}/Lectures/upload-video`,
      formData,
    );
  }

  uploadLectureVideo(file: File) {
    const formData = new FormData();

    formData.append('videoFile', file);

    return this.http.post<
      GeneralResult<{
        videoUrl: string;
        durationInSeconds: number;
      }>
    >(`${environment.baseUrl}/Lectures/upload-video`, formData);
  }

  updateLecture(lectureId: number, body: UpdateLectureRequest) {
    return this.http.put<GeneralResult<any>>(`${environment.baseUrl}/Lectures/${lectureId}`, body);
  }

  deleteModule(moduleId: number) {
    return this.http.delete<GeneralResult<any>>(`${environment.baseUrl}/Modules/${moduleId}`);
  }

  deleteLecture(lectureId: number) {
    return this.http.delete<GeneralResult<any>>(`${environment.baseUrl}/Lectures/${lectureId}`);
  }

  updateCourse(courseId: number, body: any) {
    return this.http.put<GeneralResult<any>>(`${environment.baseUrl}/Courses/${courseId}`, body);
  }

  getCategories() {
    return this.http.get<GeneralResult<Category[]>>(`${environment.baseUrl}/Categories`);
  }

  uploadCourseImage(file: File) {
    const formData = new FormData();

    formData.append('file', file);

    return this.http.post<GeneralResult<string>>(
      `${environment.baseUrl}/Courses/upload-image`,
      formData,
    );
  }

  getMyCourses() {
    return this.http.get<GeneralResult<InstructorMyCoursesResponse>>(
      `${environment.baseUrl}/Courses/instructor/my-courses`,
    );
  }

  getOverview() {
    return this.http.get<GeneralResult<InstructorOverviewResponse>>(
      `${environment.baseUrl}/InstructorDashboard/overview`,
    );
  }

  getCourseLeaderboard() {
    return this.http.get<GeneralResult<CourseLeaderboardEntry[]>>(
      `${environment.baseUrl}/InstructorDashboard/course-leaderboard`,
    );
  }

  cancelReview(courseId: number) {
    return this.http.put<GeneralResult<void>>(
      `${environment.baseUrl}/Instructor/${courseId}/cancel-review`,
      {},
    );
  }

  getWalletBalance() {
    return this.http.get<GeneralResult<WalletData>>(
      `${environment.baseUrl}/Wallets/instructor-balance`,
    );
  }

  getPaymentMethods() {
    return this.http.get<GeneralResult<PaymentMethod[]>>(
      `${environment.baseUrl}/Wallets/payment-methods`,
    );
  }

  addPaymentMethod(body: { method: string; details: string; isDefault: boolean }) {
    return this.http.post<GeneralResult<PaymentMethod>>(
      `${environment.baseUrl}/Wallets/payment-methods`,
      body,
    );
  }

  deletePaymentMethod(paymentMethodId: number) {
    return this.http.delete<GeneralResult<void>>(
      `${environment.baseUrl}/Wallets/payment-methods/${paymentMethodId}`,
    );
  }

  requestWithdrawal(body: { amount: number; paymentMethodId: number }) {
    return this.http.post<GeneralResult<void>>(`${environment.baseUrl}/Wallets/withdraw`, body);
  }

  getWithdrawalHistory() {
    return this.http.get<GeneralResult<WithdrawalRecord[]>>(
      `${environment.baseUrl}/Wallets/withdrawal-history`,
    );
  }
}
