import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  BehaviorSubject,
  Observable,
  Subject,
  combineLatest,
  filter,
  map,
  tap
} from 'rxjs';

export interface CartItem {
  cartItemId: number;
  productId: number;
  productName: string;
  categoryName: string;
  unitPrice: number;
  quantity: number;
  subtotal: number;
  availableStock: number;
  isProductActive: boolean;
}

export interface CartResponse {
  cartId: number;
  userId: number;
  items: CartItem[];
  totalItems: number;
  totalAmount: number;
}

const EMPTY_CART: CartResponse = {
  cartId: 0,
  userId: 0,
  items: [],
  totalItems: 0,
  totalAmount: 0
};

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private apiUrl = 'http://localhost:5118/api/Cart';
  private cartSubject = new BehaviorSubject<CartResponse>(EMPTY_CART);
  private actionSubject = new Subject<string>();

  readonly cart$ = this.cartSubject.asObservable();
  readonly cartItems$ = this.cart$.pipe(map((cart) => cart.items));
  readonly cartCount$ = this.cart$.pipe(map((cart) => cart.totalItems));
  readonly cartTotal$ = this.cart$.pipe(map((cart) => cart.totalAmount));
  readonly cartSummary$ = combineLatest([this.cartCount$, this.cartTotal$]).pipe(
    map(([count, total]) => ({ count, total }))
  );
  readonly notifications$ = this.actionSubject.asObservable().pipe(
    filter((message) => message.trim().length > 0)
  );

  constructor(private http: HttpClient) {}

  loadCart(): Observable<CartResponse> {
    return this.http.get<CartResponse>(this.apiUrl).pipe(
      tap((cart) => this.cartSubject.next(cart))
    );
  }

  addToCart(productId: number, quantity = 1): Observable<CartResponse> {
    return this.http
      .post<CartResponse>(`${this.apiUrl}/items`, { productId, quantity })
      .pipe(
        tap((cart) => {
          this.cartSubject.next(cart);
          this.actionSubject.next('Item added to cart.');
        })
      );
  }

  updateQuantity(cartItemId: number, quantity: number): Observable<CartResponse> {
    return this.http
      .put<CartResponse>(`${this.apiUrl}/items/${cartItemId}`, { quantity })
      .pipe(
        tap((cart) => {
          this.cartSubject.next(cart);
          this.actionSubject.next('Cart quantity updated.');
        })
      );
  }

  removeItem(cartItemId: number): Observable<CartResponse> {
    return this.http
      .delete<CartResponse>(`${this.apiUrl}/items/${cartItemId}`)
      .pipe(
        tap((cart) => {
          this.cartSubject.next(cart);
          this.actionSubject.next('Item removed from cart.');
        })
      );
  }

  clearCart(): Observable<void> {
    return this.http.delete<void>(this.apiUrl).pipe(
      tap(() => {
        this.cartSubject.next(EMPTY_CART);
        this.actionSubject.next('Cart cleared.');
      })
    );
  }

  resetLocalCart(): void {
    this.cartSubject.next(EMPTY_CART);
  }
}
