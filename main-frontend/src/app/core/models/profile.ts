export interface Profile {}
export interface BackendInterest {
  categoryId: number;
  categoryName: string;
  preferredTopics: string;
}

export interface BackendProfileData {
  firstName: string;
  lastName: string;
  email: string;
  biography: string | null;
  jobTitle: string | null;
  specialization: string | null;
  yearsOfExperience: number;
  skills: string[];
  linkedIn: string | null;
  github: string | null;
  profilePictureUrl: string | null;
  emailNotifications: boolean;
  newEnrollments: boolean;
  newReviews: boolean;
  earningsUpdates: boolean;
  adaptiveLevel: string | null;
  interests: BackendInterest[];
}

export interface BackendApiResponse {
  data: BackendProfileData;
  success: boolean;
  message: string;
  errors: string[] | null;
}

export interface InstructorFormModel {
  firstName: string;
  lastName: string;
  biography: string;
  jobTitle: string;
  specialization: string;
  yearsOfExperience: number;
  skills: string[];
  linkedin: string;
  github: string;
}

export interface StudentFormModel {
  firstName: string;
  lastName: string;
  biography: string;
  interest: string;
  categoryId: number;
  skillLevel: string;
  tags: string[];
}