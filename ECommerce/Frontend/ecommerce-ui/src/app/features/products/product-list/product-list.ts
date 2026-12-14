import { Component, DestroyRef, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  BehaviorSubject,
  combineLatest,
  debounceTime,
  map,
  skip,
  startWith,
  switchMap,
  catchError,
  of
} from 'rxjs';
import {
  PagedProductResponse,
  Product,
  ProductSearchParams,
  ProductService
} from '../../../services/product';
import { Category, CategoryService } from '../../../services/category';
import { AuthService } from '../../../services/auth.service';
import { CartService } from '../../../services/cart.service';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList implements OnInit {
  private destroyRef = inject(DestroyRef);

  products: Product[] = [];
  categories: Category[] = [];
  errorMessage = '';
  cartMessage = '';
  loading = true;

  keyword = '';
  selectedCategoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;
  sortBy: 'name' | 'price' = 'name';
  sortOrder: 'asc' | 'desc' = 'asc';
  page = 1;
  pageSize = 6;
  totalCount = 0;
  totalPages = 1;

  private keywordSubject = new BehaviorSubject<string>('');
  private filterSubject = new BehaviorSubject<Omit<ProductSearchParams, 'keyword'>>({
    categoryId: null,
    minPrice: null,
    maxPrice: null,
    sortBy: 'name',
    sortOrder: 'asc',
    page: 1,
    pageSize: 6
  });

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private cartService: CartService,
    private router: Router,
    private cdr: ChangeDetectorRef,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    this.categoryService
      .getAll()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        catchError(() => of([] as Category[]))
      )
      .subscribe((cats) => {
        this.categories = cats;
        this.cdr.detectChanges();
      });

    combineLatest([
      this.keywordSubject.pipe(skip(1), debounceTime(250), startWith('')),
      this.filterSubject
    ])
      .pipe(
        map(([keyword, filters]) => ({
          ...filters,
          keyword
        })),
        switchMap((params) => {
          this.loading = true;
          this.errorMessage = '';
          return this.productService.search(params).pipe(
            catchError(() => {
              this.errorMessage = 'Unable to load products.';
              return of({
                items: [],
                totalCount: 0,
                page: 1,
                pageSize: this.pageSize,
                totalPages: 1
              } as PagedProductResponse);
            })
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((res) => {
        this.products = res.items;
        this.totalCount = res.totalCount;
        this.page = res.page;
        this.totalPages = res.totalPages;
        this.loading = false;
        this.cdr.detectChanges();
      });
  }

  onKeywordChange(value: string): void {
    this.keyword = value;
    this.page = 1;
    this.emitFilters();
    this.keywordSubject.next(value);
  }

  applyFilters(): void {
    this.page = 1;
    this.emitFilters();
  }

  resetFilters(): void {
    this.keyword = '';
    this.selectedCategoryId = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.sortBy = 'name';
    this.sortOrder = 'asc';
    this.page = 1;
    this.keywordSubject.next('');
    this.emitFilters();
  }

  goToPage(newPage: number): void {
    if (newPage < 1 || newPage > this.totalPages) {
      return;
    }
    this.page = newPage;
    this.emitFilters();
  }

  private emitFilters(): void {
    this.filterSubject.next({
      categoryId: this.selectedCategoryId,
      minPrice: this.minPrice,
      maxPrice: this.maxPrice,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder,
      page: this.page,
      pageSize: this.pageSize
    });
  }

  addToCart(product: Product): void {
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }

    this.cartMessage = '';
    this.errorMessage = '';
    this.cartService
      .addToCart(product.productId, 1)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.cartMessage = `${product.productName} added to cart.`;
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.errorMessage = err?.error?.message || 'Unable to add item to cart.';
          this.cdr.detectChanges();
        }
      });
  }

  deleteProduct(id: number): void {
    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    this.productService
      .delete(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.emitFilters(),
        error: () => {
          this.errorMessage = 'Unable to delete product.';
          this.cdr.detectChanges();
        }
      });
  }
}
