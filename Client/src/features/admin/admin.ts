import { Component, inject, OnInit, OnDestroy, signal, AfterViewInit, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AdminService, UserWithRoles } from '../../core/services/admin.service';
import { OrderService } from '../../core/services/order.service';
import { ToastService } from '../../core/services/toast.service';
import { OrderDto } from '../../models/order.dto';
import { KmCurrencyPipe } from '../../shared/pipes/km-currency.pipe';
import Chart from 'chart.js/auto';

@Component({
  selector: 'app-admin',
  imports: [CommonModule, FormsModule, KmCurrencyPipe],
  templateUrl: './admin.html',
  styleUrl: './admin.css',
})
export class Admin implements OnInit, AfterViewInit, OnDestroy {
  private adminService = inject(AdminService);
  private orderService = inject(OrderService);
  private toast = inject(ToastService);

  @ViewChild('ordersLineChart') ordersLineRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('revenueBarChart') revenueBarRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('statusDonutChart') statusDonutRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('topProductsChart') topProductsRef!: ElementRef<HTMLCanvasElement>;

  protected users = signal<UserWithRoles[]>([]);
  protected loading = signal(true);
  protected selectedUser = signal<UserWithRoles | null>(null);
  protected editingRoles = signal<{ [key: string]: boolean }>({});
  protected saving = signal(false);
  protected orders = signal<OrderDto[]>([]);
  protected chartsReady = signal(false);

  protected availableRoles = ['Admin', 'Moderator', 'Member'];

  private charts: Chart[] = [];

  ngOnInit(): void {
    this.loadUsers();
    this.orderService.getAllOrders().subscribe({
      next: orders => {
        this.orders.set(orders);
        this.chartsReady.set(true);
        setTimeout(() => this.buildCharts(), 100);
      }
    });
  }

  ngAfterViewInit(): void {}

