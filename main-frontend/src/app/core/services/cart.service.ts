import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap  ,forkJoin, of,  } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse, CartCheckoutResponseDto, CartItemResponseDto } from '../models/cart';
import { computed } from '@angular/core';
import{CourseDto} from '../models/course'
@Injectable({
  providedIn: 'root',
})
export class CartService {
  private http = inject(HttpClient);
  private readonly baseUrl = environment.baseUrl;


cartItems = signal<CartItemResponseDto[]>([]);  
lastAddedCourseId: number | null = null;
  cartCount = computed(() => this.cartItems().length);
  totalPrice = computed(() => this.cartItems().reduce((sum, item) => sum + item.price, 0));

loadCart(): Observable<ApiResponse<CartItemResponseDto[]>> {
  return this.http.get<ApiResponse<CartItemResponseDto[]>>(`${this.baseUrl}/cart`).pipe(
      tap(res => {
        if (res.success) {
          this.cartItems.set(res.data); 
        }
      }
    ));
}
checkoutCart(): Observable<ApiResponse<CartCheckoutResponseDto>> {
    return this.http.post<ApiResponse<CartCheckoutResponseDto>>(`${this.baseUrl}/Cart/checkout`, {});
  }

addToCart(courseId: number): Observable<ApiResponse<any>> {
  return this.http.post<ApiResponse<any>>(`${this.baseUrl}/cart/${courseId}`, {});
}

deleteFromCart(courseId: number): Observable<ApiResponse<any>> {
  return this.http.delete<ApiResponse<any>>(`${this.baseUrl}/cart/${courseId}`);
}


//return localstorage to Api after login
syncGuestCart(): Observable<any> {

  const guestCart = JSON.parse(localStorage.getItem('cart') || '[]');

  if (guestCart.length === 0) {
    return of(true);
  }

  const requests = guestCart.map((item: any) =>
    this.addToCart(item.courseId)
  );

  return forkJoin(requests).pipe(
    tap(() => {
      localStorage.removeItem('cart');
    })
  );
}

}

