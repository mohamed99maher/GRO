export interface UpdateLectureRequest {
  title: string;
  videoUrl: string;
  isFreePreview: boolean;
  durationInMinutes: number;
  displayOrder: number;
  fullTranscript: string;
  summaryPointsJson: string;
}
