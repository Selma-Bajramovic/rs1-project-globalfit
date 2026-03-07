import { Component, inject, signal, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { debounceTime } from 'rxjs/operators';
import { CartService } from '../../../core/services/cart.service';
import { OrderService } from '../../../core/services/order.service';
import { ToastService } from '../../../core/services/toast.service';
import { KmCurrencyPipe } from '../../../shared/pipes/km-currency.pipe';

const DELIVERY_FORM_KEY = 'globalfit_checkout_delivery';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, KmCurrencyPipe],
  templateUrl: './checkout.html'
})
export class Checkout implements OnInit, OnDestroy {
  protected cartService = inject(CartService);
  private orderService = inject(OrderService);
  private toast = inject(ToastService);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private destroy$ = new Subject<void>();

  protected currentStep = signal(1);
  protected isSubmitting = signal(false);
  protected autoSaved = signal(false);

  protected deliveryForm: FormGroup = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    address: ['', [Validators.required, Validators.maxLength(200)]],
    city: ['', [Validators.required, Validators.maxLength(100)]],
    phone: ['', [Validators.required, Validators.maxLength(20)]],
    deliveryNote: ['', Validators.maxLength(500)]
  });

  ngOnInit() {
    const saved = localStorage.getItem(DELIVERY_FORM_KEY);
    if (saved) {
      try {
        const parsed = JSON.parse(saved);
        this.deliveryForm.patchValue(parsed);
        this.autoSaved.set(true);
      } catch (e) {
        localStorage.removeItem(DELIVERY_FORM_KEY);
      }
    }

    this.deliveryForm.valueChanges.pipe(
      debounceTime(500),
      takeUntil(this.destroy$)
    ).subscribe(value => {
      localStorage.setItem(DELIVERY_FORM_KEY, JSON.stringify(value));
      this.autoSaved.set(true);
    });
  }

  clearSavedForm() {
    localStorage.removeItem(DELIVERY_FORM_KEY);
    this.deliveryForm.reset();
    this.autoSaved.set(false);
  }

  nextStep() {
    if (this.deliveryForm.valid) {
      this.currentStep.set(2);
    } else {
      this.deliveryForm.markAllAsTouched();
    }
  }

  prevStep() {
    this.currentStep.set(1);
  }

  placeOrder() {
    if (this.cartService.items().length === 0) return;

    this.isSubmitting.set(true);

    const dto = {
      ...this.deliveryForm.value,
      items: this.cartService.items().map(i => ({
        productId: i.product.id,
        quantity: i.quantity
      }))
    };

    this.orderService.createOrder(dto).subscribe({
      next: () => {
        this.cartService.clearCart();
        localStorage.removeItem(DELIVERY_FORM_KEY);
        this.toast.success('Order placed successfully! We will contact you soon.');
        this.router.navigateByUrl('/dashboard');
      },
      error: (err) => {
        this.toast.error(err.error?.error ?? 'Failed to place order.');
        this.isSubmitting.set(false);
      }
    });
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
