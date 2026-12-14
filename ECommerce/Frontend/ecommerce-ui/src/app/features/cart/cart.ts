import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CartItem, CartService } from '../../services/cart.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class CartComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  errorMessage = '';
  loading = true;

  cart$;
  cartSummary$;
  notifications$;

  constructor(public cartService: CartService) {
    this.cart$ = this.cartService.cart$;
    this.cartSummary$ = this.cartService.cartSummary$;
    this.notifications$ = this.cartService.notifications$;
  }

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.loading = true;
    this.errorMessage = '';
    this.cartService
      .loadCart()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.loading = false;
        },
        error: (err) => {
          this.loading = false;
          this.errorMessage = err?.error?.message || 'Unable to load shopping cart.';
        }
      });
  }

  updateQuantity(item: CartItem, newQuantity: number): void {
    this.errorMessage = '';
    if (!Number.isInteger(newQuantity) || newQuantity <= 0) {
      this.errorMessage = 'Quantity must be a positive whole number.';
      return;
    }

    if (newQuantity > item.availableStock) {
      this.errorMessage = `Only ${item.availableStock} unit(s) available for ${item.productName}.`;
      return;
    }

    this.cartService
      .updateQuantity(item.cartItemId, newQuantity)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        error: (err) => {
          this.errorMessage = err?.error?.message || 'Unable to update quantity.';
        }
      });
  }

  onQuantityInputChange(item: CartItem, value: string): void {
    const parsed = Number(value);
    this.updateQuantity(item, parsed);
  }

  removeItem(cartItemId: number): void {
    this.errorMessage = '';
    this.cartService
      .removeItem(cartItemId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        error: (err) => {
          this.errorMessage = err?.error?.message || 'Unable to remove item.';
        }
      });
  }

  clearCart(): void {
    this.errorMessage = '';
    this.cartService
      .clearCart()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        error: (err) => {
          this.errorMessage = err?.error?.message || 'Unable to clear cart.';
        }
      });
  }
}
