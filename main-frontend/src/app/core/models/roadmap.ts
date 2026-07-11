export interface RoadmapCourse {
  id: string;
  title: string;
  authorLabel?: string;
  authorName: string;
  description: string;
  imageUrl: string;
  imageBackgroundColor?: string;
  views: string;
  lecturesCount: string;
  totalHours: string;
  rating: number;
  originalPrice: string;
  price: string;
  inCart?: boolean;
  saved?: boolean;
}

export interface ExternalCourse {
  title: string;
  externalLink: string;
}

export interface RoadmapStep {
  stepNumber: number;
  title: string;
  subtitle: string;
  skills: string[];
  courses: RoadmapCourse[];
  externalCourses: ExternalCourse[];
  phaseType?: string;
  phaseStatus?: string;
  estimatedTimeInHours?: number;
  learningAdvice?: string;
  recommendedKeywords?: string[];
  requiredCourseId?: number | null;
  requiredCourseProgress?: number;
}

export interface CurrentLesson {
  stepNumber: number;
  totalSteps: number;
  phaseName: string;
  courseTitle: string;
  imageUrl: string;
  courseId: number | null;
}

export interface RoadmapPricingSummary {
  coursesCount: string;
  lecturesCount: string;
  totalHours: string;
  originalPrice: string;
  price: string;
  discountLabel?: string;
  accessNote?: string;
  previewImageUrl: string;
}

export interface RoadmapApiCourse {
  courseId: number | null;
  title: string;
  authorLabel: string | null;
  authorName: string | null;
  description: string | null;
  imageUrl: string | null;
  imageBackgroundColor: string | null;
  views: string;
  lecturesCount: string;
  totalHours: string;
  rating: number | null;
  originalPrice: string | null;
  price: string | null;
  inCart: boolean;
  saved: boolean;
  isFromPlatform: boolean;
  externalLink: string | null;
}

export interface RoadmapApiStep {
  stepNumber: number;
  phaseName: string;
  objective: string;
  estimatedTimeInHours: number;
  specificTopics: string[];
  learningAdvice: string;
  recommendedKeywords: string[];
  suggestedCourses: RoadmapApiCourse[];
  phaseType?: string;
  phaseStatus?: string;
  requiredCourseId?: number | null;
  requiredCourseProgress?: number;
}

export interface RoadmapApiData {
  id: number;
  title: string;
  steps: RoadmapApiStep[];
  isCompleted: boolean;
  lastExamScore: number | null;
  studentLevel: string | null;
  allPhasesCompleted?: boolean;
  finalExamStatus?: string;
}

export interface RoadmapResponse {
  data: RoadmapApiData;
  success: boolean;
  message: string;
  errors: any;
}

export interface LearningPathItem {
  id: number;
  title: string;
  categoryId: number;
  categoryName: string;
  isCompleted: boolean;
  isArchived: boolean;
  progressPercentage: number;
  totalPhases: number;
  completedPhases: number;
  lastAccessedAt: string;
  createdAt: string;
}

export function mapApiCourseToFrontend(api: RoadmapApiCourse): RoadmapCourse {
  return {
    id: api.courseId?.toString() ?? '',
    title: api.title,
    authorLabel: api.authorLabel ?? 'By',
    authorName: api.authorName ?? 'Instructor',
    description: api.description ?? '',
    imageUrl: api.imageUrl ?? '',
    imageBackgroundColor: api.imageBackgroundColor ?? undefined,
    views: api.views,
    lecturesCount: api.lecturesCount,
    totalHours: api.totalHours,
    rating: api.rating ?? 0,
    originalPrice: api.originalPrice ?? '',
    price: api.price ?? '',
    inCart: api.inCart,
    saved: api.saved,
  };
}

export function mapApiRoadmapToFrontend(apiData: RoadmapApiData): {
  id: number;
  title: string;
  steps: RoadmapStep[];
  pricingSummary: RoadmapPricingSummary;
  studentLevel: string | null;
  lastExamScore: number | null;
  isCompleted: boolean;
  allPhasesCompleted: boolean;
  finalExamStatus: string | null;
} {
  const steps: RoadmapStep[] = apiData.steps.map(apiStep => {
    const platformCourses = apiStep.suggestedCourses?.filter(c => c.isFromPlatform) ?? [];
    const externalCourses: ExternalCourse[] = (apiStep.suggestedCourses?.filter(c => !c.isFromPlatform) ?? []).map(c => ({
      title: c.title,
      externalLink: c.externalLink ?? '#',
    }));

    return {
      stepNumber: apiStep.stepNumber,
      title: apiStep.phaseName || `Phase ${apiStep.stepNumber}`,
      subtitle: apiStep.objective || '',
      skills: apiStep.specificTopics || [],
      courses: platformCourses.map(c => mapApiCourseToFrontend(c)),
      externalCourses,
      phaseType: apiStep.phaseType,
      phaseStatus: apiStep.phaseStatus,
      estimatedTimeInHours: apiStep.estimatedTimeInHours,
      learningAdvice: apiStep.learningAdvice,
      recommendedKeywords: apiStep.recommendedKeywords,
      requiredCourseId: apiStep.requiredCourseId,
      requiredCourseProgress: apiStep.requiredCourseProgress,
    };
  });

  const allCourses = steps.flatMap(s => s.courses);
  const coursesCount = allCourses.length;
  const totalLectures = allCourses.reduce((sum, c) => {
    const num = parseInt(c.lecturesCount.replace(/[^0-9]/g, '')) || 0;
    return sum + num;
  }, 0);
  const totalHours = allCourses.reduce((sum, c) => {
    const num = parseFloat(c.totalHours.replace(/[^0-9.]/g, '')) || 0;
    return sum + num;
  }, 0);

  let originalPrice = 0;
  let price = 0;
  allCourses.forEach(c => {
    const op = parseFloat(c.originalPrice.replace(/[^0-9.]/g, '')) || 0;
    const p = parseFloat(c.price.replace(/[^0-9.]/g, '')) || 0;
    originalPrice += op;
    price += p;
  });

  const discountPercent = originalPrice > 0 ? Math.round((1 - price / originalPrice) * 100) : 0;

  const pricingSummary: RoadmapPricingSummary = {
    coursesCount: `${String(coursesCount).padStart(2, '0')} Course${coursesCount !== 1 ? 's' : ''}`,
    lecturesCount: `${totalLectures} lecture${totalLectures !== 1 ? 's' : ''}`,
    totalHours: `${totalHours} total hour${totalHours !== 1 ? 's' : ''}`,
    originalPrice: originalPrice > 0 ? `L. E ${originalPrice.toFixed(0)}` : '',
    price: price > 0 ? `L. E ${price.toFixed(0)}` : '',
    ...(discountPercent > 0 ? { discountLabel: `Save ${discountPercent}%` } : {}),
    accessNote: 'Lifetime access included',
    previewImageUrl: allCourses[0]?.imageUrl ?? '',
  };

  return {
    id: apiData.id,
    title: apiData.title,
    steps,
    pricingSummary,
    studentLevel: apiData.studentLevel,
    lastExamScore: apiData.lastExamScore,
    isCompleted: apiData.isCompleted,
    allPhasesCompleted: apiData.allPhasesCompleted ?? false,
    finalExamStatus: apiData.finalExamStatus ?? null,
  };
}
