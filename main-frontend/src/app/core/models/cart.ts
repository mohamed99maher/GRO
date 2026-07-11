
export interface CartItemResponseDto {
  cartId: number;
  courseId: number;
  title: string;
  imageUrl: string;
  price: number;
  originalPrice: number;
  instructorName: string;
  totalDurationInMinutes: number;
  viewCount: number;
  ratingCount: number;
  moduleCount: number;
  averageRating: number;

}
export interface CheckoutResponseDto {
  paymentUrl: string;
  transactionId: string;
}
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

export interface CartCheckoutResponseDto {
  coursesCount: number;
  totalAmount: number;
  transactionId: string;
  paymentUrl: string;
}