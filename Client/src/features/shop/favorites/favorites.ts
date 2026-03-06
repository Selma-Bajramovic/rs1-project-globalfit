import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FavoriteService } from '../../../core/services/favorite.service';
import { CartService } from '../../../core/services/cart.service';
import { ProductService } from '../../../core/services/product.service';
import { ToastService } from '../../../core/services/toast.service';
import { FavoriteDto } from '../../../models/favorite.dto';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-favorites',
  standalone: true,
  imports: [CommonModule, RouterLink, KmCurrencyPipe],
  templateUrl: './favorites.html'
})
export class Favorites implements OnInit {
  private favoriteService = inject(FavoriteService);
  private cartService = inject(CartService);
  private productService = inject(ProductService);
  private toast = inject(ToastService);

  favorites = signal<FavoriteDto[]>([]);
  isLoading = signal(true);

  ngOnInit() {
    this.loadFavorites();
  }

  loadFavorites() {
    this.isLoading.set(true);
    this.favoriteService.getMyFavorites().subscribe({
      next: favs => {
        this.favorites.set(favs);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  removeFromFavorites(productId: number) {
    this.favoriteService.toggle(productId).subscribe(() => {
      this.favorites.update(favs => favs.filter(f => f.productId !== productId));
      this.toast.success('Removed from favorites.');
    });
  }

  addToCart(fav: FavoriteDto) {
    this.productService.getProduct(fav.productId).subscribe({
      next: product => {
        this.cartService.addToCart(product);
        this.toast.success(`${fav.productName} added to cart!`);
      }
    });
  }
}
