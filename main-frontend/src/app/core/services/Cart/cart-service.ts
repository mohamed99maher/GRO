import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class CartService {
  private readonly httpClient = inject(HttpClient);

  addToCart(courseId: number): Observable<any> {
    return this.httpClient.post(
      `${environment.baseUrl}/Cart/${courseId}`,
      {},
    );
  }
}
