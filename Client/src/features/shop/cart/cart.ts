import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CartService } from '../../../core/services/cart.service';
import { Router } from '@angular/router';
import {KmCurrencyPipe} from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink, KmCurrencyPipe],
  templateUrl: './cart.html'
})
export class Cart {
  protected cartService = inject(CartService);
  private router = inject(Router);

  goToCheckout() {
    this.router.navigateByUrl('/checkout');
  }
}
