import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { FavoriteDto } from '../../models/favorite.dto';

@Injectable({ providedIn: 'root' })
export class FavoriteService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  getMyFavorites() {
    return this.http.get<FavoriteDto[]>(`${this.baseUrl}/favorites`);
  }

  isFavorite(productId: number) {
    return this.http.get<boolean>(`${this.baseUrl}/favorites/${productId}/is-favorite`);
  }

  toggle(productId: number) {
    return this.http.post(`${this.baseUrl}/favorites/${productId}/toggle`, {});
  }
}
