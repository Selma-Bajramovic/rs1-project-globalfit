import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import { ProductDto, CreateProductDto, UpdateProductDto, ProductParams } from '../../models/product.dto';
import { ProductCategoryDto } from '../../models/product-category.dto';
import { PaginatedResult } from '../../models/pagination';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  getProducts(productParams: ProductParams) {
    let params = new HttpParams()
      .set('pageNumber', productParams.pageNumber)
      .set('pageSize', productParams.pageSize);

    if (productParams.name) params = params.set('name', productParams.name);
    if (productParams.categoryId) params = params.set('categoryId', productParams.categoryId);
    if (productParams.minPrice != null) params = params.set('minPrice', productParams.minPrice);
    if (productParams.maxPrice != null) params = params.set('maxPrice', productParams.maxPrice);
    if (productParams.isAvailable != null) params = params.set('isAvailable', productParams.isAvailable);
    if (productParams.sortBy) params = params.set('sortBy', productParams.sortBy);

    return this.http.get<ProductDto[]>(`${this.baseUrl}/products`, { params, observe: 'response' }).pipe(
      map(response => {
        const raw = JSON.parse(response.headers.get('X-Pagination') ?? '{}');
        const result: PaginatedResult<ProductDto> = {
          items: response.body ?? [],
          pagination: {
            currentPage: raw.CurrentPage,
            totalPages: raw.TotalPages,
            pageSize: raw.PageSize,
            totalCount: raw.TotalCount
          }
        };
        return result;
      })
    );
  }

  getProduct(id: number) {
    return this.http.get<ProductDto>(`${this.baseUrl}/products/${id}`);
  }

  createProduct(dto: CreateProductDto) {
    return this.http.post<ProductDto>(`${this.baseUrl}/products`, dto);
  }

  updateProduct(id: number, dto: UpdateProductDto) {
    return this.http.put(`${this.baseUrl}/products/${id}`, dto);
  }

  deleteProduct(id: number) {
    return this.http.delete(`${this.baseUrl}/products/${id}`);
  }

  getCategories() {
    return this.http.get<ProductCategoryDto[]>(`${this.baseUrl}/productcategories`);
  }
}
