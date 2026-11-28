import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment';
import { CategoryResponse, CreateCategoryRequest } from '../models/category.model';

@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.categoryApiUrl;

  getActive(): Observable<CategoryResponse[]> {
    return this.http.get<CategoryResponse[]>(
      `${this.baseUrl}?pageNumber=1&pageSize=100`
    );
  }

  create(request: CreateCategoryRequest): Observable<CategoryResponse> {
    return this.http.post<CategoryResponse>(this.baseUrl, request);
  }
}
