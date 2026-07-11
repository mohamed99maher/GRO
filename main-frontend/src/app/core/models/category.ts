export interface Category {
  id: number;
  name: string;
  description: string | null;
}

export interface CategoriesResponse {
  data: Category[];
  success: boolean;
  message: string;
  errors: any;
}
