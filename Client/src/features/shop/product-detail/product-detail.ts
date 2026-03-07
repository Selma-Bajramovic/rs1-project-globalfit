import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service';
import { AccountService } from '../../../core/services/account.service';
import { ToastService } from '../../../core/services/toast.service';
import { FavoriteService } from '../../../core/services/favorite.service';
import { ProductDto } from '../../../models/product.dto';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, KmCurrencyPipe],
  templateUrl: './product-detail.html'
})
export class ProductDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);
  private cartService = inject(CartService);
  protected accountService = inject(AccountService);
  private toast = inject(ToastService);
  private favoriteService = inject(FavoriteService);

  product = signal<ProductDto | null>(null);
  isLoading = signal(true);
  quantity = signal(1);
  isFavorite = signal(false);
  zoomOpen = signal(false);
  linkCopied = signal(false);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) { this.router.navigate(['/shop']); return; }

    this.productService.getProduct(id).subscribe({
      next: p => {
        this.product.set(p);
        this.isLoading.set(false);
        if (this.accountService.currentUser()) {
          this.favoriteService.isFavorite(p.id).subscribe(val => this.isFavorite.set(val));
        }
      },
      error: () => this.router.navigate(['/shop'])
    });
  }


  get currentUrl(): string {
    return window.location.href;
  }

  shareOnFacebook() {
    const url = encodeURIComponent(this.currentUrl);
    window.open(`https://www.facebook.com/sharer/sharer.php?u=${url}`, '_blank');
  }

  shareOnWhatsApp() {
    const p = this.product();
    const text = encodeURIComponent(`Check out ${p?.name} - ${this.currentUrl}`);
    window.open(`https://wa.me/?text=${text}`, '_blank');
  }

  copyLink() {
    navigator.clipboard.writeText(this.currentUrl).then(() => {
      this.linkCopied.set(true);
      setTimeout(() => this.linkCopied.set(false), 2000);
    });
  }


  toggleFavorite() {
    const p = this.product();
    if (!p) return;
    if (!this.accountService.currentUser()) {
      this.toast.warning('Please login to save favorites.');
      return;
    }
    this.favoriteService.toggle(p.id).subscribe(() => {
      this.isFavorite.update(v => !v);
      this.toast.success(this.isFavorite() ? 'Added to favorites!' : 'Removed from favorites.');
    });
  }

  increment() {
    const p = this.product();
    if (p && this.quantity() < p.stock) this.quantity.update(q => q + 1);
  }

  decrement() {
    if (this.quantity() > 1) this.quantity.update(q => q - 1);
  }

  handleAddToCart() {
    const p = this.product();
    if (!p) return;
    if (!this.accountService.currentUser()) {
      this.toast.warning('Please login to add items to your cart.');
      this.router.navigate(['/login']);
      return;
    }
    for (let i = 0; i < this.quantity(); i++) this.cartService.addToCart(p);
    this.toast.success(`${p.name} added to cart!`);
  }
}
