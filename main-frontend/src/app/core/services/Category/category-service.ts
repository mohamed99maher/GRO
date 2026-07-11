import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { CategoriesResponse } from '../../models/category';

@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  private readonly httpClient = inject(HttpClient);

  GetAllCategories(): Observable<CategoriesResponse> {
    return this.httpClient.get<CategoriesResponse>(environment.baseUrl + `/Categories`);
  }
}
