import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { ProductService } from '../../../core/services/product.service';
import { AccountService } from '../../../core/services/account.service';
import { ToastService } from '../../../core/services/toast.service';
import { CartService } from '../../../core/services/cart.service';
import { ProductDto, ProductParams } from '../../../models/product.dto';
import { ProductCategoryDto } from '../../../models/product-category.dto';
import { Pagination } from '../../../models/pagination';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-shop',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, KmCurrencyPipe],
  templateUrl: './shop.html'
})
export class Shop implements OnInit, OnDestroy {
  private productService = inject(ProductService);
  protected accountService = inject(AccountService);
  private toast = inject(ToastService);
  private router = inject(Router);
  private cartService = inject(CartService);

  products = signal<ProductDto[]>([]);
  categories = signal<ProductCategoryDto[]>([]);
  pagination = signal<Pagination | null>(null);
  isLoading = signal(false);

  private destroy$ = new Subject<void>();

  productParams: ProductParams = {
    pageNumber: 1,
    pageSize: 8
  };

  filterForm: FormGroup = inject(FormBuilder).group({
    name: [''],
    categoryId: [''],
    minPrice: [''],
    maxPrice: [''],
    isAvailable: ['true'],
    sortBy: ['']
  });

  ngOnInit() {
    this.loadProducts();
    this.loadCategories();

    this.filterForm.valueChanges.pipe(
      debounceTime(400),
      distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
      takeUntil(this.destroy$)
    ).subscribe(() => {
      this.productParams.pageNumber = 1;
      this.applyFilters();
    });
  }

  loadProducts() {
    this.isLoading.set(true);
    this.productService.getProducts(this.productParams).subscribe({
      next: result => {
        this.products.set(result.items);
        this.pagination.set(result.pagination);
        this.isLoading.set(false);
      },
      error: () => {
        this.toast.error('Failed to load shop.');
        this.isLoading.set(false);
      }
    });
  }

  loadCategories() {
    this.productService.getCategories().subscribe({
      next: cats => this.categories.set(cats)
    });
  }

  applyFilters() {
    const f = this.filterForm.value;
    this.productParams = {
      ...this.productParams,
      pageNumber: 1,
      name: f.name || undefined,
      categoryId: f.categoryId || undefined,
      minPrice: f.minPrice || undefined,
      maxPrice: f.maxPrice || undefined,
      isAvailable: f.isAvailable === '' ? undefined : f.isAvailable === 'true',
      sortBy: f.sortBy || undefined
    };
    this.loadProducts();
  }

  resetFilters() {
    this.filterForm.reset({ isAvailable: 'true' });
    this.productParams = { pageNumber: 1, pageSize: 8, isAvailable: true };
    this.loadProducts();
  }

  goToPage(page: number) {
    this.productParams.pageNumber = page;
    this.loadProducts();
  }

  handleAddToCart(product: ProductDto) {
    if (!this.accountService.currentUser()) {
      this.toast.warning('Please login or register to add items to your cart.');
      this.router.navigate(['/login']);
      return;
    }
    this.cartService.addToCart(product);
    this.toast.success(`${product.name} added to cart!`);
  }

  get totalPages() { return this.pagination()?.totalPages ?? 0; }
  get currentPage() { return this.pagination()?.currentPage ?? 1; }
  get pages() { return Array.from({ length: this.totalPages }, (_, i) => i + 1); }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
