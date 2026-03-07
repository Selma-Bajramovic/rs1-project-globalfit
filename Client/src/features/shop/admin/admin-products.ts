import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProductService } from '../../../core/services/product.service';
import { ProductDto, ProductParams } from '../../../models/product.dto';
import { ProductCategoryDto } from '../../../models/product-category.dto';
import { Pagination } from '../../../models/pagination';
import { ToastService } from '../../../core/services/toast.service';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

@Component({
  selector: 'app-admin-products',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, KmCurrencyPipe],
  templateUrl: './admin-products.html'
})
export class AdminProducts implements OnInit {
  private productService = inject(ProductService);
  private fb = inject(FormBuilder);
  private toast = inject(ToastService);

  products = signal<ProductDto[]>([]);
  categories = signal<ProductCategoryDto[]>([]);
  pagination = signal<Pagination | null>(null);
  isLoading = signal(false);
  showModal = signal(false);
  showDeleteModal = signal(false);
  editingProduct = signal<ProductDto | null>(null);
  deletingProductId = signal<number | null>(null);
  sortColumn = signal<string>('');
  sortDirection = signal<'asc' | 'desc'>('asc');

  productParams: ProductParams = {
    pageNumber: 1,
    pageSize: 8
  };

  filterForm: FormGroup = this.fb.group({
    name: [''],
    categoryId: [''],
    minPrice: [''],
    maxPrice: [''],
    isAvailable: [''],
    sortBy: ['']
  });

  productForm: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', Validators.maxLength(500)],
    price: ['', [Validators.required, Validators.min(0.01), Validators.max(10000)]],
    stock: ['', [Validators.required, Validators.min(0)]],
    isAvailable: [true],
    imageUrl: [''],
    categoryId: ['', Validators.required]
  });

  ngOnInit() {
    this.loadProducts();
    this.loadCategories();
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
        this.toast.error('Failed to load products.');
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
    this.filterForm.reset();
    this.sortColumn.set('');
    this.sortDirection.set('asc');
    this.productParams = { pageNumber: 1, pageSize: 8 };
    this.loadProducts();
  }

  sortBy(column: string) {
    if (this.sortColumn() === column) {
      this.sortDirection.update(d => d === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortColumn.set(column);
      this.sortDirection.set('asc');
    }

    const dir = this.sortDirection();
    const sortMap: Record<string, string> = {
      name:  dir === 'asc' ? 'nameAsc'  : 'nameDesc',
      price: dir === 'asc' ? 'priceAsc' : 'priceDesc',
      stock: dir === 'asc' ? 'stockAsc' : 'stockDesc',
    };

    this.productParams = {
      ...this.productParams,
      pageNumber: 1,
      sortBy: sortMap[column]
    };
    this.loadProducts();
  }

  goToPage(page: number) {
    this.productParams.pageNumber = page;
    this.loadProducts();
  }

  openCreateModal() {
    this.editingProduct.set(null);
    this.productForm.reset({ isAvailable: true });
    this.showModal.set(true);
  }

  openEditModal(product: ProductDto) {
    this.editingProduct.set(product);
    this.productForm.patchValue({
      name: product.name,
      description: product.description,
      price: product.price,
      stock: product.stock,
      isAvailable: product.isAvailable,
      imageUrl: product.imageUrl,
      categoryId: product.categoryId
    });
    this.showModal.set(true);
  }

  closeModal() {
    this.showModal.set(false);
    this.productForm.reset();
  }

  submitProduct() {
    if (this.productForm.invalid) return;
    const dto = this.productForm.value;
    const editing = this.editingProduct();

    if (editing) {
      this.productService.updateProduct(editing.id, dto).subscribe({
        next: () => {
          this.toast.success('Product updated successfully.');
          this.closeModal();
          this.loadProducts();
        },
        error: (err) => this.toast.error(err.error?.error ?? 'Failed to update product.')
      });
    } else {
      this.productService.createProduct(dto).subscribe({
        next: () => {
          this.toast.success('Product created successfully.');
          this.closeModal();
          this.loadProducts();
        },
        error: (err) => this.toast.error(err.error?.error ?? 'Failed to create product.')
      });
    }
  }

  openDeleteModal(id: number) {
    this.deletingProductId.set(id);
    this.showDeleteModal.set(true);
  }

  confirmDelete() {
    const id = this.deletingProductId();
    if (!id) return;
    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.toast.success('Product deleted successfully.');
        this.showDeleteModal.set(false);
        this.loadProducts();
      },
      error: () => this.toast.error('Failed to delete product.')
    });
  }

  get totalPages() {
    return this.pagination()?.totalPages ?? 0;
  }

  get currentPage() {
    return this.pagination()?.currentPage ?? 1;
  }

  get pages() {
    return Array.from({ length: this.totalPages }, (_, i) => i + 1);
  }
}
