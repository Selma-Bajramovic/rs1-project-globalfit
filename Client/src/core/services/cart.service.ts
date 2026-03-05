import { Injectable, signal, computed } from '@angular/core';
import { ProductDto } from '../../models/product.dto';

export interface CartItem {
  product: ProductDto;
  quantity: number;
}

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private cartItems = signal<CartItem[]>([]);

  items = this.cartItems.asReadonly();

  totalItems = computed(() =>
    this.cartItems().reduce((sum, item) => sum + item.quantity, 0)
  );

  subtotal = computed(() =>
    this.cartItems().reduce((sum, item) => sum + item.product.price * item.quantity, 0)
  );

  deliveryFee = computed(() =>
    this.subtotal() >= 100 ? 0 : 5
  );

  total = computed(() =>
    this.subtotal() + this.deliveryFee()
  );

  addToCart(product: ProductDto) {
    const existing = this.cartItems().find(i => i.product.id === product.id);
    if (existing) {
      this.cartItems.update(items =>
        items.map(i =>
          i.product.id === product.id
            ? { ...i, quantity: i.quantity + 1 }
            : i
        )
      );
    } else {
      this.cartItems.update(items => [...items, { product, quantity: 1 }]);
    }
  }

  removeFromCart(productId: number) {
    this.cartItems.update(items => items.filter(i => i.product.id !== productId));
  }

  updateQuantity(productId: number, quantity: number) {
    if (quantity <= 0) {
      this.removeFromCart(productId);
      return;
    }
    this.cartItems.update(items =>
      items.map(i =>
        i.product.id === productId ? { ...i, quantity } : i
      )
    );
  }

  clearCart() {
    this.cartItems.set([]);
  }
}
