import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AccountService } from '../../core/services/account.service';
import { ToastService } from '../../core/services/toast.service';
import { TrainingReservationsService } from '../../core/services/training-reservations.service';
import { CartService } from '../../core/services/cart.service';
import { HasRole } from '../../shared/directives/has-role';
import { themes } from '../theme';

@Component({
  selector: 'app-nav',
  imports: [FormsModule, RouterLink, RouterLinkActive, HasRole],
  templateUrl: './nav.html',
  styleUrl: './nav.css',
})
export class Nav implements OnInit {
  protected accountService = inject(AccountService);
  protected cartService = inject(CartService);
  private router = inject(Router);
  private toast = inject(ToastService);
  private trainingReservationsService = inject(TrainingReservationsService);

  protected selectedTheme = signal<string>(localStorage.getItem('theme') || 'light');
  protected themes = themes;
  protected hasReservations = signal<boolean>(false);

  ngOnInit(): void {
    document.documentElement.setAttribute('data-theme', this.selectedTheme());
    this.checkMyReservations();
  }

  handleSelectTheme(theme: string): void {
    this.selectedTheme.set(theme);
    localStorage.setItem('theme', theme);
    document.documentElement.setAttribute('data-theme', theme);
    const elem = document.activeElement as HTMLDivElement;
    if (elem) elem.blur();
  }

  checkMyReservations(): void {
    if (!this.accountService.currentUser()) {
      this.hasReservations.set(false);
      return;
    }
    this.trainingReservationsService.getMyReservations().subscribe({
      next: items => this.hasReservations.set((items?.length || 0) > 0),
      error: () => this.hasReservations.set(false)
    });
  }

  goToMyReservations(): void {
    this.router.navigateByUrl('/my-reservations');
  }

  goToCart(): void {
    this.router.navigateByUrl('/cart');
  }

  goToLogin(): void {
    this.router.navigateByUrl('/login');
  }

  logout(): void {
    this.accountService.logout().subscribe({
      next: () => {
        this.hasReservations.set(false);
        this.cartService.clearCart();
        this.router.navigateByUrl('/');
        this.toast.success('Logged out successfully');
      }
    });
  }
}
