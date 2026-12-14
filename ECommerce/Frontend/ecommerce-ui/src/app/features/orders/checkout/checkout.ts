import { Component, DestroyRef, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  AbstractControl,
  FormArray,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, of } from 'rxjs';
import { CartItem, CartService } from '../../../services/cart.service';
import { OrderService } from '../../../services/order.service';

export function postalCodeValidator(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '').trim();
  if (!value) {
    return null;
  }
  return /^\d{6}$/.test(value) ? null : { invalidPostalCode: true };
}

export function phoneValidator(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '').trim();
  if (!value) {
    return null;
  }
  return /^\d{10}$/.test(value) ? null : { invalidPhone: true };
}

export function positiveQuantityValidator(control: AbstractControl): ValidationErrors | null {
  const qty = Number(control.value);
  return Number.isInteger(qty) && qty > 0 ? null : { invalidQuantity: true };
}

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class CheckoutComponent implements OnInit {
  private destroyRef = inject(DestroyRef);

  checkoutForm = new FormGroup({
    deliveryAddress: new FormGroup({
      fullName: new FormControl('', [Validators.required, Validators.minLength(2)]),
      street: new FormControl('', [Validators.required, Validators.minLength(5)]),
      city: new FormControl('', [Validators.required, Validators.minLength(2)]),
      state: new FormControl('', [Validators.required, Validators.minLength(2)]),
      postalCode: new FormControl('', [Validators.required, postalCodeValidator]),
      phone: new FormControl('', [Validators.required, phoneValidator])
    }),
    paymentMethod: new FormControl<'Card' | 'UPI' | 'COD'>('Card', [Validators.required]),
    items: new FormArray<FormGroup>([])
  });

  cartItems: CartItem[] = [];
  totalAmount = 0;
  loading = true;
  submitting = false;
  errorMessage = '';

  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private router: Router
  ) {}

  get addressGroup(): FormGroup {
    return this.checkoutForm.get('deliveryAddress') as FormGroup;
  }

  get itemsArray(): FormArray<FormGroup> {
    return this.checkoutForm.get('items') as FormArray<FormGroup>;
  }

  ngOnInit(): void {
    this.cartService
      .loadCart()
      .pipe(
        catchError(() => of(null)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.loading = false;
      });

    this.cartService.cart$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((cart) => {
        this.cartItems = cart.items;
        this.totalAmount = cart.totalAmount;
        this.syncItemsFormArray(cart.items);
      });
  }

  private syncItemsFormArray(items: CartItem[]): void {
    this.itemsArray.clear();
    for (const item of items) {
      this.itemsArray.push(
        new FormGroup({
          productId: new FormControl(item.productId, [Validators.required]),
          productName: new FormControl(item.productName),
          quantity: new FormControl(item.quantity, [Validators.required, positiveQuantityValidator]),
          unitPrice: new FormControl(item.unitPrice)
        })
      );
    }
  }

  getCalculatedTotal(): number {
    return this.totalAmount;
  }

  placeOrder(): void {
    this.errorMessage = '';

    if (this.cartItems.length === 0) {
      this.errorMessage = 'Your cart is empty.';
      return;
    }

    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    const addr = this.addressGroup.value;
    const formattedAddress = `${addr.fullName}, ${addr.street}, ${addr.city}, ${addr.state} - ${addr.postalCode} (Phone: ${addr.phone})`;
    const paymentMethod = this.checkoutForm.get('paymentMethod')?.value ?? 'Card';

    this.submitting = true;
    this.orderService
      .checkout({
        deliveryAddress: formattedAddress,
        paymentMethod
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (order) => {
          this.submitting = false;
          this.cartService.resetLocalCart();
          this.router.navigate(['/orders/confirmation', order.orderId]);
        },
        error: (err) => {
          this.submitting = false;
          this.errorMessage = err?.error?.message || 'Unable to place order. Please try again.';
        }
      });
  }
}
