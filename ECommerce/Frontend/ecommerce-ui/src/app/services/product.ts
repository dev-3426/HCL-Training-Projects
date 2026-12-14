import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Category } from './category';

export interface Product {
  productId: number;
  productName: string;
  description: string;
  price: number;
  stockQuantity: number;
  categoryId: number;
  isActive: boolean;
  category?: Category;
}

export interface ProductDto {
  productName: string;
  description: string;
  price: number;
  stockQuantity: number;
  categoryId: number;
  isActive: boolean;
}

export interface ProductSearchParams {
  keyword?: string;
  categoryId?: number | null;
  minPrice?: number | null;
  maxPrice?: number | null;
  sortBy?: 'name' | 'price';
  sortOrder?: 'asc' | 'desc';
  page?: number;
  pageSize?: number;
}

export interface PagedProductResponse {
  items: Product[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private apiUrl = 'http://localhost:5118/api/Product';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }

  search(params: ProductSearchParams): Observable<PagedProductResponse> {
    let httpParams = new HttpParams();
    if (params.keyword && params.keyword.trim()) {
      httpParams = httpParams.set('keyword', params.keyword.trim());
    }
    if (params.categoryId != null && params.categoryId > 0) {
      httpParams = httpParams.set('categoryId', params.categoryId);
    }
    if (params.minPrice != null) {
      httpParams = httpParams.set('minPrice', params.minPrice);
    }
    if (params.maxPrice != null) {
      httpParams = httpParams.set('maxPrice', params.maxPrice);
    }
    if (params.sortBy) {
      httpParams = httpParams.set('sortBy', params.sortBy);
    }
    if (params.sortOrder) {
      httpParams = httpParams.set('sortOrder', params.sortOrder);
    }
    if (params.page != null) {
      httpParams = httpParams.set('page', params.page);
    }
    if (params.pageSize != null) {
      httpParams = httpParams.set('pageSize', params.pageSize);
    }

    return this.http.get<PagedProductResponse>(`${this.apiUrl}/search`, {
      params: httpParams
    });
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  create(product: ProductDto): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, product);
  }

  update(id: number, product: ProductDto): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, product);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
