import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProductService } from '../../../core/services/product.service';
import { CartService } from '../../../core/services/cart.service';
import { AccountService } from '../../../core/services/account.service';
import { ToastService } from '../../../core/services/toast.service';
import { FavoriteService } from '../../../core/services/favorite.service';
import { ReviewService } from '../../../core/services/review.service';
import { ProductDto } from '../../../models/product.dto';
import { ReviewDto } from '../../../models/review.dto';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, KmCurrencyPipe, ReactiveFormsModule],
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
  private reviewService = inject(ReviewService);
  private fb = inject(FormBuilder);

  product = signal<ProductDto | null>(null);
  isLoading = signal(true);
  quantity = signal(1);
  isFavorite = signal(false);
  zoomOpen = signal(false);
  linkCopied = signal(false);

  reviews = signal<ReviewDto[]>([]);
  myReview = signal<ReviewDto | null>(null);
  canReview = signal(false);
  isSubmittingReview = signal(false);

  reviewForm: FormGroup = this.fb.group({
    rating: [5, [Validators.required, Validators.min(1), Validators.max(5)]],
    comment: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(500)]]
  });

  stars = [1, 2, 3, 4, 5];

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) { this.router.navigate(['/shop']); return; }

    this.productService.getProduct(id).subscribe({
      next: p => {
        this.product.set(p);
        this.isLoading.set(false);

        this.loadReviews(p.id);

        if (this.accountService.currentUser()) {
          this.favoriteService.isFavorite(p.id).subscribe(val => this.isFavorite.set(val));
          this.reviewService.canReview(p.id).subscribe(val => this.canReview.set(val));
          this.reviewService.getMyReview(p.id).subscribe(val => this.myReview.set(val));
        }
      },
      error: () => this.router.navigate(['/shop'])
    });
  }

  loadReviews(productId: number) {
    this.reviewService.getReviews(productId).subscribe(r => this.reviews.set(r));
  }

  get averageRating(): number {
    const r = this.reviews();
    if (!r.length) return 0;
    return r.reduce((sum, x) => sum + x.rating, 0) / r.length;
  }

  submitReview() {
    if (this.reviewForm.invalid) return;
    const p = this.product();
    if (!p) return;

    this.isSubmittingReview.set(true);
    this.reviewService.createReview(p.id, this.reviewForm.value).subscribe({
      next: review => {
        this.myReview.set(review);
        this.reviews.update(r => [review, ...r]);
        this.reviewForm.reset({ rating: 5, comment: '' });
        this.isSubmittingReview.set(false);
        this.toast.success('Review submitted!');
      },
      error: err => {
        this.toast.error(err.error?.error ?? 'Failed to submit review.');
        this.isSubmittingReview.set(false);
      }
    });
  }

  deleteReview() {
    const p = this.product();
    if (!p) return;
    this.reviewService.deleteReview(p.id).subscribe({
      next: () => {
        const myId = this.myReview()?.id;
        this.myReview.set(null);
        this.reviews.update(r => r.filter(x => x.id !== myId));
        this.toast.success('Review deleted.');
      }
    });
  }

  get currentUrl(): string { return window.location.href; }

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