  buildCharts(): void {
    this.charts.forEach(c => c.destroy());
    this.charts = [];

    const orders = this.orders();
    const isDark = document.documentElement.getAttribute('data-theme') !== 'light';
    const gridColor = isDark ? 'rgba(255,255,255,0.08)' : 'rgba(0,0,0,0.06)';
    const textColor = isDark ? '#a0aec0' : '#4a5568';

    const last14 = Array.from({ length: 14 }, (_, i) => {
      const d = new Date();
      d.setDate(d.getDate() - (13 - i));
      return d.toISOString().split('T')[0];
    });

    const ordersPerDay = last14.map(day => ({
      day,
      count: orders.filter(o => o.createdAtUtc.startsWith(day)).length
    }));

    this.charts.push(new Chart(this.ordersLineRef.nativeElement, {
      type: 'line',
      data: {
        labels: last14.map(d => new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short' })),
        datasets: [{
          label: 'Orders',
          data: ordersPerDay.map(x => x.count),
          borderColor: '#6366f1',
          backgroundColor: 'rgba(99,102,241,0.1)',
          borderWidth: 2,
          pointBackgroundColor: '#6366f1',
          pointRadius: 4,
          fill: true,
          tension: 0.4
        }]
      },
      options: {
        responsive: true,
        plugins: { legend: { display: false } },
        scales: {
          x: { grid: { color: gridColor }, ticks: { color: textColor } },
          y: { grid: { color: gridColor }, ticks: { color: textColor, stepSize: 1 }, beginAtZero: true }
        }
      }
    }));

    const revenuePerDay = last14.map(day => ({
      day,
      revenue: orders
        .filter(o => o.createdAtUtc.startsWith(day) && o.status !== 'Cancelled')
        .reduce((sum, o) => sum + o.totalAmount, 0)
    }));

    this.charts.push(new Chart(this.revenueBarRef.nativeElement, {
      type: 'bar',
      data: {
        labels: last14.map(d => new Date(d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short' })),
        datasets: [{
          label: 'Revenue (KM)',
          data: revenuePerDay.map(x => x.revenue),
          backgroundColor: 'rgba(16,185,129,0.7)',
          borderColor: '#10b981',
          borderWidth: 1,
          borderRadius: 6
        }]
      },
      options: {
        responsive: true,
        plugins: { legend: { display: false } },
        scales: {
          x: { grid: { color: gridColor }, ticks: { color: textColor } },
          y: { grid: { color: gridColor }, ticks: { color: textColor }, beginAtZero: true }
        }
      }
    }));

    const statuses = ['Pending', 'Processing', 'Shipped', 'Delivered', 'Cancelled'];
    const statusCounts = statuses.map(s => orders.filter(o => o.status === s).length);
    const statusColors = ['#f59e0b', '#3b82f6', '#6366f1', '#10b981', '#ef4444'];

    this.charts.push(new Chart(this.statusDonutRef.nativeElement, {
      type: 'doughnut',
      data: {
        labels: statuses,
        datasets: [{
          data: statusCounts,
          backgroundColor: statusColors,
          borderWidth: 0,
          hoverOffset: 6
        }]
      },
      options: {
        responsive: true,
        cutout: '65%',
        plugins: {
          legend: {
            position: 'bottom',
            labels: { color: textColor, padding: 16, usePointStyle: true }
          }
        }
      }
    }));

    const productSales: Record<string, number> = {};
    orders
      .filter(o => o.status !== 'Cancelled')
      .forEach(o => o.items.forEach(i => {
        productSales[i.productName] = (productSales[i.productName] || 0) + i.quantity;
      }));

    const top5 = Object.entries(productSales)
      .sort((a, b) => b[1] - a[1])
      .slice(0, 5);

    this.charts.push(new Chart(this.topProductsRef.nativeElement, {
      type: 'bar',
      data: {
        labels: top5.map(([name]) => name.length > 18 ? name.slice(0, 18) + '…' : name),
        datasets: [{
          label: 'Units sold',
          data: top5.map(([, qty]) => qty),
          backgroundColor: [
            'rgba(99,102,241,0.8)',
            'rgba(16,185,129,0.8)',
            'rgba(245,158,11,0.8)',
            'rgba(239,68,68,0.8)',
            'rgba(59,130,246,0.8)'
          ],
          borderRadius: 6,
          borderWidth: 0
        }]
      },
      options: {
        indexAxis: 'y',
        responsive: true,
        plugins: { legend: { display: false } },
        scales: {
          x: { grid: { color: gridColor }, ticks: { color: textColor, stepSize: 1 }, beginAtZero: true },
          y: { grid: { display: false }, ticks: { color: textColor } }
        }
      }
    }));
  }

  get totalRevenue(): number {
    return this.orders()
      .filter(o => o.status !== 'Cancelled')
      .reduce((sum, o) => sum + o.totalAmount, 0);
  }

  get pendingCount(): number {
    return this.orders().filter(o => o.status === 'Pending').length;
  }

  get totalOrdersCount(): number {
    return this.orders().length;
  }

  loadUsers(): void {
    this.loading.set(true);
    this.adminService.getUsersWithRoles().subscribe({
      next: users => { this.users.set(users); this.loading.set(false); },
      error: () => { this.toast.error('Failed to load users'); this.loading.set(false); }
    });
  }

  openEditRoles(user: UserWithRoles): void {
    this.selectedUser.set(user);
    const rolesMap: { [key: string]: boolean } = {};
    this.availableRoles.forEach(role => { rolesMap[role] = user.roles.includes(role); });
    this.editingRoles.set(rolesMap);
    const modal = document.getElementById('edit_roles_modal') as HTMLDialogElement;
    modal?.showModal();
  }

  closeModal(): void {
    const modal = document.getElementById('edit_roles_modal') as HTMLDialogElement;
    modal?.close();
    this.selectedUser.set(null);
    this.editingRoles.set({});
    this.saving.set(false);
  }

  toggleRole(role: string): void {
    const current = this.editingRoles();
    this.editingRoles.set({ ...current, [role]: !current[role] });
  }

  saveRoles(): void {
    const user = this.selectedUser();
    if (!user) return;
    const selectedRoles = this.availableRoles.filter(role => this.editingRoles()[role]);
    if (selectedRoles.length === 0) { this.toast.warning('User must have at least one role'); return; }
    this.saving.set(true);
    this.adminService.editRoles(user.id, selectedRoles).subscribe({
      next: updatedRoles => {
        const users = this.users();
        const index = users.findIndex(u => u.id === user.id);
        if (index !== -1) { users[index].roles = updatedRoles; this.users.set([...users]); }
        this.toast.success('Roles updated successfully');
        this.closeModal();
      },
      error: () => { this.toast.error('Failed to update roles'); this.saving.set(false); }
    });
  }

  ngOnDestroy(): void {
    this.charts.forEach(c => c.destroy());
  }
}
