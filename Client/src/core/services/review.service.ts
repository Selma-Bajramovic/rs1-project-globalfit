import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { ReviewDto, CreateReviewDto } from '../../models/review.dto';

@Injectable({ providedIn: 'root' })
export class ReviewService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/reviews`;

  getReviews(productId: number) {
    return this.http.get<ReviewDto[]>(`${this.base}/${productId}`);
  }

  getMyReview(productId: number) {
    return this.http.get<ReviewDto | null>(`${this.base}/${productId}/my-review`);
  }

  canReview(productId: number) {
    return this.http.get<boolean>(`${this.base}/${productId}/can-review`);
  }

  createReview(productId: number, dto: CreateReviewDto) {
    return this.http.post<ReviewDto>(`${this.base}/${productId}`, dto);
  }

  deleteReview(productId: number) {
    return this.http.delete(`${this.base}/${productId}`);
  }
}
