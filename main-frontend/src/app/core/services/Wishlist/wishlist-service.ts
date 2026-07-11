import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { WishlistResponse, WishlistActionResponse } from '../../models/wishlist';

@Injectable({
  providedIn: 'root',
})
export class WishlistService {
  private readonly http = inject(HttpClient);

  getAll(): Observable<WishlistResponse> {
    return this.http.get<WishlistResponse>(`${environment.baseUrl}/Wishlist`);
  }

  add(courseId: number): Observable<WishlistActionResponse> {
    return this.http.post<WishlistActionResponse>(
      `${environment.baseUrl}/Wishlist/${courseId}`,
      {},
    );
  }

  remove(courseId: number): Observable<WishlistActionResponse> {
    return this.http.delete<WishlistActionResponse>(
      `${environment.baseUrl}/Wishlist/${courseId}`,
    );
  }
}
