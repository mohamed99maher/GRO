import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs/internal/Observable';
import { ApiResponse } from '../models/cart';
import { CertificateResponseDto, RoadmapCertificateResponseDto } from '../models/certificate';

@Injectable({
  providedIn: 'root',
})
export class CertificateService {
private http = inject(HttpClient);
  private readonly baseUrl = environment.baseUrl;

  generateCertificate(courseId: number) : Observable<ApiResponse<CertificateResponseDto>> {
    return this.http.post<ApiResponse<CertificateResponseDto>>(`${this.baseUrl}/Certificates/generate-certificate`, { courseId });
  }
  downloadCertificate(code: string): Observable<ApiResponse<CertificateResponseDto>> {
    return this.http.get<ApiResponse<CertificateResponseDto>>(`${this.baseUrl}/Certificates/download-certificate/${code}`);
  }

  generateRoadmapCertificate(roadmapId: number): Observable<ApiResponse<RoadmapCertificateResponseDto>> {
    return this.http.post<ApiResponse<RoadmapCertificateResponseDto>>(`${this.baseUrl}/Roadmaps/${roadmapId}/certificate`, {});
  }

  getRoadmapCertificate(code: string): Observable<ApiResponse<RoadmapCertificateResponseDto>> {
    return this.http.get<ApiResponse<RoadmapCertificateResponseDto>>(`${this.baseUrl}/Roadmaps/certificate/${code}`);
  }

 
  generateCertificateRoadmap(RoadmapId: number) : Observable<ApiResponse<CertificateResponseDto>> {
    return this.http.post<ApiResponse<CertificateResponseDto>>(`${this.baseUrl}/Roadmaps/1/certificate `, { RoadmapId });
  }
  downloadCertificateRoadmap(code: string): Observable<ApiResponse<CertificateResponseDto>> {
    return this.http.get<ApiResponse<CertificateResponseDto>>(`${this.baseUrl}/Roadmaps/Certificate/${code}`);
  }
}

