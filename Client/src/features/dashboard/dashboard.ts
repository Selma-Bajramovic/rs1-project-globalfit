import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AccountService } from '../../core/services/account.service';
import { TrainingReservationsService } from '../../core/services/training-reservations.service';
import { OrderService } from '../../core/services/order.service';
import { OrderDto } from '../../models/order.dto';
import { LocalDatePipe } from '../../shared/pipes/local-date.pipe';
import { KmCurrencyPipe } from '../../shared/pipes/km-currency.pipe';

type MyReservation = {
  id: number;
  trainerName: string;
  date: string;
  startTime: string;
  endTime: string;
  createdAtUtc: string;
};

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, LocalDatePipe, KmCurrencyPipe],
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit {
  private router = inject(Router);
  protected accountService = inject(AccountService);
  private trainingReservationsService = inject(TrainingReservationsService);
  private orderService = inject(OrderService);

  protected nextReservation = signal<MyReservation | null>(null);
  protected recentOrders = signal<OrderDto[]>([]);
  protected loading = signal(true);
  protected ordersLoading = signal(true);

  ngOnInit(): void {
    this.trainingReservationsService.getMyReservations().subscribe({
      next: items => {
        const now = new Date();
        const upcoming = (items || [])
          .filter(r => new Date(`${r.date}T${r.startTime}:00`) > now)
          .sort((a, b) =>
            new Date(`${a.date}T${a.startTime}:00`).getTime() -
            new Date(`${b.date}T${b.startTime}:00`).getTime()
          );
        this.nextReservation.set(upcoming[0] ?? null);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    this.orderService.getMyOrders().subscribe({
      next: orders => {
        this.recentOrders.set(orders.slice(0, 3));
        this.ordersLoading.set(false);
      },
      error: () => this.ordersLoading.set(false)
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

  goTo(path: string): void {
    this.router.navigateByUrl(path);
  }
}
