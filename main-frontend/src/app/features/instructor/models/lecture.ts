export interface CreateLectureRequest {
  moduleId: number;
  title: string;
  videoUrl: string;
  isFreePreview: boolean;
  durationInMinutes: number;
  displayOrder: number;
  fullTranscript: string;
  summaryPointsJson: string;
}

export interface CreateLectureResponse {
  lectureId: number;
}
