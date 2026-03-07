import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { OrderService } from '../../../core/services/order.service';
import { ToastService } from '../../../core/services/toast.service';
import { OrderDto } from '../../../models/order.dto';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-my-orders',
  standalone: true,
  imports: [CommonModule, RouterLink, KmCurrencyPipe],
  templateUrl: './my-orders.html'
})
export class MyOrders implements OnInit {
  private orderService = inject(OrderService);
  private toast = inject(ToastService);

  orders = signal<OrderDto[]>([]);
  isLoading = signal(true);
  cancellingId = signal<number | null>(null);
  expandedId = signal<number | null>(null);

  ngOnInit() {
    this.loadOrders();
  }

  loadOrders() {
    this.isLoading.set(true);
    this.orderService.getMyOrders().subscribe({
      next: orders => {
        this.orders.set(orders);
        this.isLoading.set(false);
      },
      error: () => {
        this.toast.error('Failed to load orders.');
        this.isLoading.set(false);
      }
    });
  }

  toggleExpand(id: number) {
    this.expandedId.set(this.expandedId() === id ? null : id);
  }

  cancelOrder(id: number) {
    this.cancellingId.set(id);
    this.orderService.cancelOrder(id).subscribe({
      next: () => {
        this.orders.update(orders =>
          orders.map(o => o.id === id ? { ...o, status: 'Cancelled' } : o)
        );
        this.cancellingId.set(null);
        this.toast.success('Order cancelled successfully.');
      },
      error: err => {
        this.toast.error(err.error?.error ?? 'Failed to cancel order.');
        this.cancellingId.set(null);
      }
    });
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Pending': return 'badge-warning';
      case 'Processing': return 'badge-info';
      case 'Shipped': return 'badge-primary';
      case 'Delivered': return 'badge-success';
      case 'Cancelled': return 'badge-error';
      default: return 'badge-ghost';
    }
  }

  getStatusIcon(status: string): string {
    switch (status) {
      case 'Pending': return '⏳';
      case 'Processing': return '⚙️';
      case 'Shipped': return '🚚';
      case 'Delivered': return '✅';
      case 'Cancelled': return '✕';
      default: return '•';
    }
  }
}
