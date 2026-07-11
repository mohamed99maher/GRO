export interface CreateModuleRequest {
  title: string;
  courseId: number;
  displayOrder: number;
}

export interface ModuleResponse {
  id: number;
  title: string;
  courseId: number;
  displayOrder: number;
}

export interface GeneralResult<T> {
  success: boolean;
  message: string;
  data: T;
}
