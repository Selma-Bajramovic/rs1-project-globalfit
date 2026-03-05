import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { OrderDto, CreateOrderDto } from '../../models/order.dto';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  createOrder(dto: CreateOrderDto) {
    return this.http.post<OrderDto>(`${this.baseUrl}/orders`, dto);
  }

  getMyOrders() {
    return this.http.get<OrderDto[]>(`${this.baseUrl}/orders`);
  }

  getOrderById(id: number) {
    return this.http.get<OrderDto>(`${this.baseUrl}/orders/${id}`);
  }
}
