export interface CertificateResponseDto {
  certificateId: number;
  certificateCode: string;
  date: string;
  firstName: string;
  lastName: string;
  courseName: string;
  downloadUrl: string | null;
}

export interface RoadmapCertificateResponseDto {
  certificateId: number;
  certificateCode: string;
  date: string;
  downloadUrl: string | null;
  fullName: string;
  roadmapTitle: string;
}
