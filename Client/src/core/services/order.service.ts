import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { OrderDto, CreateOrderDto } from '../../models/order.dto';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/orders`;

  createOrder(dto: CreateOrderDto) {
    return this.http.post<OrderDto>(this.base, dto);
  }

  getMyOrders() {
    return this.http.get<OrderDto[]>(this.base);
  }

  getOrderById(id: number) {
    return this.http.get<OrderDto>(`${this.base}/${id}`);
  }

  cancelOrder(id: number) {
    return this.http.patch(`${this.base}/${id}/cancel`, {});
  }

  getAllOrders() {
    return this.http.get<OrderDto[]>(`${this.base}/all`);
  }

  adminCancelOrder(id: number) {
    return this.http.patch(`${this.base}/${id}/admin-cancel`, {});
  }
}
