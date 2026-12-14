import { Component, DestroyRef, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter, map, switchMap } from 'rxjs';
import { Product, ProductService } from '../../../services/product';
import { AuthService } from '../../../services/auth.service';
import { CartService } from '../../../services/cart.service';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails implements OnInit {
  private destroyRef = inject(DestroyRef);

  product: Product | null = null;
  quantity = 1;
  errorMessage = '';
  cartMessage = '';
  loading = true;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
    private cartService: CartService,
    public authService: AuthService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        map((params) => Number(params.get('id'))),
        filter((id) => {
          if (!id || id <= 0) {
            this.errorMessage = 'Invalid product ID.';
            this.loading = false;
            return false;
          }
          return true;
        }),
        switchMap((id) => this.productService.getById(id)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (data: Product) => {
          this.product = data;
          this.loading = false;
          this.cdr.detectChanges();
        },
        error: () => {
          this.errorMessage = 'Unable to load product details.';
          this.loading = false;
          this.cdr.detectChanges();
        }
      });
  }

  addToCart(): void {
    if (!this.product) {
      return;
    }

    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }

    this.errorMessage = '';
    this.cartMessage = '';

    if (!Number.isInteger(this.quantity) || this.quantity <= 0) {
      this.errorMessage = 'Quantity must be at least 1.';
      return;
    }

    if (this.quantity > this.product.stockQuantity) {
      this.errorMessage = `Only ${this.product.stockQuantity} unit(s) available.`;
      return;
    }

    this.cartService
      .addToCart(this.product.productId, this.quantity)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cartMessage = `${this.product?.productName} added to cart.`;
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.errorMessage = err?.error?.message || 'Unable to add item to cart.';
          this.cdr.detectChanges();
        }
      });
  }
}
