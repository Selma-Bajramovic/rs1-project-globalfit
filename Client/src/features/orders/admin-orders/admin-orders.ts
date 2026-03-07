import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { OrderService } from '../../../core/services/order.service';
import { ToastService } from '../../../core/services/toast.service';
import { OrderDto } from '../../../models/order.dto';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule, FormsModule, KmCurrencyPipe],
  templateUrl: './admin-orders.html'
})
export class AdminOrders implements OnInit {
  private orderService = inject(OrderService);
  private toast = inject(ToastService);

  orders = signal<OrderDto[]>([]);
  filteredOrders = signal<OrderDto[]>([]);
  isLoading = signal(true);
  cancellingId = signal<number | null>(null);
  expandedId = signal<number | null>(null);
  statusFilter = signal('');

  ngOnInit() {
    this.loadOrders();
  }

  loadOrders() {
    this.isLoading.set(true);
    this.orderService.getAllOrders().subscribe({
      next: orders => {
        this.orders.set(orders);
        this.applyFilter();
        this.isLoading.set(false);
      },
      error: () => {
        this.toast.error('Failed to load orders.');
        this.isLoading.set(false);
      }
    });
  }

  applyFilter() {
    const f = this.statusFilter();
    this.filteredOrders.set(
      f ? this.orders().filter(o => o.status === f) : [...this.orders()]
    );
  }

  onFilterChange(value: string) {
    this.statusFilter.set(value);
    this.applyFilter();
  }

  toggleExpand(id: number) {
    this.expandedId.set(this.expandedId() === id ? null : id);
  }

  cancelOrder(id: number) {
    this.cancellingId.set(id);
    this.orderService.adminCancelOrder(id).subscribe({
      next: () => {
        this.orders.update(orders =>
          orders.map(o => o.id === id ? { ...o, status: 'Cancelled' } : o)
        );
        this.applyFilter();
        this.cancellingId.set(null);
        this.toast.success('Order cancelled.');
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

  get totalRevenue(): number {
    return this.orders()
      .filter(o => o.status !== 'Cancelled')
      .reduce((sum, o) => sum + o.totalAmount, 0);
  }

  get pendingCount(): number {
    return this.orders().filter(o => o.status === 'Pending').length;
  }

  get deliveredCount(): number {
    return this.orders().filter(o => o.status === 'Delivered').length;
  }
}
